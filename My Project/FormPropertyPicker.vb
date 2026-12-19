Option Strict On

Public Class FormPropertyPicker

    Public Property FavoritesList As List(Of String)
    Public Property PropertyString As String
    Public Property PropertyOnly As Boolean
    Public Property AvailableListHasNewItems As Boolean = False
    Public Property PropertiesData As HCPropertiesData

    Private Property Caller As String ' "Housekeeper" or "Storekeeper"

    Public Sub New(_Caller As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Me.Caller = _Caller
    End Sub


    Private Sub PopulateCombobox()
        ComboBoxPropSetNamePair.Items.Clear()
        ComboBoxPropSetNamePair.Items.Add("")

        If ButtonShowAll.Checked Then
            For Each PropSetNamePair As String In Me.PropertiesData.GetAvailableList
                ComboBoxPropSetNamePair.Items.Add(PropSetNamePair)
            Next
        Else
            For Each PropSetNamePair As String In Me.FavoritesList
                ComboBoxPropSetNamePair.Items.Add(PropSetNamePair)
            Next
        End If

        ComboBoxPropSetNamePair.Text = ComboBoxPropSetNamePair.Items(0).ToString

    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click
        Dim s As String = ""
        Dim indent As String = "    "
        If ComboBoxPropSetNamePair.Text = "" Then
            s = "Select a property to add"
        End If

        If s = "" Then
            If Me.PropertyOnly Then
                Me.PropertyString = $"%{{{ComboBoxPropSetNamePair.Text}}}"
            Else
                Me.PropertyString = $"%{{{ComboBoxPropSetNamePair.Text}|R1}}"
            End If
            Me.DialogResult = DialogResult.OK
        Else
            MsgBox(s, vbOKOnly)
        End If

    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub ButtonPropOnly_Click(sender As Object, e As EventArgs) Handles ButtonPropOnly.Click
        Me.PropertyOnly = True

        ButtonPropOnly.Image = My.Resources.Checked
        ButtonPropAndIndex.Image = My.Resources.Unchecked

    End Sub

    Private Sub ButtonPropAndIndex_Click(sender As Object, e As EventArgs) Handles ButtonPropAndIndex.Click
        Me.PropertyOnly = False

        ButtonPropOnly.Image = My.Resources.Unchecked
        ButtonPropAndIndex.Image = My.Resources.Checked

    End Sub

    Private Sub ButtonShowAll_Click(sender As Object, e As EventArgs) Handles ButtonShowAll.Click

        If ButtonShowAll.Checked Then
            ButtonShowAll.Image = My.Resources.Checked
        Else
            ButtonShowAll.Image = My.Resources.Unchecked
        End If

        PopulateCombobox()

    End Sub

    Private Sub FormPropertyPicker_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim s As String = ""
        Dim Indent As String = "    "
        If Not (Me.Caller.ToLower = "housekeeper" OrElse Me.Caller.ToLower = "storekeeper") Then
            s = $"{s}{Indent}The only valid 'Callers' are 'Housekeeper' and 'Storekeeper'{vbCrLf}"
        End If

        If Me.PropertiesData IsNot Nothing AndAlso Me.PropertiesData.Items.Count > 0 Then
            Me.PropertiesData = Me.PropertiesData.Copy
        Else
            s = $"{s}{Indent}Template properties required for this command not found.{vbCrLf}"
            If Me.Caller.ToLower = "housekeeper" Then
                s = $"{s}{Indent}{Indent}Populate them on the Configuration Tab -- Templates Page."
            Else
                s = $"{s}{Indent}{Indent}Select the templates to use, then click 'Populate'.{vbCrLf}"
            End If
        End If

        If Not s = "" Then
            s = $"Please resolve the following before continuing{vbCrLf}{s}"
            MsgBox(s, vbOKOnly)
            ButtonCancel.PerformClick()
            Exit Sub

        End If
        If Me.Caller.ToLower = "storekeeper" Then
            Me.ButtonPropOnly.Visible = False
            Me.ButtonPropAndIndex.Visible = False
        End If

        Me.FavoritesList = Me.PropertiesData.GetFavoritesList
        Me.PropertyOnly = True

        PopulateCombobox()

    End Sub

    Private Sub ButtonAddProp_Click(sender As Object, e As EventArgs) Handles ButtonAddProp.Click
        Dim FPLC As New FormPropertyListCustomize(_Caller:=Me.Caller)
        FPLC.PropertiesData = Me.PropertiesData

        Dim Result As DialogResult = FPLC.ShowDialog()

        If Result = DialogResult.OK Then

            Me.FavoritesList = FPLC.FavoritesList

            Me.AvailableListHasNewItems = Me.AvailableListHasNewItems OrElse FPLC.AvailableListHasNewItems

            Me.PropertiesData = FPLC.PropertiesData

            PopulateCombobox()

        End If


    End Sub

    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim UD As New UtilsDocumentation

        Dim Tag As String
        If Me.Caller.ToLower = "housekeeper" Then
            Tag = "accessing-customized-properties"
        Else
            Tag = "properties-to-search"
        End If

        Dim Info = New ProcessStartInfo()
        Info.FileName = UD.GenerateVersionURL(Tag)
        Info.UseShellExecute = True
        System.Diagnostics.Process.Start(Info)

    End Sub

End Class