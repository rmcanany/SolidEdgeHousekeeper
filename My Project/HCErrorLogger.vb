Option Strict On

Public Class HCErrorLogger

    Public Property Timestamp As String
    Public Property LogfileName As String
    Public Property FileLoggers As List(Of Logger)
    Public Property Abort As Boolean


    Public Sub New(CallingProgramName As String)
        ' Create a directory in Temp for the calling program if it does not exist
        Dim DirName As String = $"{IO.Path.GetTempPath}{CallingProgramName}" ' GetTempPath adds trailing backslash.
        If Not IO.Directory.Exists(DirName) Then IO.Directory.CreateDirectory(DirName)

        Me.Timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss")
        Me.LogfileName = $"{DirName}\{Me.Timestamp}.log"
        Me.FileLoggers = New List(Of Logger)
        Me.Abort = False

    End Sub


    Public Function FileLoggerHasErrors(Filename As String) As Boolean
        Dim tmpHasErrors As Boolean = False
        For Each FileLogger As Logger In FileLoggers
            If FileLogger.Name = Filename Then
                tmpHasErrors = FileLogger.HasErrors
                Exit For
            End If
        Next
        Return tmpHasErrors
    End Function

    Public Sub RequestAbort()
        Me.Abort = True
    End Sub

    Public Function AddFile(Name As String) As Logger
        Dim FileLogger As New Logger(Name, Nothing)
        Me.FileLoggers.Add(FileLogger)
        Return FileLogger
    End Function

    Public Function HasErrors() As Boolean
        For Each FileLogger As Logger In FileLoggers
            If FileLogger.HasErrors Then Return True
        Next
        Return False
    End Function

    Public Sub Save()
        Dim Outlist As List(Of String) = FormatReport()

        If Outlist.Count > 0 Then
            IO.File.WriteAllLines(Me.LogfileName, Outlist)
        End If

    End Sub

    Public Sub ReportErrors(UseMessageBox As Boolean)
        If Me.HasErrors Then
            Save()
            Dim Outlist As List(Of String) = FormatReport()

            If Outlist.Count > 25 Then UseMessageBox = False

            If Not UseMessageBox Then
                Try
                    ' Try to use the default application to open the file.
                    Process.Start(Me.LogfileName)
                Catch ex As Exception
                    ' If none, open with notepad.exe
                    Process.Start("notepad.exe", Me.LogfileName)
                End Try
            Else
                Dim Outstring As String = ""
                For Each s As String In Outlist
                    Outstring = $"{Outstring}{s}{vbCrLf}"
                Next

                MsgBox(Outstring, vbOKOnly, "Error Logger")

            End If

        End If

    End Sub

    Private Function FormatReport() As List(Of String)
        Dim Outlist As New List(Of String)

        If HasErrors() Then
            For Each FileLogger As Logger In FileLoggers
                If FileLogger.HasErrors Then
                    BuildOutput(FileLogger, Outlist, Level:=0)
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
                Outlist.Add($"{IO.Path.GetFileName(_Logger.Name)} in {IO.Path.GetDirectoryName(_Logger.Name)}")
            Else  ' It is being used for another purpose than executing tasks.
                Outlist.Add(_Logger.Name)
            End If
        Else
            Outlist.Add($"{Indent}{_Logger.Name}")
            Indent = StrDup(4 * (Level + 1), " ")
        End If

        ' Split on carriage returns in the message.  Usually only occurs with Exceptions.
        ' Wrap long lines, except those that can't be broken, like long paths.

        Dim MaxLength As Integer = 120
        For Each Message As String In _Logger.GetMessages
            Dim MessageList As List(Of String) = Message.Split({vbCrLf}, StringSplitOptions.None).ToList

            For Each tmpMessage As String In MessageList
                If tmpMessage.Length + Indent.Length <= MaxLength Then
                    Outlist.Add($"{Indent}{tmpMessage}")
                Else
                    Dim L As List(Of String) = tmpMessage.Split({CChar(" ")}, StringSplitOptions.RemoveEmptyEntries).ToList
                    Dim NextChunk As String = ""
                    For i = 0 To L.Count - 1
                        If NextChunk = "" Then
                            NextChunk = L(i)
                        End If

                        If i < L.Count - 1 Then
                            If Indent.Length + NextChunk.Length + " ".Length + L(i + 1).Length > MaxLength Then
                                Outlist.Add($"{Indent}{NextChunk}")
                                NextChunk = ""
                            Else
                                NextChunk = $"{NextChunk} {L(i + 1)}"
                            End If
                        Else
                            Outlist.Add($"{Indent}{NextChunk}")
                        End If

                    Next
                End If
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
