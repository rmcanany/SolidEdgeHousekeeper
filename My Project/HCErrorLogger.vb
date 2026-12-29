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


    Public Sub RequestAbort()
        Me.Abort = True
    End Sub

    Public Function AddLogger(Name As String) As Logger
        Dim tmpLogger As New Logger(Name, Nothing)
        Me.Loggers.Add(tmpLogger)
        Return tmpLogger
    End Function

    Public Function HasErrors(Optional Loggername As String = "") As Boolean
        For Each tmpLogger As Logger In Loggers
            If Loggername = "" OrElse tmpLogger.Name = Loggername Then
                If tmpLogger.HasErrors Then Return True
            End If
        Next
        Return False
    End Function

    Public Function HasWarnings(Optional Loggername As String = "") As Boolean
        For Each tmpLogger As Logger In Loggers
            If Loggername = "" OrElse tmpLogger.Name = Loggername Then
                If tmpLogger.HasWarnings Then Return True
            End If
        Next
        Return False
    End Function

    Public Function HasFeedback(Optional Loggername As String = "") As Boolean
        Return HasErrors(Loggername) OrElse HasWarnings(Loggername)
    End Function

    Public Sub Save()
        Dim Outlist As List(Of String) = FormatReport()

        If Outlist.Count > 0 Then
            IO.File.WriteAllLines(Me.LogfileName, Outlist)
        End If

    End Sub

    Public Function OKToContinue(Optional Prompt As String = "Do you wish to continue?") As Boolean
        ' Errors: Report them and return False.
        ' Warnings only: Report them and let the user decide.
        ' Neither: Return True without showing anything.

        If Me.HasErrors Then
            ReportErrors(UseMessageBox:=True)
            Return False
        End If

        Dim Result As DialogResult = ReportErrors(
        UseMessageBox:=True, Buttons:=MessageBoxButtons.YesNo, Prompt:=Prompt)

        Return Not Result = DialogResult.No
    End Function

    Public Function ReportErrors(
        UseMessageBox As Boolean,
        Optional Buttons As MessageBoxButtons = MessageBoxButtons.OK,
        Optional Prompt As String = ""
        ) As DialogResult

        Dim Result As DialogResult = DialogResult.OK

        If Me.HasFeedback Then
            Save()
            Dim Outlist As List(Of String) = FormatReport()

            ' Windows wraps long lines, so count one extra for every 200 characters.
            Dim NumLines As Integer = 0
            For Each s As String In Outlist
                NumLines += 1 + s.Length \ 200
            Next

            Dim FitsMsgbox As Boolean = NumLines <= 25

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

        If HasFeedback() Then
            For Each tmpLogger As Logger In Loggers
                If tmpLogger.HasFeedback Then
                    BuildOutput(tmpLogger, Outlist, Level:=0)
                End If
            Next
        End If

        Return Outlist
    End Function

    Private Sub BuildOutput(_Logger As Logger, Outlist As List(Of String), Level As Integer)
        Dim Indent As String = StrDup(4 * Level, " ")

        If Level = 0 Then
            If Outlist.Count > 0 Then Outlist.Add("")
            ' When executing tasks, Logger.Name is the file name.  
            ' TODO: Make sure it can't get this far if the file doesn't exist.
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

        For Each Warning As String In _Logger.GetWarnings
            ' Split on carriage returns in the Warning.  Usually only occurs with Exceptions.
            Dim WarningList As List(Of String) = Warning.Split({vbCrLf}, StringSplitOptions.None).ToList
            For Each tmpWarning As String In WarningList
                Outlist.Add($"{Indent}{tmpWarning}")
            Next
        Next

        For Each tmpLogger As Logger In _Logger.Loggers
            If tmpLogger.HasFeedback Then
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
    Public Property HasWarnings As Boolean
    Private Property Warnings As List(Of String)

    ReadOnly Property HasFeedback As Boolean
        Get
            Return HasErrors OrElse HasWarnings
        End Get
    End Property


    Public Sub New(_Name As String, _Parent As Logger)
        Me.Name = _Name
        Me.Parent = _Parent
        Me.Loggers = New List(Of Logger)
        Me.HasErrors = False
        Me.Messages = New List(Of String)
        Me.HasWarnings = False
        Me.Warnings = New List(Of String)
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

    Public Sub AddMessageOnce(Message As String)
        If Not ContainsMessage(NormalizeMessage(Message)) Then AddMessage(Message)
    End Sub

    Public Sub AddWarning(Warning As String)
        Me.HasWarnings = True
        Dim W = $"Warning: {Warning}"
        Me.Warnings.Add(NormalizeMessage(W))

        ' Propagate warning flag up to parent loggers
        Dim tmpParent As Logger = Me.Parent

        While tmpParent IsNot Nothing
            tmpParent.HasWarnings = True
            tmpParent = tmpParent.Parent
        End While

    End Sub

    Public Sub AddWarningOnce(Warning As String)
        Dim W = $"Warning: {Warning}"
        If Not Me.Warnings.Contains(NormalizeMessage(W)) Then AddWarning(Warning)
    End Sub

    Public Function ContainsMessage(Message As String) As Boolean
        ' TODO: Replace with AddMessageOnce in all callers.
        Return Me.Messages.Contains(NormalizeMessage(Message))
    End Function

    Public Function GetMessages() As List(Of String)
        Return Me.Messages
    End Function

    Public Function GetWarnings() As List(Of String)
        Return Me.Warnings
    End Function

    Private Function NormalizeMessage(Message As String) As String
        Message = Message.Replace(vbCrLf, ChrW(182)).Replace(vbLf, ChrW(182)).Replace(vbCr, ChrW(182))
        Message = Message.Replace(ChrW(182), vbCrLf)
        Return Message
    End Function

End Class
