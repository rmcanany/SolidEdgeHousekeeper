Option Strict On

Public Class HCErrorLogger

    Public Property Timestamp As String
    Public Property LogfileName As String
    Public Property Loggers As List(Of Logger)
    Public Property Abort As Boolean


    Public Sub New(CallingProgramName As String)
        ' Create a directory in Temp for the calling program if it does not exist
        Dim DirName As String = $"{IO.Path.GetTempPath}{CallingProgramName}" ' GetTempPath adds trailing backslash.
        If Not IO.Directory.Exists(DirName) Then IO.Directory.CreateDirectory(DirName)

        Me.Timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss")
        Me.LogfileName = $"{DirName}\{Me.Timestamp}.log"
        Me.Loggers = New List(Of Logger)
        Me.Abort = False

    End Sub


    Public Function HasErrors(Loggername As String) As Boolean
        Dim tmpHasErrors As Boolean = False
        For Each tmpLogger As Logger In Loggers
            If tmpLogger.Name = Loggername Then
                tmpHasErrors = tmpLogger.HasErrors
                Exit For
            End If
        Next
        Return tmpHasErrors
    End Function

    Public Sub RequestAbort()
        Me.Abort = True
    End Sub

    Public Function AddLogger(Name As String) As Logger
        Dim tmpLogger As New Logger(Name, Nothing)
        Me.Loggers.Add(tmpLogger)
        Return tmpLogger
    End Function

    Public Function HasErrors() As Boolean
        For Each tmpLogger As Logger In Loggers
            If tmpLogger.HasErrors Then Return True
        Next
        Return False
    End Function

    Public Sub Save()
        Dim Outlist As List(Of String) = FormatReport()

        If Outlist.Count > 0 Then
            IO.File.WriteAllLines(Me.LogfileName, Outlist)
        End If

    End Sub

    Public Function ReportErrors(
        UseMessageBox As Boolean,
        Optional Buttons As MessageBoxButtons = MessageBoxButtons.OK,
        Optional Prompt As String = ""
        ) As DialogResult

        Dim Result As DialogResult = DialogResult.OK

        If Me.HasErrors Then
            Save()
            Dim Outlist As List(Of String) = FormatReport()

            Dim FitsMsgbox As Boolean = Outlist.Count <= 25

            Dim ShowLog As Boolean = Not UseMessageBox OrElse Not FitsMsgbox
            Dim ShowErrMsgbox As Boolean = Not ShowLog
            Dim ShowPromptMsgbox As Boolean = ShowLog AndAlso (Not Buttons = MessageBoxButtons.OK OrElse Not Prompt = "")

            If ShowLog Then
                Try
                    Process.Start(Me.LogfileName) ' Use default application
                Catch ex As Exception
                    Process.Start("notepad.exe", Me.LogfileName) ' Fallback
                End Try
            End If

            If ShowErrMsgbox Then
                Dim Outstring As String = ""
                For Each s As String In Outlist
                    Outstring = $"{Outstring}{s}{vbCrLf}"
                Next
                If Not Prompt = "" Then
                    Outstring = $"{Outstring}{vbCrLf}{Prompt}"
                End If
                Result = MessageBox.Show(Outstring, "Error Logger", Buttons)
            End If

            If ShowPromptMsgbox Then
                Dim s As String = "Please see the report that just opened."
                If Not Prompt = "" Then s = $"{s}{vbCrLf}{vbCrLf}{Prompt}"
                Result = MessageBox.Show(s, "Error Logger", Buttons)
            End If
        End If

        Return Result
    End Function

    Private Function FormatReport() As List(Of String)
        Dim Outlist As New List(Of String)

        If HasErrors() Then
            For Each tmpLogger As Logger In Loggers
                If tmpLogger.HasErrors Then
                    BuildOutput(tmpLogger, Outlist, Level:=0)
                End If
            Next
        End If

        Return Outlist
    End Function

    Private Sub BuildOutput(_Logger As Logger, Outlist As List(Of String), Level As Integer)
        Dim Indent As String = StrDup(4 * Level, " ")

        If Level = 0 Then  ' It's the filename when executing tasks.  In that case a logger file will exist.
            If Outlist.Count > 0 Then Outlist.Add("")
            If FileIO.FileSystem.FileExists(_Logger.Name) Then
                Outlist.Add($"{IO.Path.GetFileName(_Logger.Name)}  Full path: {_Logger.Name}")
            Else  ' It is being used for another purpose than executing tasks.
                Outlist.Add(_Logger.Name)
            End If
        Else
            Outlist.Add($"{Indent}{_Logger.Name}")
        End If

        Indent = StrDup(4 * (Level + 1), " ")

        For Each Message As String In _Logger.GetMessages

            ' Split on carriage returns in the message.  Usually only occurs with Exceptions.
            Dim MessageList As List(Of String) = Message.Split({vbCrLf}, StringSplitOptions.None).ToList

            For Each tmpMessage As String In MessageList
                Outlist.Add($"{Indent}{tmpMessage}")
            Next

        Next

        For Each tmpLogger As Logger In _Logger.Loggers
            If tmpLogger.HasErrors Then
                BuildOutput(tmpLogger, Outlist, Level + 1)
            End If
        Next
    End Sub

End Class

Public Class Logger
    Public Property Name As String
    Public Property Parent As Logger
    Public Property Loggers As List(Of Logger)
    Public Property HasErrors As Boolean
    Private Property Messages As List(Of String)

    Public Sub New(_Name As String, _Parent As Logger)
        Me.Name = _Name
        Me.Parent = _Parent
        Me.Loggers = New List(Of Logger)
        Me.HasErrors = False
        Me.Messages = New List(Of String)
    End Sub

    Public Function AddLogger(Name As String) As Logger
        Dim SubLogger As New Logger(Name, Me)
        Loggers.Add(SubLogger)
        Return SubLogger
    End Function

    Public Sub AddMessage(Message As String)
        Me.HasErrors = True
        Me.Messages.Add(NormalizeMessage(Message))

        ' Propagate error flag up to parent loggers
        Dim tmpParent As Logger = Me.Parent

        While tmpParent IsNot Nothing
            tmpParent.HasErrors = True
            tmpParent = tmpParent.Parent
        End While

    End Sub

    Public Function ContainsMessage(Message As String) As Boolean
        Return Me.Messages.Contains(NormalizeMessage(Message))
    End Function

    Public Function GetMessages() As List(Of String)
        Return Me.Messages
    End Function

    Private Function NormalizeMessage(Message As String) As String
        Message = Message.Replace(vbCrLf, ChrW(182)).Replace(vbLf, ChrW(182)).Replace(vbCr, ChrW(182))
        Message = Message.Replace(ChrW(182), vbCrLf)
        Return Message
    End Function

End Class
