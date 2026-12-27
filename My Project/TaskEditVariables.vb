Option Strict On

'Imports Newtonsoft.Json

Public Class TaskEditVariables
    Inherits Task

    Private _JSONString As String
    Public Property JSONString As String
        Get
            Return _JSONString
        End Get
        Set(value As String)
            _JSONString = value
            If Me.TaskOptionsTLP IsNot Nothing Then
                CType(ControlsDict(ControlNames.JSONString.ToString), TextBox).Text = value
            End If
        End Set
    End Property

    Private _AutoAddMissingVariable As Boolean
    Public Property AutoAddMissingVariable As Boolean
        Get
            Return _AutoAddMissingVariable
        End Get
        Set(value As Boolean)
            _AutoAddMissingVariable = value
            If Me.TaskOptionsTLP IsNot Nothing Then
                CType(ControlsDict(ControlNames.AutoAddMissingVariable.ToString), CheckBox).Checked = value
            End If
        End Set
    End Property

    Private _AutoHideOptions As Boolean
    Public Property AutoHideOptions As Boolean
        Get
            Return _AutoHideOptions
        End Get
        Set(value As Boolean)
            _AutoHideOptions = value
            If Me.TaskOptionsTLP IsNot Nothing Then
                CType(ControlsDict(ControlNames.AutoHideOptions.ToString), CheckBox).Checked = value
            End If
        End Set
    End Property


    Private Operations As EditVariableOperations

    Enum ControlNames
        Edit
        JSONString
        AutoAddMissingVariable
        AutoHideOptions
    End Enum

    Public Sub New()
        Me.Name = Me.ToString.Replace("Housekeeper.", "")
        Me.Description = GenerateLabelText()
        Me.HelpText = GetHelpText()
        Me.RequiresSave = True
        Me.AppliesToAssembly = True
        Me.AppliesToPart = True
        Me.AppliesToSheetmetal = True
        Me.AppliesToDraft = False
        Me.HasOptions = True
        Me.HelpURL = GenerateHelpURL(Description)
        Me.Image = My.Resources.TaskEditVariables
        Me.Category = "Edit"
        Me.RequiresPropertiesData = True
        SetColorFromCategory(Me)

        GenerateTaskControl()
        TaskOptionsTLP = GenerateTaskOptionsTLP()
        Me.TaskControl.AddTaskOptionsTLP(TaskOptionsTLP)

        ' Options
        Me.JSONString = ""
        Me.AutoAddMissingVariable = False

        Me.PropertiesData = New HCPropertiesData("Housekeeper")

    End Sub


    Public Overrides Sub Process(
        ByVal SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ByVal SEApp As SolidEdgeFramework.Application)

        Me.TaskLogger = Me.FileLogger.AddLogger(Me.Description)

        InvokeSTAThread(
            Of SolidEdgeFramework.SolidEdgeDocument,
            SolidEdgeFramework.Application)(
                AddressOf ProcessInternal,
                SEDoc,
                SEApp)
    End Sub

    Public Overrides Sub Process(ByVal FileName As String)
        Me.TaskLogger = Me.FileLogger.AddLogger(Me.Description)
    End Sub

    Private Sub ProcessInternal(
        ByVal SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ByVal SEApp As SolidEdgeFramework.Application
        )

        OleMessageFilter.Register()

        Dim UC As New UtilsCommon

        Dim Proceed As Boolean

        Dim GetOperationsLogger As Logger = TaskLogger.AddLogger("Get variables to edit")

        Proceed = GetOperations(GetOperationsLogger) ' Populates Me.Operations


        Dim DocDimensionDict As New Dictionary(Of String, SolidEdgeFrameworkSupport.Dimension)
        Dim DocVariableDict As New Dictionary(Of String, SolidEdgeFramework.variable)

        Dim Variables As SolidEdgeFramework.Variables = Nothing

        If Not TaskLogger.HasErrors Then
            Variables = DirectCast(SEDoc.Variables, SolidEdgeFramework.Variables)

            DocDimensionDict = UC.GetDocDimensions(SEDoc)
            If DocDimensionDict Is Nothing Then
                TaskLogger.AddMessage("Unable to access dimensions")
            End If

            Dim UseDisplayName As Boolean = True
            DocVariableDict = UC.GetDocVariables(SEDoc, UseDisplayName)
            If DocVariableDict Is Nothing Then
                TaskLogger.AddMessage("Unable to access variables")
            End If

        End If

        If Not TaskLogger.HasErrors Then

            ' Process variables.

            For Each Operation As EditVariableOperation In Me.Operations.Items

                Dim VariableName As String = Operation.VariableName.Trim

                Dim Formula As String = Operation.Formula.Trim
                Dim FullName As String = UC.GetFOAFilename(SEDoc.FullName)

                Dim tmpFormula As String = Formula ' For error message only

                Formula = UC.SubstitutePropertyFormulas(SEDoc, FullName, Formula, Me.PropertiesData, TaskLogger)
                If Formula Is Nothing Then
                    TaskLogger.AddMessage($"Could not process formula '{tmpFormula}', property not found")
                    Continue For
                End If

                Dim UnitType As SolidEdgeConstants.UnitTypeConstants = UC.GetUnitType(Operation.UnitType.Trim)
                Dim ChangeName As Boolean = Operation.ChangeName
                Dim NewName As String = Operation.NewName.Trim
                Dim Expose As Boolean = Operation.Expose
                Dim ExposeName As String = Operation.ExposeName.Trim

                If Not (DocDimensionDict.Keys.Contains(VariableName) OrElse DocVariableDict.Keys.Contains(VariableName)) Then  ' Add it.

                    If Me.AutoAddMissingVariable Then
                        If Formula = "" Then  ' Can't add a variable without a formula
                            TaskLogger.AddMessage($"Unable to add variable named '{VariableName}'.  No value or formula supplied.")
                            Continue For
                        End If

                        Dim Variable As SolidEdgeFramework.variable = Nothing
                        Try
                            ' Pretty sure this must be a variable, not a dimension.
                            Variable = CType(Variables.Add(VariableName, Formula, UnitType), SolidEdgeFramework.variable)
                            If Expose Then
                                Variable.Expose = CInt(Expose)
                                If Not ExposeName = "" Then
                                    Variable.ExposeName = ExposeName
                                End If
                            End If
                        Catch ex As Exception
                            TaskLogger.AddMessage($"Unable to add and/or expose variable '{VariableName}'.  Exception: {ex.Message}")
                        End Try

                    Else
                        TaskLogger.AddMessage($"Variable '{VariableName}' not found")
                    End If

                Else  ' Edit and/or Expose.
                    Try
                        If DocDimensionDict.Keys.Contains(VariableName) Then
                            Dim Dimension As SolidEdgeFrameworkSupport.Dimension = Nothing
                            Dimension = DocDimensionDict(VariableName)
                            If ChangeName Then
                                'Dimension.Name = NewName
                                Dimension.VariableTableName = NewName
                            End If
                            If Expose Then
                                Dimension.Expose = CInt(Expose)
                                If Not ExposeName = "" Then
                                    Dimension.ExposeName = ExposeName
                                End If
                            End If
                            If Not Formula = "" Then
                                Dimension.Formula = Formula
                            End If

                        ElseIf DocVariableDict.Keys.Contains(VariableName) Then
                            Dim Variable As SolidEdgeFramework.variable = Nothing
                            Variable = DocVariableDict(VariableName)
                            If ChangeName Then
                                Variable.Name = NewName
                                'Variable.VariableTableName = NewName
                            End If
                            If Expose Then
                                Variable.Expose = CInt(Expose)
                                If Not ExposeName = "" Then
                                    Variable.ExposeName = ExposeName
                                End If
                            End If
                            If Not Formula = "" Then
                                Variable.Formula = Formula
                            End If

                        End If
                    Catch ex As Exception
                        TaskLogger.AddMessage($"Unable to change variable '{VariableName}'.  Exception: {ex.Message}")
                    End Try

                End If
            Next

        End If

        If SEDoc.ReadOnly Then
            TaskLogger.AddMessage("Cannot save document marked 'Read Only'")
        Else
            SEDoc.Save()
            SEApp.DoIdle()
        End If

    End Sub


    Private Function GetOperations(SubLogger As Logger) As Boolean

        Dim Proceed As Boolean = True

        If Not IsValidOperationsJSONString(Me.JSONString) Then
            Proceed = False
            SubLogger.AddMessage("No variables provided")
        Else
            Dim tmpJSON = Me.JSONString

            If tmpJSON.StartsWith("SavedSetting:") Then
                Dim SavedSettings = New EditVariableSavedSettings(SubLogger)
                Dim Savename As String = tmpJSON.Replace("SavedSetting:", "")
                If SavedSettings.Items.ContainsKey(Savename) Then
                    Me.Operations = SavedSettings.Items(Savename)
                Else
                    Proceed = False
                    SubLogger.AddMessage($"Saved setting not found '{Me.JSONString}'")
                End If
            Else
                Me.Operations = New EditVariableOperations(tmpJSON, SubLogger)
                If SubLogger.HasErrors Then Proceed = False
            End If

            If Proceed AndAlso Me.Operations.Items.Count = 0 Then
                Proceed = False
                SubLogger.AddMessage("No variables provided")
            End If
        End If

        Return Proceed
    End Function

    Private Function IsValidOperationsJSONString(tmpOperationsJSONString As String) As Boolean
        Dim Proceed As Boolean = True

        Proceed = Not tmpOperationsJSONString.Trim = ""

        If Proceed Then
            If Not tmpOperationsJSONString.StartsWith("SavedSetting:") Then
                Dim tmpOps = New EditVariableOperations(tmpOperationsJSONString, Nothing)
                Proceed = tmpOps.Items.Count > 0
            End If
        End If

        Return Proceed
    End Function


    Private Function GenerateTaskOptionsTLP() As ExTableLayoutPanel
        Dim tmpTLPOptions = New ExTableLayoutPanel

        Dim RowIndex As Integer
        Dim CheckBox As CheckBox
        Dim Button As Button
        Dim TextBox As TextBox

        FormatTLPOptions(tmpTLPOptions, "TLPOptions", 3)

        RowIndex = 0

        Button = FormatOptionsButton(ControlNames.Edit.ToString, "Edit")
        AddHandler Button.Click, AddressOf ButtonOptions_Click
        tmpTLPOptions.Controls.Add(Button, 0, RowIndex)
        ControlsDict(Button.Name) = Button

        TextBox = FormatOptionsTextBox(ControlNames.JSONString.ToString, "")
        TextBox.BackColor = Color.FromArgb(255, 240, 240, 240)
        AddHandler TextBox.TextChanged, AddressOf TextBoxOptions_Text_Changed
        tmpTLPOptions.Controls.Add(TextBox, 1, RowIndex)
        ControlsDict(TextBox.Name) = TextBox

        RowIndex += 1

        CheckBox = FormatOptionsCheckBox(ControlNames.AutoAddMissingVariable.ToString, "Add any variable not already in the file")
        AddHandler CheckBox.CheckedChanged, AddressOf CheckBoxOptions_Check_Changed
        tmpTLPOptions.Controls.Add(CheckBox, 0, RowIndex)
        tmpTLPOptions.SetColumnSpan(CheckBox, 2)
        ControlsDict(CheckBox.Name) = CheckBox

        RowIndex += 1

        CheckBox = FormatOptionsCheckBox(ControlNames.AutoHideOptions.ToString, ManualOptionsOnlyString)
        AddHandler CheckBox.CheckedChanged, AddressOf CheckBoxOptions_Check_Changed
        ControlsDict(CheckBox.Name) = CheckBox

        tmpTLPOptions.Controls.Add(CheckBox, 0, RowIndex)
        tmpTLPOptions.SetColumnSpan(CheckBox, 2)

        Return tmpTLPOptions
    End Function

    Public Overrides Sub CheckStartConditions(ErrorLogger As Logger)

        If Me.IsSelectedTask Then
            If Not (Me.IsSelectedAssembly Or Me.IsSelectedPart Or Me.IsSelectedSheetmetal Or Me.IsSelectedDraft) Then
                ErrorLogger.AddMessage("Select at least one type of file to process")
            End If

            If Not IsValidOperationsJSONString(Me.JSONString) Then
                ErrorLogger.AddMessage("Select at least one variable to edit")
            End If
        End If

    End Sub


    Public Sub ButtonOptions_Click(sender As System.Object, e As System.EventArgs)
        Dim Button = CType(sender, Button)
        Dim Name = Button.Name
        Dim TextBox As TextBox

        Select Case Name
            Case ControlNames.Edit.ToString
                Dim VariableInputEditor As New FormVariableInputEditor(Me.JSONString)

                'VariableInputEditor.JSONString = Me.JSONString
                VariableInputEditor.HelpURL = Me.HelpURL

                VariableInputEditor.ShowDialog()

                If VariableInputEditor.DialogResult = DialogResult.OK Then
                    Me.JSONString = VariableInputEditor.JSONString

                    TextBox = CType(ControlsDict(ControlNames.JSONString.ToString), TextBox)
                    TextBox.Text = Me.JSONString
                End If

            Case Else
                MsgBox($"{Me.Name} Name '{Name}' not recognized")
        End Select

    End Sub

    Public Sub CheckBoxOptions_Check_Changed(sender As System.Object, e As System.EventArgs)
        Dim Checkbox = CType(sender, CheckBox)
        Dim Name = Checkbox.Name

        Select Case Name
            Case ControlNames.AutoAddMissingVariable.ToString
                Me.AutoAddMissingVariable = Checkbox.Checked

            Case ControlNames.AutoHideOptions.ToString
                Me.TaskControl.AutoHideOptions = Checkbox.Checked
                If Not Me.AutoHideOptions = TaskControl.AutoHideOptions Then
                    Me.AutoHideOptions = Checkbox.Checked
                End If

            Case Else
                MsgBox($"{Me.Name} Name '{Name}' not recognized")
        End Select

    End Sub

    Public Sub TextBoxOptions_Text_Changed(sender As System.Object, e As System.EventArgs)
        Dim TextBox = CType(sender, TextBox)
        Dim Name = TextBox.Name

        Select Case Name
            Case ControlNames.JSONString.ToString
                Me.JSONString = TextBox.Text
            Case Else
                MsgBox($"{Me.Name} Name '{Name}' not recognized")
        End Select

    End Sub


    Private Function GetHelpText() As String
        Dim HelpString As String

        HelpString = "Adds, changes, renames, and/or exposes variables. "

        HelpString += vbCrLf + vbCrLf + "![EditVariables](My%20Project/media/task_edit_variables.png)"

        HelpString += vbCrLf + vbCrLf + "The information is entered on the Input Editor. Access the form using the `Edit` button. "

        HelpString += vbCrLf + vbCrLf + "![Variable_Editor](My%20Project/media/variable_input_editor.png)"

        HelpString += vbCrLf + vbCrLf + "The Variable name is required.  Rows without one are ignored."

        HelpString += vbCrLf + vbCrLf + "If a variable on the list is not in the file, it can optionally be added.  "
        HelpString += "Enable the `Add any variable` option to do so. There are restrictions on the name.  "
        HelpString += "It cannot start with a number.  It can only contain letters and numbers and the "
        HelpString += "underscore `_` character."

        HelpString += vbCrLf + vbCrLf + "The number/formula is not required if only renaming or exposing an existing variable, "
        HelpString += "otherwise it is.  If a formula references a variable not in the file, "
        HelpString += "the program will report an error."

        HelpString += vbCrLf + vbCrLf + "You can use a file property in the formula.  "
        HelpString += "Right-click the formula text box and select Insert Property to do so.  "
        HelpString += "Note, the property is a static copy.  "
        HelpString += "If it changes, this command needs to be run again to update the variable.  "

        HelpString += vbCrLf + vbCrLf + "The unit type is ignored for existing variables.  "
        HelpString += "It is only used when adding a variable not already in the file.  "
        HelpString += "In that case, if a unit type is not specified, the default `distance` is assumed.  "

        HelpString += vbCrLf + vbCrLf + "If renaming a variable, the new name has the same restrictions noted above. "

        HelpString += vbCrLf + vbCrLf + "If exposing a variable, the Expose name defaults to the variable name. "
        HelpString += "You can optionally change it.  The Expose name does not have restrictions like the variable name. "

        HelpString += vbCrLf + vbCrLf + "The variables are processed in the order in the table. "
        HelpString += "To change the order, select one or more rows and, on the toolbar `Row Tools` group, click the `Up` or `Down` arrow. "
        HelpString += "The `Delete` button removes the selected rows. "
        HelpString += "The list supports multi-select.  Use `CTRL-click` to select individual rows, `Shift-click` to select a range."

        HelpString += vbCrLf + vbCrLf + "You can save a setup for future use. "
        HelpString += "In the toolbar `Saved Settings` group, enter the name and click `Save`. "
        HelpString += "To retrieve a setting, click the down arrow and select it. "
        HelpString += "To remove a setting, select it and click `Delete`. "

        Return HelpString
    End Function

End Class
