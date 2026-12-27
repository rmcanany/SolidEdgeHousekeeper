Option Strict On

Public Class FormEditTaskList

    Public Property ManuallySelectFileTypes As Boolean
    Public Property TaskList As List(Of Task)
    Public Property OldTaskList As List(Of Task)
    Public Property AvailableTasks As List(Of Task)
    Public Property RememberTaskSelections As Boolean

    Private Property DGVRow As Integer

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub


    Private Sub BuildColumns()

        Dim ColumnNames As List(Of String) = "Task".Split(CChar(" ")).ToList
        Dim ColumnName As String
        Dim ColumnTypes As List(Of String) = "TextBox".Split(CChar(" ")).ToList
        Dim ColumnType As String

        For i = 0 To ColumnNames.Count - 1
            ColumnType = ColumnTypes(i)
            ColumnName = ColumnNames(i)

            Select Case ColumnType

                Case "TextBox"
                    Dim Col As New DataGridViewTextBoxColumn
                    Col.Name = ColumnName
                    Col.HeaderText = "AVAILABLE TASKS"
                    Col.SortMode = DataGridViewColumnSortMode.NotSortable

                    DataGridViewSource.Columns.Add(Col)


                    Dim Col2 As New DataGridViewTextBoxColumn
                    Col2.Name = ColumnName
                    Col2.HeaderText = "TASK LIST"
                    Col2.SortMode = DataGridViewColumnSortMode.NotSortable

                    DataGridViewTarget.Columns.Add(Col2)

                Case Else
                    MsgBox($"Column type '{ColumnType}' not recognized", vbOKOnly)
            End Select
        Next

    End Sub

    Private Sub UpdateDataGridView()
        Dim i As Integer

        DataGridViewTarget.Rows.Clear()

        i = 0

        For Each Task As Task In Me.TaskList
            DataGridViewTarget.Rows.Add({Task.Description})
            DataGridViewTarget.Rows(i).DefaultCellStyle.BackColor = Color.FromArgb(Task.ColorR, Task.ColorG, Task.ColorB)
            i += 1
        Next

        DataGridViewTarget.Columns.Item(0).Width = DataGridViewTarget.Width - 20


    End Sub

    Private Sub UpdateDataGridView(SelectedRowIndex As Integer)

        UpdateDataGridView()

        DataGridViewTarget.CurrentCell = DataGridViewTarget.Rows(SelectedRowIndex).Cells(0)
        DataGridViewTarget.Rows(SelectedRowIndex).Selected = True
        If (SelectedRowIndex >= 0) And (SelectedRowIndex < DataGridViewTarget.RowCount - 1) Then
            DataGridViewTarget.CurrentCell = DataGridViewTarget.Rows(SelectedRowIndex).Cells(0)
        End If

    End Sub

    Private Sub MoveRow(Direction As String)
        Dim SelectedRowIndex As Integer
        Dim tmpTaskList As New List(Of Task)
        Dim tf As Boolean

        If Not DataGridViewTarget.SelectedRows.Count = 1 Then
            MsgBox("Select a single row to move", vbOKOnly)
        Else

            SelectedRowIndex = DataGridViewTarget.SelectedRows(0).Index

            'Can't move up from the top
            tf = (SelectedRowIndex = 0) And (Direction = "up")

            'Can't move down from the bottom
            tf = tf Or ((SelectedRowIndex = DataGridViewTarget.Rows.Count - 1) And (Direction = "down"))

            If Not tf Then

                For i As Integer = 0 To Me.TaskList.Count - 1

                    Select Case Direction

                        Case "up"
                            If i = SelectedRowIndex - 1 Then
                                tmpTaskList.Add(Me.TaskList(i + 1))
                            ElseIf i = SelectedRowIndex Then
                                tmpTaskList.Add(Me.TaskList(i - 1))
                            Else
                                tmpTaskList.Add(Me.TaskList(i))
                            End If

                        Case "down"
                            If i = SelectedRowIndex Then
                                tmpTaskList.Add(Me.TaskList(i + 1))
                            ElseIf i = SelectedRowIndex + 1 Then
                                tmpTaskList.Add(Me.TaskList(i - 1))
                            Else
                                tmpTaskList.Add(Me.TaskList(i))
                            End If

                        Case Else
                            MsgBox($"Direction '{Direction}' not recognized")
                    End Select

                Next

                Me.TaskList = tmpTaskList

                If Direction = "up" Then
                    UpdateDataGridView(SelectedRowIndex - 1)
                ElseIf Direction = "down" Then
                    UpdateDataGridView(SelectedRowIndex + 1)
                End If
            End If

        End If

    End Sub

    Private Function GetUniqueTaskDescription(
        tmpTaskList As List(Of Task),
        ProposedDescription As String
        ) As String

        Dim DescriptionList As New List(Of String)
        Dim Description As String = ProposedDescription
        Dim i As Integer

        For Each Task As Task In tmpTaskList
            DescriptionList.Add(Task.Description)
        Next

        i = 2
        While DescriptionList.Contains(Description)
            Description = $"{ProposedDescription} [{CStr(i)}]"
            i += 1
        End While

        Return Description
    End Function


    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click

        Dim DescriptionList As New List(Of String)
        Dim RepeatsList As New List(Of String)

        For Each Task As Task In Me.TaskList
            DescriptionList.Add(Task.Description)
        Next

        DescriptionList.Sort()

        Dim s As String
        Dim s2 As String

        For i = 1 To DescriptionList.Count - 1
            s = DescriptionList(i)
            s2 = DescriptionList(i - 1)
            If s = s2 Then
                If Not RepeatsList.Contains(s) Then
                    RepeatsList.Add(s)
                End If
            End If
        Next

        If RepeatsList.Count = 0 Then
            Me.DialogResult = DialogResult.OK
        Else
            s = $"Task names must be unique{vbCrLf}"
            s = $"{s}Please rename the following:{vbCrLf}"
            For Each s2 In RepeatsList
                s = $"{s}'{s2}'{vbCrLf}"
            Next
            MsgBox(s, vbOKOnly)
        End If
    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.DialogResult = DialogResult.Cancel
    End Sub

    Private Sub FormEditTaskList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.TaskList = New List(Of Task)
        For Each Task As Task In OldTaskList
            If Task.ColorHue = "" Then Task.ColorHue = "Green"
            If Task.ColorSaturation = 0 Then Task.ColorSaturation = 0.2
            If Task.ColorBrightness = 0 Then Task.ColorBrightness = 1
            If Task.ColorR = 0 Then Task.ColorR = 240
            If Task.ColorG = 0 Then Task.ColorG = 255
            If Task.ColorB = 0 Then Task.ColorB = 240

            Me.TaskList.Add(Task)
        Next

        Dim UP As New UtilsPreferences()
        UP.RememberTaskSelections = Me.RememberTaskSelections

        Me.AvailableTasks = New List(Of Task)
        Me.AvailableTasks = UP.BuildTaskListFromScratch(Nothing)



        BuildColumns()

        Dim i As Integer = 0

        For Each SourceTask As Task In Me.AvailableTasks
            DataGridViewSource.Rows.Add({SourceTask.Description})
            DataGridViewSource.Rows(i).DefaultCellStyle.BackColor = Color.FromArgb(SourceTask.ColorR, SourceTask.ColorG, SourceTask.ColorB)
            i += 1
        Next

        DataGridViewSource.Columns.Item(0).Width = DataGridViewSource.Width - 20

        UpdateDataGridView()

    End Sub


    Private Sub FormEditTaskList_Resize(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd
        DataGridViewSource.Columns.Item(0).Width = DataGridViewSource.Width - 20
        DataGridViewTarget.Columns.Item(0).Width = DataGridViewTarget.Width - 20

    End Sub

    Private Sub DataGridViewTarget_CurrentCellDirtyStateChanged(
        ByVal sender As Object,
        ByVal e As EventArgs
        ) Handles DataGridViewTarget.CurrentCellDirtyStateChanged

        If DataGridViewTarget.IsCurrentCellDirty Then
            DataGridViewTarget.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub DataGridViewTarget_CellValueChanged(
        ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs
        ) Handles DataGridViewTarget.CellValueChanged

        Select Case e.ColumnIndex
            Case 0 ' Description
                Dim TextBox As DataGridViewTextBoxCell = CType(DataGridViewTarget.Rows(e.RowIndex).Cells(e.ColumnIndex), DataGridViewTextBoxCell)
                Me.TaskList(e.RowIndex).Description = CStr(TextBox.Value)

                DataGridViewTarget.Invalidate()

            Case Else
                MsgBox($"Column '{e.ColumnIndex}' not processed")

        End Select
    End Sub

    Private Sub ButtonMoveUp_Click(sender As Object, e As EventArgs) Handles ButtonMoveUp.Click
        MoveRow("up")
    End Sub

    Private Sub ButtonMoveDown_Click(sender As Object, e As EventArgs) Handles ButtonMoveDown.Click
        MoveRow("down")
    End Sub

    Private Sub CustomizeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomizeToolStripMenuItem.Click

        Dim FETLCC As New FormEditTaskListChangeColor
        Dim s As String = ""
        Dim i As Integer

        If DataGridViewTarget.SelectedRows.Count = 0 Then
            s = $"{s}No rows are selected.  Click in the column to the left{vbCrLf}"
            s = $"{s}of the task description to select a row.{vbCrLf}"
            MsgBox(s)
            Exit Sub
        End If

        i = DataGridViewTarget.SelectedRows(0).Index
        FETLCC.ColorHue = Me.TaskList(i).ColorHue
        FETLCC.ColorSaturation = Me.TaskList(i).ColorSaturation
        FETLCC.ColorBrightness = Me.TaskList(i).ColorBrightness

        FETLCC.ShowDialog()

        If FETLCC.DialogResult = DialogResult.OK Then
            For Each SelectedRow As DataGridViewRow In DataGridViewTarget.SelectedRows
                i = SelectedRow.Index
                Me.TaskList(i).ColorHue = FETLCC.ColorHue
                Me.TaskList(i).ColorSaturation = FETLCC.ColorSaturation
                Me.TaskList(i).ColorBrightness = FETLCC.ColorBrightness
                Me.TaskList(i).ColorR = FETLCC.ColorR
                Me.TaskList(i).ColorG = FETLCC.ColorG
                Me.TaskList(i).ColorB = FETLCC.ColorB
                Me.TaskList(i).ResetTaskColor()
            Next
            UpdateDataGridView(Me.DGVRow)
        End If
    End Sub

    Private Sub ButtonRemove_Click(sender As Object, e As EventArgs) Handles ButtonRemove.Click
        Dim SelectedRowIndices As New List(Of Integer)
        Dim s As String = ""
        Dim tmpTaskList As New List(Of Task)
        Dim i As Integer

        If DataGridViewTarget.SelectedRows.Count = 0 Then
            s = $"{s}No rows are selected.  Click in the column to the left{vbCrLf}"
            s = $"{s}of the task description to select a row.{vbCrLf}"
            MsgBox(s)
            Exit Sub
        End If

        For Each SelectedRow As DataGridViewRow In DataGridViewTarget.SelectedRows
            SelectedRowIndices.Add(SelectedRow.Index)
        Next

        i = 0
        For Each Task As Task In Me.TaskList
            If Not SelectedRowIndices.Contains(i) Then
                tmpTaskList.Add(Task)
            End If
            i += 1
        Next

        Me.TaskList = tmpTaskList

        Dim ShowRow As Integer = SelectedRowIndices(0)
        If ShowRow > Me.TaskList.Count - 1 Then ShowRow = Me.TaskList.Count - 1

        UpdateDataGridView(ShowRow)

    End Sub

    Private Sub ButtonAdd_Click(sender As Object, e As EventArgs) Handles ButtonAdd.Click
        Dim SelectedRowIndices As New List(Of Integer)
        Dim s As String = ""
        Dim tmpTaskList As New List(Of Task)
        Dim i As Integer
        Dim TaskDescription As String

        Dim UP As New UtilsPreferences

        If DataGridViewSource.SelectedRows.Count = 0 Then
            s = $"{s}No rows are selected.  Click in the column to the left{vbCrLf}"
            s = $"{s}of the task description to select a row.{vbCrLf}"
            MsgBox(s)
            Exit Sub
        End If

        For Each SelectedRow As DataGridViewRow In DataGridViewSource.SelectedRows
            SelectedRowIndices.Add(SelectedRow.Index)
        Next

        i = 0
        For Each Task As Task In Me.TaskList
            tmpTaskList.Add(Task)
            i += 1
        Next

        i = 0
        For Each Task As Task In Me.AvailableTasks
            If SelectedRowIndices.Contains(i) Then
                TaskDescription = GetUniqueTaskDescription(tmpTaskList, Task.Description)
                tmpTaskList.Add(UP.GetNewTaskInstance(AvailableTasks, Task.Name, TaskDescription))
            End If
            i += 1
        Next

        Me.TaskList = tmpTaskList

        UpdateDataGridView()

    End Sub

    Private Sub ButtonHelp_Click(sender As Object, e As EventArgs) Handles ButtonHelp.Click
        Dim UD As New UtilsDocumentation

        Dim Tag As String = "customizing"
        Dim HelpURL = UD.GenerateVersionURL(Tag)
        Diagnostics.Process.Start(HelpURL)

    End Sub

    Private Sub DataGridViewTarget_MouseDown(sender As Object, e As MouseEventArgs) Handles DataGridViewTarget.MouseDown

        Me.DGVRow = DataGridViewTarget.HitTest(e.X, e.Y).RowIndex

        If Me.DGVRow < 0 Then Exit Sub

        If e.Button = MouseButtons.Right Then
            Dim Row As DataGridViewRow = DataGridViewTarget.Rows(Me.DGVRow)

            If Not Row.Selected Then
                DataGridViewTarget.ClearSelection()
                Row.Selected = True
            End If

            Me.ContextMenuStrip1.Show(DataGridViewTarget, New Point(e.X, e.Y))
        End If

    End Sub
End Class