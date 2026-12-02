Option Strict On

Public Class UtilsDocumentation

    Public Function GenerateVersionURL(Tag As String) As String

        ' Builds a URL to the version-specific help page on GitHub.

        ' Old way
        ' To get the BaseURL, on GitHub click the Commits button on the file list header.
        ' Click the top commit on the list.  On that page, click Browse Files.
        ' Click HelpTopics.md.  The URL that opens is the BaseURL.

        ' New way
        ' To update the base URL, run Housekeeper in Release mode, then <CTRL><ALT>-click the main Help button.

        Dim UP As New UtilsPreferences

        Dim Filename As String = UP.GetHelpfileBaseURLFilename
        Dim VersionURL As String = ""

        If Not FileIO.FileSystem.FileExists(Filename) Then
            UpdateBaseURL()
        End If

        Dim Inlist As List(Of String) = IO.File.ReadAllLines(Filename).ToList

        Dim BaseURL As String = Inlist(0)
        VersionURL = $"{BaseURL}#{Tag.Replace("#", "")}"

        Return VersionURL

    End Function

    Public Sub UpdateBaseURL()

        ' Updates <StartupDirectory>\HelpTextBaseURL.txt with the latest commit hash

        ' ###### GET LATEST COMMIT STRING ######

        Dim NewList As List(Of String)
        Dim s As String
        Dim DoubleQuote As Char = Chr(34)
        Dim UP As New UtilsPreferences
        Dim CommitString As String
        Dim BaseURL As String
        Dim HelpfileBaseURLFilename As String
        Dim Outlist As New List(Of String)

        ' Format example (in testing, this was line 1 from the api results)
        '"{""sha"":""dfbcf706c5cc8417d751351d2b56e46983ffbe29"""

        Try
            Dim WC As New System.Net.WebClient
            WC.Headers.Add("User-Agent: Other")  ' Get a 403 error without this.
            s = WC.DownloadString("https://api.github.com/repos/rmcanany/solidedgehousekeeper/commits/master")
        Catch ex As Exception
            MsgBox("Unable to update base url", vbOKOnly)
            Exit Sub
        End Try

        NewList = s.Split(CChar(",")).ToList

        For Each s In NewList
            If s.Contains("sha") Then
                Exit For
            End If
        Next

        s = s.ToLower
        s = s.Replace(DoubleQuote, "")  ' '{""sha"":""dfbcf706c5cc8417d751351d2b56e46983ffbe29""' -> '{sha:dfbcf706c5cc8417d751351d2b56e46983ffbe29'
        s = s.Split(CChar(":"))(1)      ' '{sha:dfbcf706c5cc8417d751351d2b56e46983ffbe29' -> 'dfbcf706c5cc8417d751351d2b56e46983ffbe29'

        CommitString = s

        ' ###### SAVE TO FILE ######

        BaseURL = $"https://github.com/rmcanany/SolidEdgeHousekeeper/blob/{CommitString}/HelpTopics.md"
        Outlist.Add(BaseURL)

        HelpfileBaseURLFilename = UP.GetHelpfileBaseURLFilename
        IO.File.WriteAllLines(HelpfileBaseURLFilename, Outlist)

        If HelpfileBaseURLFilename.Contains(UP.GetHardCodedPath) Then
            s = $"Updated BaseURL, '{BaseURL}'{vbCrLf}{vbCrLf}"
            s = $"{s}Note: Restart the program to update the task HelpURLs."
            MsgBox(s)
        End If

    End Sub

    Public Sub BuildReadmeFile()
        ' Reads all of Readme.md, except the TASK DETAILS section.
        ' Those are generated in this file and added to the output.

        Dim UP As New UtilsPreferences

        If Not UP.RunningDevCode Then
            Exit Sub
        End If

        Dim ReadmeFileName As String = $"{UP.GetHardCodedPath}\README.md"

        Dim HelpTopicsFileName As String = ReadmeFileName.Replace("README", "HelpTopics")

        ' The readme file is not needed on the user's machine.  
        ' StartupPath is hard coded so this hopefully doesn't do anything on their machine.
        Dim StartupPath As String = $"{UP.GetHardCodedPath}\bin\Release"

        Dim TaskListHeader As String = "<!-- Start -->"
        Dim TaskListTrailer As String = "<!-- End -->"
        Dim Proceed As Boolean = True
        Dim i As Integer
        Dim msg As String

        Dim ReadmeIn As String() = Nothing
        Dim ReadmeOut As New List(Of String)

        If FileIO.FileSystem.DirectoryExists(StartupPath) Then
            Try
                ReadmeIn = IO.File.ReadAllLines(ReadmeFileName)
            Catch ex As Exception
                MsgBox($"Error opening {ReadmeFileName}.  Exception: {ex.Message}")
                Proceed = False
            End Try
        Else
            Proceed = False
        End If

        If Proceed Then

            Dim VerbatimMode As Boolean = True

            For i = 0 To ReadmeIn.Count - 1
                If VerbatimMode Then
                    If Not ReadmeIn(i).Contains(TaskListHeader) Then
                        ReadmeOut.Add(ReadmeIn(i))
                    Else
                        VerbatimMode = False
                        ReadmeOut.Add(TaskListHeader)
                        ReadmeOut.Add("")

                        Dim tmpTaskList = UP.BuildTaskListFromScratch(Nothing)

                        ReadmeOut.Add(BuildSectionHTMLString("TASK DETAILS", 2, "SE_asm.png"))
                        ReadmeOut.Add("")

                        For Each Task As Task In tmpTaskList
                            Dim ImageName As String = $"{Task.Name}.png"

                            ReadmeOut.Add(BuildSectionHTMLString(Task.Description, 3, ImageName))
                            ReadmeOut.Add("")

                            ReadmeOut.Add(Task.HelpText)
                            ReadmeOut.Add("")

                            ReadmeOut.Add("</details>") ' Close collapsible section
                            ReadmeOut.Add("")
                        Next

                        ReadmeOut.Add("</details>") ' Close collapsible section
                        ReadmeOut.Add("")

                        ReadmeOut.Add(TaskListTrailer)
                        'ReadmeOut.Add("")
                    End If
                Else
                    If ReadmeIn(i).Contains(TaskListTrailer) Then
                        VerbatimMode = True

                    End If
                End If
            Next

            IO.File.WriteAllLines(ReadmeFileName, ReadmeOut)

            ' This is a copy of the README with all sections expanded.
            ' It is needed for the version-specific help URLs.
            Dim HelpTopicsOut As New List(Of String)
            For Each Line As String In ReadmeOut
                If Line.Contains("<details") And Not Line.Contains("<details open") Then
                    Line = Line.Replace("<details>", "<details open>")
                End If
                HelpTopicsOut.Add(Line)
            Next

            IO.File.WriteAllLines(HelpTopicsFileName, HelpTopicsOut)

        End If

    End Sub

    Private Function BuildSectionHTMLString(
        Title As String,
        HeadingLevel As Integer,
        ImageName As String
        ) As String

        Dim msg As String = ""

        'msg = String.Format("<details><summary><h2 style={0}margin:0px; display:inline-block{0}>", Chr(34))
        'msg = String.Format("{1}<img src={0}My%20Project/media/spacer.png{0}>", Chr(34), msg)
        'msg = String.Format("{1}<img src={0}Resources/SE_asm.png{0}>", Chr(34), msg)
        'msg = String.Format("{1}<img src={0}My%20Project/media/spacer.png{0}>", Chr(34), msg)
        'msg = String.Format("{1}TASK DETAILS</h2></summary>", Chr(34), msg)

        'Dim ImageName As String = Task.Name
        'msg = String.Format("<details><summary><h3 style={0}margin:0px; display:inline-block{0}>", Chr(34))
        'msg = String.Format("{1}<img src={0}My%20Project/media/spacer.png{0}>", Chr(34), msg)
        'msg = String.Format("{1}<img src={0}Resources/{2}.png{0}>", Chr(34), msg, ImageName)
        'msg = String.Format("{1}<img src={0}My%20Project/media/spacer.png{0}>", Chr(34), msg)
        'msg = String.Format("{1}{2}</h3></summary>", Chr(34), msg, Task.Description)

        msg = $"<details><summary><h{HeadingLevel} style=""margin:0px; display:inline-block"">"
        msg = $"{msg}<img src=""My%20Project/media/spacer.png"">"
        msg = $"{msg}<img src=""Resources/{ImageName}"">"
        msg = $"{msg}<img src=""My%20Project/media/spacer.png"">"
        msg = $"{msg}{Title}</h{HeadingLevel}></summary>"

        Return msg

    End Function

End Class
