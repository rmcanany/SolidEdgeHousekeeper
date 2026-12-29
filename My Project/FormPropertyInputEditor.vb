Option Strict On

'Imports Newtonsoft.Json

Public Class FormPropertyInputEditor

    Public Property JSONString As String

    Public Property Operations As EditPropertyOperations
        Get
            ' Read from the DataGridView

            DGVOperations.EndEdit()

            Dim tmpOperationsList As New EditPropertyOperations

            For Each Row As DataGridViewRow In DGVOperations.Rows
                If Not Row.IsNewRow Then

                    Dim Result = Me.PropertiesData.SplitPropSetNamePair(DGVCellToString(Row.Cells("PropSetNamePair").Value))
                    If Result.Propname = "" OrElse Result.Propset = "" Then Continue For

                    Dim Operation As New EditPropertyOperation

                    Operation.PropertySet = Result.Propset
                    Operation.PropertyName = Result.Propname
                    Operation.FindSearch = DGVCellToString(Row.Cells("FindSearch").Value)
                    Operation.FindString = DGVCellToString(Row.Cells("FindString").Value)
                    Operation.ReplaceSearch = DGVCellToString(Row.Cells("ReplaceSearch").Value)
                    Operation.ReplaceString = DGVCellToString(Row.Cells("ReplaceString").Value).Replace(Chr(182), vbCrLf)

                    tmpOperationsList.Items.Add(Operation)
                End If
            Next

            Return tmpOperationsList

        End Get
        Set(value As EditPropertyOperations)
            ' Populate the DataGridView

            If Me.IsHandleCreated Then

                DGVOperations.EndEdit()

                DGVOperations.Rows.Clear()

                Dim PropCol As DataGridViewComboBoxColumn = CType(DGVOperations.Columns("PropSetNamePair"), DataGridViewComboBoxColumn)
                PropCol.Items.Clear()

                PropCol.Items.Add("")
                Dim tmpPropsList As List(Of String) = Nothing
                If Not Me.ShowAllProps Then
                    tmpPropsList = Me.PropertiesData.GetFavoritesList
                Else
                    tmpPropsList = Me.PropertiesData.GetAvailableList
                End If

                If tmpPropsList Is Nothing Then
                    MsgBox("Error accessing properties data", vbOKOnly)
                Else
                    For Each tmpPropSetNamePair In tmpPropsList
                        PropCol.Items.Add(tmpPropSetNamePair)
                    Next

                    For Each Operation As EditPropertyOperation In value.Items
                        Dim tmpPropSetNamePair = Operation.PropSetNamePair
                        Dim FindSearch = Operation.FindSearch
                        Dim FindString = Operation.FindString
                        Dim ReplaceSearch = Operation.ReplaceSearch
                        Dim ReplaceString = Operation.ReplaceString.Replace(vbCrLf, Chr(182)).Replace(vbLf, Chr(182)).Replace(vbCr, Chr(182))

                        If Not PropCol.Items.Contains(tmpPropSetNamePair) Then PropCol.Items.Add(tmpPropSetNamePair)

                        DGVOperations.Rows.Add(tmpPropSetNamePair, FindSearch, FindString, ReplaceSearch, ReplaceString)
                    Next

                End If
            End If
        End Set
    End Property

    Public Property SavedSettings As EditPropertySavedSettings
    Public Property HelpURL As String
    'Public Property SavedSettingsDict As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))
    Public Property PropertiesData As HCPropertiesData

    Private _ShowAllProps As Boolean
    Public Property ShowAllProps As Boolean
        Get
            Return _ShowAllProps
        End Get
        Set(value As Boolean)
            _ShowAllProps = value
            If Me.IsHandleCreated Then
                ButtonShowAllProps.Checked = _ShowAllProps
                If _ShowAllProps Then
                    ButtonShowAllProps.Image = My.Resources.Checked
                Else
                    ButtonShowAllProps.Image = My.Resources.Unchecked
                End If
                Me.Operations = Me.Operations ' Refreshes the list on the form.

            End If
        End Set
    End Property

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

        Dim UC As New UtilsCommon

        Dim ErrorLogger As New HCErrorLogger("Housekeeper")
        Dim CheckInputsLogger As Logger = ErrorLogger.AddLogger("Please correct the following before continuing")

        For Each Operation As EditPropertyOperation In Me.Operations.Items
            ' Ignore any with no PropertyName
            If Operation.PropertyName = "" Then Continue For

            If Operation.FindSearch = "" Then
                CheckInputsLogger.AddMessage($"Select a Find Search Type for '{Operation.PropertyName}'")
            End If

            ' Blank FindString or ReplaceString is not an error.

            If Not Operation.FindString = "" Then
                If Not UC.CheckValidPropertyFormulas(Operation.FindString) Then
                    CheckInputsLogger.AddMessage($"Property formula '{Operation.FindString}' missing 'System.' or 'Custom.'")
                End If
            End If

            If Not Operation.FindSearch = "X" Then
                If Operation.ReplaceSearch = "" Then
                    CheckInputsLogger.AddMessage($"Select a Replace Search Type for '{Operation.PropertyName}'")
                End If

                If Not Operation.ReplaceString = "" Then
                    If Not UC.CheckValidPropertyFormulas(Operation.ReplaceString) Then
                        CheckInputsLogger.AddMessage($"Property formula '{Operation.ReplaceString}' missing 'System.' or 'Custom.'")
                    End If
                End If

            End If

            If Operation.ReplaceSearch = "EX" Then
                If Not (Operation.ReplaceString.StartsWith("EXPRESSION_") Or Operation.ReplaceString.StartsWith("SavedSetting:")) Then
                    CheckInputsLogger.AddMessage($"'{Operation.ReplaceString}' is not valid Expression syntax")
                End If
            Else
                If (Operation.ReplaceString.StartsWith("EXPRESSION_") Or Operation.ReplaceString.StartsWith("SavedSetting:")) Then
                    CheckInputsLogger.AddMessage($"Warning: Usually a '{Operation.ReplaceSearch}' search does not use Expression syntax '{Operation.ReplaceString}'")
                End If
            End If

            If Not (Operation.FindSearch = "WC" Or Operation.FindSearch = "X") Then
                If Operation.FindString = "*" Then
                    CheckInputsLogger.AddMessage($"Warning: Usually a find string '{Operation.FindString}' is used with a 'WC' search")
                End If
            End If
        Next

        Dim OnlyWarnings As Boolean = True
        For Each s As String In CheckInputsLogger.GetMessages
            If Not s.StartsWith("Warning:") Then
                OnlyWarnings = False
                Exit For
            End If
        Next

        If ErrorLogger.HasErrors Then
            If Not OnlyWarnings Then
                InputsOK = False
                ErrorLogger.ReportErrors(UseMessageBox:=True)
            Else
                CheckInputsLogger.Name = "Please check the following"
                Dim Result = ErrorLogger.ReportErrors(UseMessageBox:=True, Buttons:=MessageBoxButtons.YesNo, Prompt:="Do you wish to continue?")
                If Result = DialogResult.No Then
                    InputsOK = False
                End If
            End If
        End If

        Return InputsOK
    End Function

    Private Function DGVCellToString(DGVCellValue As Object) As String
        Dim OutString As String = ""

        OutString = CStr(DGVCellValue)
        If OutString Is Nothing Then OutString = ""

        Return OutString
    End Function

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


    Private Sub FormPropertyInputEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim ErrorLogger As New HCErrorLogger("Housekeeper")
        Dim StartupLogger As Logger = ErrorLogger.AddLogger("Startup")

        Me.SavedSettings = New EditPropertySavedSettings(Me.PropertiesData, StartupLogger)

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
                Me.Operations = New EditPropertyOperations("", Me.PropertiesData, StartupLogger)
                StartupLogger.AddMessage($"Warning: Saved setting not found '{Name}'")
            End If
        Else
            Me.Operations = New EditPropertyOperations(Me.JSONString, Me.PropertiesData, StartupLogger)
        End If

        ' Check that template properties have been populated
        If Me.PropertiesData Is Nothing OrElse Me.PropertiesData.Items.Count = 0 Then
            Dim s = "Template properties required for this command not found. "
            s = $"{s}Populate them on the Configuration Tab -- Templates Page."
            StartupLogger.AddMessage(s)
            ErrorLogger.ReportErrors(UseMessageBox:=True)
            Me.DialogResult = DialogResult.Cancel
        Else
            ErrorLogger.ReportErrors(UseMessageBox:=True)
        End If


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

            Dim Result = SaveLogger.ReportErrors(UseMessageBox:=True, Buttons:=MessageBoxButtons.YesNo, Prompt:="Do you wish to continue?")
            If Result = DialogResult.No Then
                Exit Sub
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

    Private Sub ButtonSaveSettings_Click(sender As Object, e As EventArgs) Handles ButtonSaveSettings.Click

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


    Private Sub ToolStripButtonUp_Click(sender As Object, e As EventArgs) Handles ToolStripButtonUp.Click
        MoveRow("up")
    End Sub

    Private Sub ToolStripButtonDown_Click(sender As Object, e As EventArgs) Handles ToolStripButtonDown.Click
        MoveRow("down")
    End Sub

    Private Sub ToolStripButtonDeleteRow_Click(sender As Object, e As EventArgs) Handles ToolStripButtonDeleteRow.Click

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


    Private Sub ButtonShowAll_Click(sender As Object, e As EventArgs) Handles ButtonShowAllProps.Click
        Me.ShowAllProps = ButtonShowAllProps.Checked
    End Sub


    Private Sub DGVOperations_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellClick
        ' Open the list on the first click
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim ComboBox As ComboBox = TryCast(DGVOperations.EditingControl, ComboBox)
        If ComboBox IsNot Nothing Then ComboBox.DroppedDown = True
    End Sub

    Private Sub DGVOperations_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DGVOperations.CellMouseUp
        If e.Button = MouseButtons.Right AndAlso e.RowIndex >= 0 AndAlso (e.ColumnIndex = 2 OrElse e.ColumnIndex = 4) Then

            DGVOperations.ClearSelection()
            DGVOperations.EndEdit()
            DGVOperations.CurrentCell = DGVOperations.Rows(e.RowIndex).Cells(e.ColumnIndex)

            ContextMenuStrip1.Show(Cursor.Position)
        End If
    End Sub

    Private Sub DGVOperations_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DGVOperations.EditingControlShowing
        If TypeOf e.Control Is TextBox Then e.Control.ContextMenuStrip = ContextMenuStrip1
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

    Private Sub InsertExpressionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InsertExpressionToolStripMenuItem.Click

        Dim FES As New FormExpressionSelector

        Dim Result As DialogResult = FES.ShowDialog

        If Result = DialogResult.OK Then
            Form_Main.ExpressionEditorLanguage = FES.SavedExpresssionLanguage

            SetCurrentCellText(FES.OutputText)
        End If

    End Sub

    Private Sub EditExpressionToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EditExpressionToolStripMenuItem.Click

        Dim FEE As New FormExpressionEditor

        Select Case Form_Main.ExpressionEditorLanguage
            Case "VB"
                FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.VB
            Case "NCalc"
                FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.SQL
            Case Else
                FEE.TextEditorFormula.Language = FastColoredTextBoxNS.Language.VB
        End Select

        FEE.InputText = GetCurrentCellText()

        Dim Result As DialogResult = FEE.ShowDialog()

        Me.PropertiesData = Form_Main.PropertiesData

        If Result = DialogResult.OK Then

            If Not FEE.OutputText = "" Then
                Select Case FEE.TextEditorFormula.Language
                    Case FastColoredTextBoxNS.Language.VB
                        Form_Main.ExpressionEditorLanguage = "VB"
                    Case FastColoredTextBoxNS.Language.SQL
                        Form_Main.ExpressionEditorLanguage = "NCalc"
                End Select

                SetCurrentCellText(FEE.OutputText)
            End If
        End If

    End Sub

    Private Function GetCurrentCellText() As String
        DGVOperations.BeginEdit(False)
        Return DGVOperations.EditingControl.Text
    End Function

    Private Sub SetCurrentCellText(NewText As String)
        DGVOperations.BeginEdit(False)
        DGVOperations.EditingControl.Text = NewText
        DGVOperations.EndEdit()
    End Sub

    Private Sub ToolStripButtonHelp_Click(sender As Object, e As EventArgs) Handles ToolStripButtonHelp.Click, ButtonHelp.Click
        System.Diagnostics.Process.Start(Me.HelpURL)
    End Sub

End Class