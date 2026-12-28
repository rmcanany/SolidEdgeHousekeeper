Option Strict On

Public Class FormPropertyFilter

    Private _SavedSettings As PropertyFilterSavedSettings
    Public Property SavedSettings As PropertyFilterSavedSettings
        Get
            Return _SavedSettings
        End Get
        Set(value As PropertyFilterSavedSettings)
            _SavedSettings = value
            Me.PropertyFilter = Me.SavedSettings.GetActivePropertyFilter
        End Set
    End Property

    Public Property PropertyFilter As PropertyFilterOperations
        Get
            ' Read from the DataGridView

            ' Column names
            'VariableName
            'PropSetNamePair
            'Comparison
            'Value

            DGVOperations.EndEdit()

            Dim tmpPropertyFilter As New PropertyFilterOperations
            tmpPropertyFilter.Name = ""
            tmpPropertyFilter.IsActiveFilter = True
            tmpPropertyFilter.Formula = Me.Formula

            For Each Row As DataGridViewRow In DGVOperations.Rows
                If Not Row.IsNewRow Then

                    Dim Result = Me.PropertiesData.SplitPropSetNamePair(DGVCellToString(Row.Cells("PropSetNamePair").Value))
                    If Result.Propname = "" OrElse Result.Propset = "" Then Continue For

                    Dim PropertyData = Me.PropertiesData.GetPropertyData(Result.Propset, Result.Propname)
                    If PropertyData Is Nothing Then
                        PropertyData = Me.PropertiesData.GetPropertyData(Result.Propname)
                    End If

                    'If PropertyData Is Nothing Then do_something

                    Dim Condition As New PropertyFilterOperation

                    Condition.VariableName = DGVCellToString(Row.Cells("VariableName").Value) ' "A", "B", etc.  Used in property filter formulas.
                    Condition.PropertySetName = PropertySetNameStringToEnum(Result.Propset)
                    Condition.PropertySetActualName = If(PropertyData?.PropertySetActualName, "") ' "SummaryInformation", "Custom", etc.
                    Condition.PropertyName = Result.Propname  ' "Title", "Titolo", etc.
                    Condition.EnglishName = If(PropertyData?.EnglishName, "") ' "Title", etc.
                    Condition.Comparison = ComparisonNameToEnum(DGVCellToString(Row.Cells("Comparison").Value))
                    Condition.Value = DGVCellToString(Row.Cells("Value").Value) ' "aluminum", "%{System.Material|R1}", etc.

                    tmpPropertyFilter.Conditions.Add(Condition)
                End If
            Next

            Return tmpPropertyFilter
        End Get

        Set(value As PropertyFilterOperations)
            If Me.IsHandleCreated Then

                UpdatingDGVOperations = True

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

                    Dim Count = 1
                    For Each Condition As PropertyFilterOperation In value.Conditions
                        Dim tmpVariableName As String = NumberToAlpha(Count)
                        Condition.VariableName = tmpVariableName
                        Dim tmpPropSetNamePair As String = $"{Condition.PropertySetName.ToString}.{Condition.PropertyName}"

                        Dim tmpComparison As String = ComparisonEnumToName(Condition.Comparison)
                        Dim tmpValue As String = Condition.Value

                        If Not PropCol.Items.Contains(tmpPropSetNamePair) Then PropCol.Items.Add(tmpPropSetNamePair)

                        Dim RowIdx = DGVOperations.Rows.Add(tmpVariableName, tmpPropSetNamePair, tmpComparison, tmpValue)

                        Dim PropertyData = Me.PropertiesData.GetPropertyData(Condition.PropertySetName.ToString, Condition.PropertyName)
                        If PropertyData Is Nothing Then
                            PropertyData = Me.PropertiesData.GetPropertyData(Condition.PropertyName)
                        End If

                        If PropertyData Is Nothing Then
                            Dim tmpRow As DataGridViewRow = DGVOperations.Rows(RowIdx)
                            tmpRow.Cells("PropSetNamePair").Style.BackColor = Color.Gainsboro
                        End If

                        Count += 1
                    Next

                    Me.Formula = FormatFormula(value.Formula)

                End If

                UpdatingDGVOperations = False
            End If
        End Set
    End Property

    Public Property HelpURL As String

    Private _Formula As String
    Public Property Formula As String
        Get
            Return _Formula
        End Get
        Set(value As String)

            If value Is Nothing Then value = ""
            _Formula = FormatFormula(value)

            If Me.IsHandleCreated Then
                TextBoxFormula.Text = _Formula
            End If
        End Set
    End Property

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
                Me.PropertyFilter = Me.PropertyFilter ' Refreshes the list on the form.
            End If
        End Set
    End Property

    Public Property PropertyFilterIncludeDraftModel As Boolean
    Public Property PropertyFilterIncludeDraftItself As Boolean

    Private Property MultiselectAnchorIdx As Integer

    Private Property PropertiesData As HCPropertiesData

    Private UpdatingDGVOperations As Boolean


    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Me.PropertiesData = Form_Main.PropertiesData

        Dim UC As New UtilsCommon

        Dim UD As New UtilsDocumentation
        Dim Tag = "filtering"
        Me.HelpURL = UD.GenerateVersionURL(Tag)

        ' Check if the Properties were imported from templates
        Dim tf As Boolean
        tf = Me.PropertiesData Is Nothing
        tf = tf OrElse Me.PropertiesData.GetFavoritesList Is Nothing
        tf = tf OrElse Me.PropertiesData.Items.Count = 0

        If tf Then
            Dim s = "Template properties required for this command not found. "
            s = $"{s}Populate them on the Configuration Tab -- Templates Page."
            MsgBox(s, vbOKOnly)
            Exit Sub
        End If

    End Sub


    Private Function CheckInputs() As Boolean
        Dim InputsOK As Boolean = True
        Dim s As String = ""
        Dim indent As String = "    "

        Dim UC = New UtilsCommon

        If Not (Me.PropertyFilterIncludeDraftModel Or Me.PropertyFilterIncludeDraftItself) Then
            s = $"{s}{indent}Select how to search Draft files (on the Options dialog){vbCrLf}"
        End If

        Dim tmpPropertyFilter = Me.PropertyFilter

        For Each Condition As PropertyFilterOperation In tmpPropertyFilter.Conditions
            If Condition.PropertyName = "" Then Continue For

            If Condition.PropertySetName.ToString = "" Then
                s = $"{s}{indent}Select a PropertySet for '{Condition.PropertyName}'{vbCrLf}"
            End If

            If Condition.Comparison = PropertyFilterOperation.ComparisonConstants.Unknown Then
                s = $"{s}{indent}Select a Comparison for '{Condition.PropertyName}'{vbCrLf}"
            End If

            If Not Condition.Value = "" Then
                If Not UC.CheckValidPropertyFormulas(Condition.Value) Then
                    s = $"{s}{indent}Property formula '{Condition.Value}' missing 'System.' or 'Custom.'{vbCrLf}"
                End If
            End If
        Next

        For Each Row As DataGridViewRow In DGVOperations.Rows
            If Row.IsNewRow Then Continue For

            Dim Rowname = DGVCellToString(Row.Cells("VariableName").Value)

            Dim tmpPropertySetNamePair = DGVCellToString(Row.Cells("PropSetNamePair").Value)
            Dim Result = Me.PropertiesData.SplitPropSetNamePair(tmpPropertySetNamePair)
            If Result.Propname = "" Then
                s = $"{s}{indent}No property specified in row '{Rowname}'{vbCrLf}"
            Else
                Dim PropertyData = Me.PropertiesData.GetPropertyData(Result.Propset, Result.Propname)
                If PropertyData Is Nothing Then
                    PropertyData = Me.PropertiesData.GetPropertyData(Result.Propname)
                End If

                If PropertyData Is Nothing Then
                    s = $"{s}{indent}Row '{Rowname}' unknown property '{tmpPropertySetNamePair}'{vbCrLf}"
                End If
            End If

        Next

        If Not s = "" Then
            InputsOK = False
            s = $"Please correct the following before continuing{vbCrLf}{s}"
            MsgBox(s, vbOKOnly)
        End If

        Return InputsOK
    End Function


    Private Function FormatFormula(tmpFormula As String) As String
        ' Formats tmpFormula to be compatible with the boolean parsing function.

        If tmpFormula Is Nothing Then tmpFormula = ""

        Dim FormattedFormula = tmpFormula.ToUpper

        FormattedFormula = FormattedFormula.Replace("(", " ( ")
        FormattedFormula = FormattedFormula.Replace(")", " ) ")

        Dim PreviousCharCount As Integer = FormattedFormula.Count
        Dim CharCount As Integer = 0
        While PreviousCharCount > CharCount
            PreviousCharCount = FormattedFormula.Count
            FormattedFormula = FormattedFormula.Replace("  ", " ")
            CharCount = FormattedFormula.Count
        End While

        FormattedFormula = FormattedFormula.Trim()
        FormattedFormula = $" {FormattedFormula} "

        Return FormattedFormula
    End Function

    Private Function FormulaCheckSyntax(tmpFormula As String) As Boolean

        tmpFormula = FormatFormula(tmpFormula).Trim

        If tmpFormula = "" Then Return True

        Dim tmpList As List(Of String) = tmpFormula.Split(CChar(" ")).ToList

        Dim AllowedStrings As New List(Of String)
        AllowedStrings.AddRange({"[A-Z]", "AND", "OR", "NOT", "(", ")", "[A-Z][A-Z]", "XOR"})
        Dim DisallowedStrings As New List(Of String)
        Dim OpenParenCount As Integer = 0
        Dim CloseParenCount As Integer = 0

        For Each FormulaItem As String In tmpList
            Dim Allowed As Boolean = False
            For Each AllowedString As String In AllowedStrings
                If FormulaItem Like AllowedString Then
                    Allowed = True
                    Exit For
                End If
            Next
            If Not Allowed Then
                If Not DisallowedStrings.Contains(FormulaItem) Then DisallowedStrings.Add(FormulaItem)
            End If

            If FormulaItem = "(" Then OpenParenCount += 1
            If FormulaItem = ")" Then CloseParenCount += 1
        Next

        ' ###### ANALYZE AND REPORT ######

        Dim ErrorMessage As String = ""

        If Not DisallowedStrings.Count = 0 Then
            Dim PossiblePlural As String = ""
            If DisallowedStrings.Count > 1 Then PossiblePlural = "s"
            ErrorMessage = $"{ErrorMessage}Unrecognized formula item{PossiblePlural}: {String.Join(", ", DisallowedStrings)}{vbCrLf}"
        End If
        If Not OpenParenCount = CloseParenCount Then
            ErrorMessage = $"{ErrorMessage}Mismatched parentheses{vbCrLf}"
        End If

        If Not ErrorMessage = "" Then
            ErrorMessage = $"Error in formula{vbCrLf}{ErrorMessage}"
            MsgBox(ErrorMessage, vbOKOnly)
            Return False
        End If

        Return True
    End Function

    Private Function FormulaIsCustomized(tmpFormula As String) As Boolean

        If tmpFormula Is Nothing Then Return False

        tmpFormula = FormatFormula(tmpFormula).Trim

        Dim IsCustom As Boolean = False
        Dim LogicalOperators As New List(Of String)
        LogicalOperators.AddRange({"OR", "XOR", "NOT", "(", ")"})
        For Each LogicalOperator As String In LogicalOperators
            If tmpFormula.Contains(LogicalOperator) Then
                IsCustom = True
                Exit For
            End If
        Next

        Return IsCustom

    End Function


    Private Sub UpdateVariablesAndFormula()

        ' ###### REPLACE EXISTING VARIABLE NAMES AND RECREATE DEFAULT FORMULA ######

        Dim tmpFormula As String = ""
        Dim Idx As Integer = 1

        For Each Row As DataGridViewRow In DGVOperations.Rows
            If Row.IsNewRow Then Continue For

            Dim AlphaVariable = NumberToAlpha(Idx)
            Row.Cells("VariableName").Value = AlphaVariable

            If tmpFormula = "" Then
                tmpFormula = AlphaVariable  '                         '' -> 'A'
            Else
                tmpFormula = $"{tmpFormula} AND {AlphaVariable}"  '   'A' -> 'A AND B'
            End If

            Idx += 1
        Next

        Dim PreviousFormula As String = Me.Formula
        Me.Formula = FormatFormula(tmpFormula)  ' Formats for parsing function

        ' ###### ALERT USER IF A CUSTOMIZED FORMULA WAS REPLACED ######

        If FormulaIsCustomized(PreviousFormula) Then
            TextBoxFormula.BackColor = Color.Orange
        End If

    End Sub

    Public Function NumberToAlpha(n As Integer) As String

        ' Converts a number to spreadsheet-style letters
        '  1 ->  'A'
        ' 26 ->  'Z'
        ' 27 -> 'AA'
        ' 28 -> 'AB'

        Dim result As String = ""
        While n > 0
            n -= 1
            Dim remainder As Integer = n Mod 26
            result = Chr(Asc("A"c) + remainder) & result
            n \= 26
        End While
        Return result
    End Function


    Private Sub FormPropertyFilter_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If Me.SavedSettings Is Nothing Then
            Me.SavedSettings = New PropertyFilterSavedSettings
        End If

        Dim ActiveFilterName As String = ""

        ComboBoxSavedSettings.Items.Add("")
        For Each Item As PropertyFilterOperations In Me.SavedSettings.Items
            ComboBoxSavedSettings.Items.Add(Item.Name)
            If Item.IsActiveFilter Then
                ActiveFilterName = Item.Name
                Dim tmpPropertyFilter = Item
                tmpPropertyFilter.Formula = FormatFormula(tmpPropertyFilter.Formula)
                Me.PropertyFilter = tmpPropertyFilter
            End If
        Next

        If Not ActiveFilterName = "" Then
            ComboBoxSavedSettings.Text = ActiveFilterName
        Else
            ComboBoxSavedSettings.Text = ""
            Me.PropertyFilter = New PropertyFilterOperations
        End If

    End Sub


    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        If Not CheckInputs() Then Exit Sub

        Dim EndLogger As New HCErrorLogger("Housekeeper")
        Dim SubLogger As Logger = EndLogger.AddLogger("Parameter check")

        Dim SavedName As String = Me.SavedSettings.GetSavedName(ComboBoxSavedSettings.Text.Trim)

        ' Get a copy of the PropertyFilter.  The tmp doesn't reread the dgv on each access, so doesn't lose the name.
        Dim tmpPropertyFilter = Me.PropertyFilter
        If Not SavedName = "" Then
            tmpPropertyFilter.Name = SavedName
        Else
            tmpPropertyFilter.Name = "Last used"
        End If

        If Not tmpPropertyFilter.Name = "Last used" Then
            tmpPropertyFilter.Formula = FormatFormula(tmpPropertyFilter.Formula)

            Dim SavedPropertyFilter = SavedSettings.GetPropertyFilter(SavedName)
            If SavedPropertyFilter IsNot Nothing Then
                SavedPropertyFilter.Formula = FormatFormula(SavedPropertyFilter.Formula)
                If Not SavedPropertyFilter.Equals(tmpPropertyFilter) Then
                    SubLogger.AddMessage($"Saved setting out of date '{SavedName}'.  Please save it, or delete the name in the combobox.")
                End If
            Else
                SubLogger.AddMessage($"Saved setting not found '{SavedName}'.  Please save it, or delete the name in the combobox.")
            End If

            If EndLogger.HasErrors Then
                EndLogger.ReportErrors(UseMessageBox:=True)
                Exit Sub
            End If
        End If

        If tmpPropertyFilter.Name = "Last used" Then
            Me.SavedSettings.RemoveItem("Last used")
            Me.SavedSettings.Items.Add(tmpPropertyFilter)
        End If

        For Each PF As PropertyFilterOperations In Me.SavedSettings.Items
            PF.IsActiveFilter = (PF.Name = tmpPropertyFilter.Name)
        Next

        Me.DialogResult = DialogResult.OK

    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click, ButtonHelp2.Click
        System.Diagnostics.Process.Start(Me.HelpURL)
    End Sub


    Private Sub ComboBoxSavedSettings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxSavedSettings.SelectedIndexChanged
        Dim Name As String = ComboBoxSavedSettings.Text

        Dim tmpPropertyFilter = Me.SavedSettings.GetPropertyFilter(Name)
        If tmpPropertyFilter IsNot Nothing Then

            For Each PF As PropertyFilterOperations In Me.SavedSettings.Items
                PF.IsActiveFilter = False
            Next

            tmpPropertyFilter.IsActiveFilter = True

            Me.PropertyFilter = tmpPropertyFilter

            TextBoxFormula.BackColor = Color.White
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

        Name = Me.SavedSettings.GetSavedName(Name)

        If Proceed AndAlso Me.SavedSettings.GetPropertyFilter(Name) IsNot Nothing Then
            Dim Result = MsgBox($"Name '{Name}' already exists.  Do you want to replace it?", vbYesNo)
            If Result = vbNo Then
                Proceed = False
            End If
        End If

        If Proceed Then
            For Each PF As PropertyFilterOperations In Me.SavedSettings.Items
                PF.IsActiveFilter = False
            Next

            Dim tmpPropertyFilter = Me.PropertyFilter
            tmpPropertyFilter.Name = Name
            tmpPropertyFilter.IsActiveFilter = True
            tmpPropertyFilter.Formula = Me.Formula

            Dim ExistingPropertyFilter As PropertyFilterOperations = SavedSettings.GetPropertyFilter(Name)
            If ExistingPropertyFilter IsNot Nothing Then
                Me.SavedSettings.RemoveItem(Name)
            End If
            Me.SavedSettings.Items.Add(tmpPropertyFilter)

            If Not ComboBoxSavedSettings.Items.Contains(Name) Then
                ComboBoxSavedSettings.Items.Add(Name)
            End If

            ComboBoxSavedSettings.Text = Name
        End If
    End Sub

    Private Sub ButtonRemoveSetting_Click(sender As Object, e As EventArgs) Handles ButtonRemoveSetting.Click

        Dim Name As String = Me.SavedSettings.GetSavedName(ComboBoxSavedSettings.Text.Trim)

        Me.SavedSettings.RemoveItem(Name)

        ComboBoxSavedSettings.Items.Remove(Name)
        ComboBoxSavedSettings.Text = ""

    End Sub


    Private Sub ButtonRowDelete_Click(sender As Object, e As EventArgs) Handles ButtonRowDelete.Click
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

        UpdatingDGVOperations = True

        Me.DGVOperations.Rows.Clear()
        For i = 0 To tmpRowList.Count - 1
            Dim Row As DataGridViewRow = tmpRowList(i)
            DGVOperations.Rows.Add(Row)
        Next

        UpdatingDGVOperations = False

        UpdateVariablesAndFormula()

        For i = 0 To Me.DGVOperations.Rows.Count - 1
            Dim Row As DataGridViewRow = Me.DGVOperations.Rows(i)
            If Not Row.IsNewRow Then
                Row.Selected = WasSelected(i)
            End If
        Next

    End Sub

    Private Sub ButtonRowUp_Click(sender As Object, e As EventArgs) Handles ButtonRowUp.Click
        MoveRow("up")
    End Sub

    Private Sub ButtonRowDown_Click(sender As Object, e As EventArgs) Handles ButtonRowDown.Click
        MoveRow("down")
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


    Private Sub LabelEditFormula_Click(sender As Object, e As EventArgs) Handles LabelEditFormula.Click
        ButtonEditFormula.PerformClick()
    End Sub

    Private Sub ButtonEditFormula_Click(sender As Object, e As EventArgs) Handles ButtonEditFormula.Click

        TextBoxFormula.BackColor = Color.White

        Dim FTP As New FormTextPrompt
        FTP.Text = "Edit Formula"
        FTP.TextBoxInput.Text = TextBoxFormula.Text
        FTP.LabelPrompt.Text = "Edit formula"
        Dim Result = FTP.ShowDialog()

        If Result = DialogResult.OK Then
            Dim tmpFormula = FTP.TextBoxInput.Text
            If FormulaCheckSyntax(tmpFormula) Then Me.Formula = tmpFormula
        End If

    End Sub


    Private Sub ButtonShowAllProps_Click(sender As Object, e As EventArgs) Handles ButtonShowAllProps.Click
        Me.ShowAllProps = ButtonShowAllProps.Checked
    End Sub

    Private Sub ButtonOptions_Click(sender As Object, e As EventArgs) Handles ButtonOptions.Click
        Dim FPFO As New FormPropertyFilterOptions

        FPFO.PropertyFilterIncludeDraftModel = Me.PropertyFilterIncludeDraftModel
        FPFO.PropertyFilterIncludeDraftItself = Me.PropertyFilterIncludeDraftItself

        FPFO.ShowDialog()

        If FPFO.DialogResult = DialogResult.OK Then
            Me.PropertyFilterIncludeDraftModel = FPFO.PropertyFilterIncludeDraftModel
            Me.PropertyFilterIncludeDraftItself = FPFO.PropertyFilterIncludeDraftItself
        End If
    End Sub


    Private Function DGVCellToString(DGVCellValue As Object) As String
        Dim OutString As String = ""

        OutString = CStr(DGVCellValue)
        If OutString Is Nothing Then OutString = ""

        Return OutString
    End Function

    Private Function PropertySetNameStringToEnum(Name As String) As PropertyFilterOperation.PropertySetNameConstants
        Dim C As PropertyFilterOperation.PropertySetNameConstants

        Select Case Name
            Case "Custom"
                C = PropertyFilterOperation.PropertySetNameConstants.Custom
            Case "System"
                C = PropertyFilterOperation.PropertySetNameConstants.System
            Case "Duplicate"
                C = PropertyFilterOperation.PropertySetNameConstants.Duplicate
            Case "Server"
                C = PropertyFilterOperation.PropertySetNameConstants.Server
            Case "Variable"
                C = PropertyFilterOperation.PropertySetNameConstants.Variable
        End Select

        Return C
    End Function

    Private Function ComparisonNameToEnum(Name As String) As PropertyFilterOperation.ComparisonConstants
        Dim C As PropertyFilterOperation.ComparisonConstants

        Select Case Name
            Case "contains"
                C = PropertyFilterOperation.ComparisonConstants.Contains
            Case "is_exactly"
                C = PropertyFilterOperation.ComparisonConstants.IsExactly
            Case "wildcard_match"
                C = PropertyFilterOperation.ComparisonConstants.WildcardMatch
            Case "regex_match"
                C = PropertyFilterOperation.ComparisonConstants.RegexMatch
            Case ">"
                C = PropertyFilterOperation.ComparisonConstants.GreaterThan
            Case "<"
                C = PropertyFilterOperation.ComparisonConstants.LessThan
            Case ""
                C = PropertyFilterOperation.ComparisonConstants.Unknown
        End Select

        Return C
    End Function

    Private Function ComparisonEnumToName(ComparisonEnum As PropertyFilterOperation.ComparisonConstants) As String
        Dim OutText As String = ""

        Select Case ComparisonEnum
            Case PropertyFilterOperation.ComparisonConstants.Contains
                OutText = "contains"
            Case PropertyFilterOperation.ComparisonConstants.IsExactly
                OutText = "is_exactly"
            Case PropertyFilterOperation.ComparisonConstants.WildcardMatch
                OutText = "wildcard_match"
            Case PropertyFilterOperation.ComparisonConstants.RegexMatch
                OutText = "regex_match"
            Case PropertyFilterOperation.ComparisonConstants.GreaterThan
                OutText = ">"
            Case PropertyFilterOperation.ComparisonConstants.LessThan
                OutText = "<"
            Case PropertyFilterOperation.ComparisonConstants.Unknown
                OutText = ""
        End Select

        Return OutText
    End Function


    Private Sub DGVOperations_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DGVOperations.RowsAdded
        If Not UpdatingDGVOperations Then
            UpdateVariablesAndFormula()
        End If
    End Sub

    Private Sub DGVOperations_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles DGVOperations.RowsRemoved
        If Not UpdatingDGVOperations Then
            UpdateVariablesAndFormula()
        End If
    End Sub


    Private Sub DGVOperations_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellClick
        ' Open the list on the first click
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim ComboBox As ComboBox = TryCast(DGVOperations.EditingControl, ComboBox)
        If ComboBox IsNot Nothing Then ComboBox.DroppedDown = True
    End Sub

    Private Sub DGVOperations_CellMouseUp(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DGVOperations.CellMouseUp
        If e.Button = MouseButtons.Right AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex = 3 Then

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


    Private Sub DGVOperations_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellEnter
        If Not Me.IsHandleCreated OrElse UpdatingDGVOperations Then Exit Sub
        If e.ColumnIndex = 0 Then Me.BeginInvoke(New Action(AddressOf SkipVariableColumn))
    End Sub

    Private Sub SkipVariableColumn()
        Dim Cell As DataGridViewCell = DGVOperations.CurrentCell

        If Cell Is Nothing OrElse Cell.ColumnIndex <> 0 Then Exit Sub
        If DGVOperations.SelectedRows.Count > 0 Then Exit Sub  ' Row header was clicked

        If My.Computer.Keyboard.ShiftKeyDown AndAlso Cell.RowIndex > 0 Then
            DGVOperations.CurrentCell = DGVOperations.Rows(Cell.RowIndex - 1).Cells("Value")
        Else
            DGVOperations.CurrentCell = DGVOperations.Rows(Cell.RowIndex).Cells("PropSetNamePair")
        End If
    End Sub


    Private Sub DGVOperations_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DGVOperations.CellValueChanged
        If e.RowIndex < 0 Then Exit Sub

        Dim Row As DataGridViewRow = DGVOperations.Rows(e.RowIndex)
        Row.Cells(e.ColumnIndex).Style.BackColor = Color.Empty
    End Sub

End Class