Option Strict On

'Imports Newtonsoft.Json

Public Class FormVariableInputEditor
    Public Property JSONString As String
    Public Property Operations As EditVariableOperations
        Get
            ' Read from the DataGridView

            DGVOperations.EndEdit()

            Dim tmpOperationsList As New EditVariableOperations

            For Each Row As DataGridViewRow In DGVOperations.Rows
                If Not Row.IsNewRow Then
                    Dim tmpVariableName = DGVCellToString(Row.Cells(VariableNameCol.Name).Value)
                    If tmpVariableName.Trim = "" Then Continue For

                    Dim tmpOperation As New EditVariableOperation

                    tmpOperation.VariableName = tmpVariableName
                    tmpOperation.Formula = DGVCellToString(Row.Cells(FormulaCol.Name).Value)
                    tmpOperation.UnitType = DGVCellToString(Row.Cells(UnitTypeCol.Name).Value).Trim
                    tmpOperation.ChangeName = CBool(Row.Cells(ChangeNameCol.Name).Value)
                    tmpOperation.NewName = DGVCellToString(Row.Cells(NewNameCol.Name).Value)
                    tmpOperation.Expose = CBool(Row.Cells(ExposeCol.Name).Value)
                    tmpOperation.ExposeName = DGVCellToString(Row.Cells(ExposeNameCol.Name).Value)

                    tmpOperationsList.Items.Add(tmpOperation)
                End If
            Next

            Return tmpOperationsList

        End Get
        Set(value As EditVariableOperations)
            ' Populate the DataGridView

            If Me.IsHandleCreated Then
                DGVOperations.EndEdit()
                DGVOperations.Rows.Clear()

                For Each Operation As EditVariableOperation In value.Items

                    Dim VariableName = Operation.VariableName
                    Dim Formula = Operation.Formula
                    Dim UnitType = Operation.UnitType
                    Dim ChangeName = Operation.ChangeName
                    Dim NewName = Operation.NewName
                    Dim Expose = Operation.Expose
                    Dim ExposeName = Operation.ExposeName

                    DGVOperations.Rows.Add(VariableName, Formula, UnitType, ChangeName, NewName, Expose, ExposeName)
                Next
            End If
        End Set
    End Property
    Public Property SavedSettings As EditVariableSavedSettings

    Public Property HelpURL As String

    Public Property PropertiesData As HCPropertiesData

    Private SavedSettingsChanged As Boolean = False


    Public Sub New(_JSONString As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Me.JSONString = _JSONString
        Me.PropertiesData = Form_Main.PropertiesData
    End Sub


    Private Function CheckInputs() As Boolean
        Dim InputsOK As Boolean = True
        Dim s As String = ""
        Dim indent As String = "    "

        Dim UC As New UtilsCommon

        For Each Operation As EditVariableOperation In Me.Operations.Items
            If Operation.VariableName.Trim = "" Then Continue For

            If Operation.VariableName.Contains(" ") Then
                s = $"{s}{indent}Remove space characters from variable name '{Operation.VariableName}'{vbCrLf}"
            End If
            If IsNumeric(Operation.VariableName(0)) Then
                s = $"{s}{indent}Remove leading numbers from variable name '{Operation.VariableName}'{vbCrLf}"
            End If
            If Operation.Formula = "" AndAlso Not (Operation.Expose OrElse Operation.ChangeName) Then
                s = $"{s}{indent}Enter a number/formula for '{Operation.VariableName}'{vbCrLf}"
            End If
            If UC.ContainsPropertyFormula(Operation.Formula) Then
                If Me.PropertiesData Is Nothing OrElse Me.PropertiesData.Items.Count = 0 Then
                    s = $"{s}{indent}Template properties needed for formula '{Operation.Formula}' not found.  "
                    s = $"{s}Populate them on the Configuration Tab -- Templates Page.{vbCrLf}"
                End If
            End If
            If Operation.ChangeName Then
                If Operation.NewName.Trim = "" Then
                    s = $"{s}{indent}Enter the new name for '{Operation.VariableName}'{vbCrLf}"
                Else
                    If Operation.NewName.Contains(" ") Then
                        s = $"{s}{indent}Remove space characters from new variable name '{Operation.NewName}'{vbCrLf}"
                    End If
                    If IsNumeric(Operation.NewName(0)) Then
                        s = $"{s}{indent}Remove leading numbers from new variable name '{Operation.NewName}'{vbCrLf}"
                    End If
                End If
            End If
            If Operation.Expose AndAlso Operation.ExposeName.Trim = "" Then
                s = $"{s}{indent}Enter the exposed name for '{Operation.VariableName}'{vbCrLf}"
            End If
        Next

        If Not s = "" Then
            InputsOK = False
            s = $"Please correct the following before continuing{vbCrLf}{s}"
            MsgBox(s, vbOKOnly)
        End If

        Return InputsOK
    End Function

    Private Function DGVCellToString(DGVCellValue As Object) As String
        Dim OutString As String = ""

        OutString = CStr(DGVCellValue)
        If OutString Is Nothing Then OutString = ""

        Return OutString
    End Function


    Private Sub FormVariableInputEditor_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Dim ErrorLogger As New HCErrorLogger("Housekeeper")
        Dim StartupLogger As Logger = ErrorLogger.AddLogger("Startup")

        Me.SavedSettings = New EditVariableSavedSettings(StartupLogger)

        ComboBoxSavedSettings.Items.Add("")
        For Each Name As String In Me.SavedSettings.Items.Keys
            ComboBoxSavedSettings.Items.Add(Name)
        Next

        If Me.JSONString.StartsWith("SavedSetting:") Then  'eg, SavedSetting:ParamFix
            Dim Name As String = Me.JSONString.Replace("SavedSetting:", "")
            If Me.SavedSettings.Items.ContainsKey(Name) Then
                ComboBoxSavedSettings.Text = Name
                Me.Operations = Me.SavedSettings.Items(Name)
            Else
                Me.Operations = New EditVariableOperations("", StartupLogger)
                StartupLogger.AddMessage($"Warning: Saved setting not found '{Name}'")
            End If
        Else
            Me.Operations = New EditVariableOperations(Me.JSONString, StartupLogger)
        End If

        ' Populate unit types
        UnitTypeCol.Items.Clear()
        UnitTypeCol.Items.Add("")

        Dim UnitTypeConstant As SolidEdgeConstants.UnitTypeConstants
        For Each UnitTypeConstant In System.Enum.GetValues(GetType(SolidEdgeConstants.UnitTypeConstants))
            UnitTypeCol.Items.Add(UnitTypeConstant.ToString.Replace("igUnit", ""))
        Next

        ErrorLogger.ReportErrors(UseMessageBox:=True)

    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        If Not CheckInputs() Then Exit Sub

        Dim EndLogger As New HCErrorLogger("Housekeeper")
        Dim SubLogger As Logger = EndLogger.AddLogger("Parameter check")

        Dim SavedName As String = ComboBoxSavedSettings.Text.Trim

        If SavedName = "" Then
            ' TODO: Pass Operations object to and from the caller, not JSONString.
            Me.JSONString = Me.Operations.ToJSON
        ElseIf Me.SavedSettings.Items.ContainsKey(SavedName) Then
            If Me.Operations.Equals(Me.SavedSettings.Items(SavedName)) Then
                Me.JSONString = $"SavedSetting:{SavedName}"
            Else
                SubLogger.AddMessage($"Saved setting out of date '{SavedName}'.  Please save it, or delete the name in the combobox.")
            End If
        Else
            SubLogger.AddMessage($"Saved setting not found '{SavedName}'.  Please save it, or delete the name in the combobox.")
        End If

        If EndLogger.HasErrors Then
            EndLogger.ReportErrors(UseMessageBox:=True)
            Exit Sub
        End If

        If SavedSettingsChanged Then
            Dim SaveLogger As New HCErrorLogger("Housekeeper")
            Dim SaveSubLogger As Logger = SaveLogger.AddLogger("Save settings")

            SavedSettings.Save(SaveSubLogger)

            If SaveLogger.HasErrors Then
                Dim s As String = ""
                For Each Message As String In SaveSubLogger.GetMessages
                    s = $"{s}{Message}{vbCrLf}"
                Next
                s = $"{s}{vbCrLf}Do you wish to continue?"
                Dim Result = MsgBox(s, vbYesNo)
                If Result = DialogResult.No Then
                    Exit Sub
                End If
            End If

        End If

        Me.DialogResult = DialogResult.OK

    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub


    Private Sub ComboBoxSavedSettings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxSavedSettings.SelectedIndexChanged
        Dim Name As String = ComboBoxSavedSettings.Text

        If Me.SavedSettings.Items.ContainsKey(Name) Then
            Me.Operations = SavedSettings.Items(Name)
            If Not ComboBoxSavedSettings.Items.Contains(Name) Then ComboBoxSavedSettings.Items.Add(Name)
        End If

    End Sub

    Private Sub ButtonSaveSetting_Click(sender As Object, e As EventArgs) Handles ButtonSaveSetting.Click

        If Not CheckInputs() Then Exit Sub

        Dim Name As String = ComboBoxSavedSettings.Text.Trim
        Dim Proceed As Boolean = True

        If Name = "" Then
            Dim FTP As New FormTextPrompt
            FTP.Text = "Enter name"
            FTP.TextBoxInput.Text = Name
            FTP.LabelPrompt.Text = FTP.Text
            Dim Result = FTP.ShowDialog()

            If Result = DialogResult.OK Then
                Name = FTP.TextBoxInput.Text.Trim
                If Name = "" Then
                    Proceed = False
                    MsgBox("Name cannot be blank", vbOKOnly)
                End If
            Else
                Proceed = False
            End If
        End If

        If Proceed And Me.SavedSettings.Items.ContainsKey(Name) Then
            Dim Result = MsgBox($"Name '{Name}' already exists.  Do you want to replace it?", vbYesNo)
            If Result = vbNo Then
                Proceed = False
            End If
        End If

        If Proceed Then
            If Not Me.SavedSettings.Items.ContainsKey(Name) Then ComboBoxSavedSettings.Items.Add(Name)
            Me.SavedSettings.Items(Name) = Me.Operations
            ComboBoxSavedSettings.Text = Name
            SavedSettingsChanged = True
        End If

    End Sub

    Private Sub ButtonDeleteSetting_Click(sender As Object, e As EventArgs) Handles ButtonDeleteSetting.Click
        Dim Name As String = ComboBoxSavedSettings.Text

        If Me.SavedSettings.Items.ContainsKey(Name) Then Me.SavedSettings.Items.Remove(Name)
        ComboBoxSavedSettings.Items.Remove(Name)
        ComboBoxSavedSettings.Text = ""
        SavedSettingsChanged = True

    End Sub


    Private Sub MoveRow(Direction As String)

        If Not (Direction.ToLower = "up" Or Direction.ToLower = "down") Then
            MsgBox($"Unrecognized direction '{Direction}'", vbOKOnly)
            Exit Sub
        End If

        Dim SelectedRows As List(Of Integer) = GetSelectedRows()

        If SelectedRows.Count = 0 Then
            MsgBox("No row is selected.  Click one or more row headers (first cell of the row) to select.", vbOKOnly)
            Exit Sub
        End If
        If Direction.ToLower = "up" And SelectedRows.Contains(0) Then Exit Sub
        If Direction.ToLower = "down" Then
            If SelectedRows.Contains(Me.DGVOperations.Rows.Count - 2) Then Exit Sub
        End If

        Dim tmpRowList As New List(Of DataGridViewRow)
        For Each Row As DataGridViewRow In Me.DGVOperations.Rows
            If Not Row.IsNewRow Then tmpRowList.Add(Row)
        Next

        If Direction.ToLower = "up" Then
            For i As Integer = 0 To tmpRowList.Count - 2  ' From top to second-from-bottom
                Dim NextRow As DataGridViewRow = tmpRowList(i + 1)
                If NextRow.Selected Then
                    Dim tmpRow As DataGridViewRow = tmpRowList(i)
                    tmpRowList(i) = NextRow
                    tmpRowList(i + 1) = tmpRow
                End If
            Next
        Else
            For i As Integer = tmpRowList.Count - 1 To 1 Step -1 ' From bottom to second-from-top
                Dim PreviousRow As DataGridViewRow = tmpRowList(i - 1)
                'Dim PProp = PreviousUC.PropertyName
                If PreviousRow.Selected Then
                    Dim tmpRow As DataGridViewRow = tmpRowList(i)
                    'Dim tmpProp = tmpUC.PropertyName
                    tmpRowList(i) = PreviousRow
                    tmpRowList(i - 1) = tmpRow
                End If
            Next
        End If

        Dim WasSelected As New List(Of Boolean)
        For Each Row As DataGridViewRow In tmpRowList
            WasSelected.Add(Row.Selected)
        Next

        Me.DGVOperations.Rows.Clear()
        For i = 0 To tmpRowList.Count - 1
            Dim Row As DataGridViewRow = tmpRowList(i)
            DGVOperations.Rows.Add(Row)
            Row.Selected = WasSelected(i)
        Next

    End Sub

    Private Function GetSelectedRows() As List(Of Integer)
        Dim SelectedRows As New List(Of Integer)

        Dim i = 0
        For Each Row As DataGridViewRow In Me.DGVOperations.Rows
            If Not Row.IsNewRow Then
                If Row.Selected Then
                    If Row.Selected Then SelectedRows.Add(i)
                End If
                i += 1
            End If
        Next

        Return SelectedRows
    End Function

    Private Sub ButtonUp_Click(sender As Object, e As EventArgs) Handles ButtonUp.Click
        MoveRow("up")
    End Sub

    Private Sub ButtonDown_Click(sender As Object, e As EventArgs) Handles ButtonDown.Click
        MoveRow("down")
    End Sub

    Private Sub ButtonDeleteRow_Click(sender As Object, e As EventArgs) Handles ButtonDeleteRow.Click

        Dim Count = Me.DGVOperations.SelectedRows.Count

        If Count = 0 Then
            MsgBox("No row is selected.  Click one or more row headers (first cell of the row) to select.", vbOKOnly)
        Else
            For i = Count - 1 To 0 Step -1
                Dim Row As DataGridViewRow = DGVOperations.SelectedRows(i)
                If Not Row.IsNewRow Then
                    DGVOperations.Rows.Remove(Row)
                End If
            Next
        End If

    End Sub


    Private Sub DGVOperations_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellClick
        ' Open the list on the first click
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim ComboBox As ComboBox = TryCast(DGVOperations.EditingControl, ComboBox)
        If ComboBox IsNot Nothing Then ComboBox.DroppedDown = True
    End Sub

    Private Sub DGVOperations_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DGVOperations.CellMouseUp
        If e.Button = MouseButtons.Right AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex = 1 Then

            DGVOperations.ClearSelection()
            DGVOperations.EndEdit()
            DGVOperations.CurrentCell = DGVOperations.Rows(e.RowIndex).Cells(e.ColumnIndex)

            ContextMenuStrip1.Show(Cursor.Position)
        End If
    End Sub

    Private Sub DGVOperations_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DGVOperations.EditingControlShowing
        e.Control.ContextMenuStrip = Nothing
        If TypeOf e.Control Is TextBox AndAlso DGVOperations.CurrentCell.ColumnIndex = 1 Then
            e.Control.ContextMenuStrip = ContextMenuStrip1
        End If
    End Sub

    Private Sub InsertPropertyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InsertPropertyToolStripMenuItem.Click

        Dim CurrentContents = GetCurrentCellText()

        Dim FPP As New FormPropertyPicker("Housekeeper")
        FPP.PropertiesData = Me.PropertiesData

        FPP.ShowDialog()

        If FPP.DialogResult = DialogResult.OK Then
            Me.PropertiesData = FPP.PropertiesData
            Form_Main.PropertiesData = FPP.PropertiesData

            SetCurrentCellText($"{CurrentContents}{FPP.PropertyString}")

        End If

        'DGVOperations.CurrentCell.Selected = False
    End Sub

    'Private Sub InsertExpressionToolStripMenuItem_Click(sender As Object, e As EventArgs)

    '    Dim FES As New FormExpressionSelector

    '    Dim Result As DialogResult = FES.ShowDialog

    '    If Result = DialogResult.OK Then
    '        Form_Main.ExpressionEditorLanguage = FES.SavedExpresssionLanguage

    '        SetCurrentCellText(FES.OutputText)
    '    End If

    'End Sub

    'Private Sub EditExpressionToolStripMenuItem_Click(sender As Object, e As EventArgs)

    '    Dim FEE As New FormExpressionEditor

    '    Select Case Form_Main.ExpressionEditorLanguage
    '        Case "VB"
    '            FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.VB
    '        Case "NCalc"
    '            FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.SQL
    '        Case Else
    '            FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.VB
    '    End Select

    '    FEE.InputText = GetCurrentCellText()

    '    Dim Result As DialogResult = FEE.ShowDialog()

    '    Me.PropertiesData = Form_Main.PropertiesData

    '    If Result = DialogResult.OK Then

    '        If Not FEE.OutputText = "" Then
    '            Select Case FEE.TextEditorFormula.Language
    '                Case FastColoredTextBoxNS.Language.VB
    '                    Form_Main.ExpressionEditorLanguage = "VB"
    '                Case FastColoredTextBoxNS.Language.SQL
    '                    Form_Main.ExpressionEditorLanguage = "NCalc"
    '            End Select

    '            SetCurrentCellText(FEE.OutputText)
    '        End If
    '    End If

    'End Sub


    Private Function GetCurrentCellText() As String
        DGVOperations.BeginEdit(False)
        Return DGVOperations.EditingControl.Text
    End Function

    Private Sub SetCurrentCellText(NewText As String)
        DGVOperations.BeginEdit(False)
        DGVOperations.EditingControl.Text = NewText
        DGVOperations.EndEdit()
    End Sub


    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click, ButtonHelp2.Click
        System.Diagnostics.Process.Start(Me.HelpURL)
    End Sub

    Private Sub DGVOperations_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellContentClick
        If Not (e.RowIndex >= 0 AndAlso e.ColumnIndex = 5) Then Exit Sub

        Dim Cell = DGVOperations.Rows(e.RowIndex).Cells(e.ColumnIndex)

        If TypeOf Cell Is DataGridViewCheckBoxCell AndAlso CBool(Cell.EditedFormattedValue) Then
            Dim Source = DGVOperations.Rows(e.RowIndex).Cells(VariableNameCol.Name)
            Dim Destination = DGVOperations.Rows(e.RowIndex).Cells(ExposeNameCol.Name)

            Dim s As String = CStr(Destination.Value)
            If s Is Nothing Then s = ""
            If s.Trim = "" Then
                Destination.Value = Source.Value
            End If
        End If
    End Sub

End Class