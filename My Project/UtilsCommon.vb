Option Strict On

'Imports System.IO
'Imports System.Reflection
'Imports System.Text.RegularExpressions
'Imports ExcelDataReader
'Imports PanoramicData.NCalcExtensions

Public Class UtilsCommon

    Public tmpList As Collection

    Private RootReachables As Dictionary(Of String, Boolean) = New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase)


    Public Enum CheckSEFileConstants
        OK
        PathTooLong
        FileNotFound
        RootNotReachable
        IllegalFilename
        NotSolidEdgeFile
        RelativePath
        UnauthorizedAccess
    End Enum

    Public Function CheckSEFile(
        ByVal FileName As String,
        CheckExists As Boolean
        ) As (Status As CheckSEFileConstants, FileInfo As IO.FileInfo)

        ' Checks the filename first, then the file itself.
        ' Filename problems include empty string, illegal characters (*|>...), and a few others.
        ' File problems include file not found, root not reachable, and permission issues.

        ' Doesn't check if the file can be opened in SE.  Corrupt files, etc. pass the test.

        Dim ValidExtensions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {".par", ".psm", ".asm", ".dft"}

        Dim Extension As String = GetExtension(FileName)
        Dim Directory As String = GetDirectoryName(FileName)
        Dim HasBadFolderName As Boolean = False

        If Directory IsNot Nothing Then
            Dim tmpParts As List(Of String) = Directory.Split({"\"c, "/"c}).ToList
            For Each tmpPart As String In tmpParts
                If tmpPart.EndsWith(" ") OrElse tmpPart.EndsWith(".") Then
                    HasBadFolderName = True
                    Exit For
                End If
            Next
        End If

        Dim Status As CheckSEFileConstants = CheckSEFileConstants.OK
        Dim FileInfo As IO.FileInfo = Nothing

        If FileName Is Nothing Then
            Status = CheckSEFileConstants.IllegalFilename
        ElseIf FileName.Trim = "" OrElse FileName.EndsWith(" ") OrElse FileName.EndsWith(".") Then
            Status = CheckSEFileConstants.IllegalFilename
        ElseIf FileName.Length > 259 Then
            Status = CheckSEFileConstants.PathTooLong
        ElseIf Not ValidExtensions.Contains(Extension) Then
            Status = CheckSEFileConstants.NotSolidEdgeFile
        ElseIf Not IO.Path.IsPathRooted(FileName) Then
            Status = CheckSEFileConstants.RelativePath
        ElseIf Directory.Length > 247 Then
            Status = CheckSEFileConstants.PathTooLong
        ElseIf HasBadFolderName Then
            Status = CheckSEFileConstants.IllegalFilename
        ElseIf Not IsRootReachable(FileName) Then
            Status = CheckSEFileConstants.RootNotReachable
        Else
            Try
                FileInfo = New IO.FileInfo(FileName)
                If CheckExists Then
                    If Not FileInfo.Exists Then
                        Status = CheckSEFileConstants.FileNotFound
                    End If
                End If
            Catch ex As Security.SecurityException
                Status = CheckSEFileConstants.UnauthorizedAccess
            Catch ex As UnauthorizedAccessException
                Status = CheckSEFileConstants.UnauthorizedAccess
            Catch ex As ArgumentException
                Status = CheckSEFileConstants.IllegalFilename
            Catch ex As Exception
                Status = CheckSEFileConstants.IllegalFilename
            End Try
        End If

        Return (Status, FileInfo)
    End Function

    Public Function CreateLVFilesTooltip(
         Status As CheckSEFileConstants,
         FileInfo As IO.FileInfo
         ) As String

        Dim Tooltip As String = ""

        Select Case Status
            Case CheckSEFileConstants.OK
                Tooltip = $"Size: {(FileInfo.Length / 1024).ToString("0")} KB{vbCrLf}"
                Tooltip = $"{Tooltip}Date created: {FileInfo.CreationTime.ToShortDateString()}{vbCrLf}"
                Tooltip = $"{Tooltip}Date modified: {FileInfo.LastWriteTime.ToShortDateString()}"
            Case UtilsCommon.CheckSEFileConstants.FileNotFound
                Tooltip = "File not found"
            Case UtilsCommon.CheckSEFileConstants.PathTooLong
                Tooltip = "Path name too long"
            Case UtilsCommon.CheckSEFileConstants.RootNotReachable
                Tooltip = "Drive did not respond"
            Case Else
                Tooltip = "Could not be processed"
        End Select

        Return Tooltip
    End Function

    Public Function IsRootReachable(Path As String) As Boolean

        ' \\server\share\a\b\c.par, -> \\server\share
        ' D:\Projects\a\b.par, -> D:\
        ' a.par -> ""

        Dim TargetCount As Integer
        If Path.StartsWith("\\") Then
            TargetCount = 4
        Else
            TargetCount = 1
        End If

        Dim EndIdx As Integer
        Dim SlashCount As Integer = 0
        For EndIdx = 0 To Path.Length - 1
            If Path(EndIdx) = "\" Then SlashCount += 1
            If SlashCount = TargetCount Then Exit For
        Next

        Dim Root As String = Nothing

        If SlashCount = TargetCount Then
            If TargetCount = 1 Then EndIdx += 1  ' Keep the trailing \ on local drives
            Root = Path.Substring(0, EndIdx)
        Else
            Root = ""
        End If

        If Not Me.RootReachables.ContainsKey(Root) Then
            Me.RootReachables(Root) = IO.Directory.Exists(Root)
        End If

        Return Me.RootReachables(Root)

    End Function

    Public Function IsSEFileReadable(Filename As String) As Boolean
        ' Checks that a file is a Solid Edge document, without opening it in SE.
        ' SE files are OLE compound documents.  The OLE root entry holds a CLSID
        ' identifying the program that owns the file, one per SE file type.
        ' Any of the SE CLSIDs is accepted, regardless of extension.  A .par renamed to .psm still passes.
        ' Does not detect damage inside an otherwise valid SE file.

        ' In order: .par, .psm, .asm, .asm (family of assemblies or alternate positions), .dft
        Dim SEClsids As New List(Of Guid) From {
            New Guid("23C52E80-4698-11CE-B307-0800363A1E02"),
            New Guid("DD8522E0-2375-11D0-AC05-080036FD1802"),
            New Guid("00C6BF00-483B-11CE-951A-08003601BE52"),
            New Guid("04D613A0-A322-40B5-A2A4-36CA0DE6F5D9"),
            New Guid("016B11FB-CDC0-11CE-A035-08003601E53B")
            }

        Try
            Using fs As New IO.FileStream(Filename, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite)

                ' ## OLE signature, first 8 bytes of the 512-byte header ##
                Dim Header(511) As Byte          ' VB array size is the upper bound, so (511) means 512 bytes
                If Not ReadBytes(fs, Header) Then Return False

                Dim Signature As Byte() = {&HD0, &HCF, &H11, &HE0, &HA1, &HB1, &H1A, &HE1}
                For i = 0 To Signature.Length - 1
                    If Header(i) <> Signature(i) Then Return False
                Next

                ' ## Locate the root entry ##
                ' Sector size is 2^(value at &H1E), usually 512.  First directory sector number is at &H30.
                ' Sector N starts after the header, at (N + 1) * SectorSize.
                ' The root entry is always the first entry of the first directory sector.
                ' Its CLSID is the 16 bytes at offset 80 within the entry.
                Dim SectorShift As Integer = BitConverter.ToUInt16(Header, &H1E)
                If SectorShift < 7 OrElse SectorShift > 16 Then Return False   ' Spec allows 9 or 12.  Anything wild means a bad header.
                Dim SectorSize As Long = 1L << SectorShift
                Dim DirStart As Long = BitConverter.ToInt32(Header, &H30)
                If DirStart < 0 Then Return False

                Dim ClsidOffset As Long = (DirStart + 1) * SectorSize + 80
                If ClsidOffset + 16 > fs.Length Then Return False

                fs.Position = ClsidOffset
                Dim ClsidBytes(15) As Byte
                If Not ReadBytes(fs, ClsidBytes) Then Return False

                Return SEClsids.Contains(New Guid(ClsidBytes))

            End Using
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Function ReadBytes(fs As IO.FileStream, Buffer As Byte()) As Boolean
        ' FileStream.Read can return fewer bytes than asked for.  Keep reading until the buffer is full.
        ' Returns False if the file ends first.
        Dim Offset As Integer = 0
        While Offset < Buffer.Length
            Dim n As Integer = fs.Read(Buffer, Offset, Buffer.Length - Offset)
            If n <= 0 Then Return False
            Offset += n
        End While
        Return True
    End Function

    Public Function GetDirectoryName(FilePath As String) As String
        Return GetDirectoryFilenameExtension(FilePath).Directory
    End Function

    Public Function GetFileName(FilePath As String) As String
        Return GetDirectoryFilenameExtension(FilePath).Filename
    End Function

    Public Function GetExtension(FilePath As String) As String
        Return GetDirectoryFilenameExtension(FilePath).Extension
    End Function

    Private Function GetDirectoryFilenameExtension(FilePath As String) As (Directory As String, Filename As String, Extension As String)
        ' Gets a file path's directory, filename and extension using string methods.  
        ' Unlike the IO library, this does not throw exceptions on
        ' missing or illegally-named files.

        Dim Directory As String
        Dim Filename As String
        Dim Extension As String

        If FilePath Is Nothing Then
            Return (Nothing, Nothing, Nothing)
        End If

        Dim SlashIdx As Integer = FilePath.LastIndexOfAny({"\"c, "/"c})

        If SlashIdx = -1 Then
            Directory = ""
            Filename = FilePath
        ElseIf SlashIdx = 0 Then ' '\x.par'
            Directory = ""
            Filename = FilePath.Substring(1)
        ElseIf SlashIdx = 2 AndAlso FilePath.Substring(1, 1) = ":" Then ' 'C:\x.par'
            Directory = FilePath.Substring(0, SlashIdx + 1) ' Include trailing '\'
            Filename = FilePath.Substring(SlashIdx + 1)
        Else
            Directory = FilePath.Substring(0, SlashIdx) ' Do not include trailing '\'
            Filename = FilePath.Substring(SlashIdx + 1)
        End If

        Dim DotIdx As Integer = Filename.LastIndexOf("."c)
        If DotIdx = -1 Then
            Extension = ""
        Else
            Extension = Filename.Substring(DotIdx)
            If Extension = "." Then Extension = ""
        End If

        Return (Directory, Filename, Extension)
    End Function

    Public Sub GetOccurrenceDocs(
        SEDoc As SolidEdgeAssembly.AssemblyDocument,
        ByRef DocList As List(Of SolidEdgeFramework.SolidEdgeDocument))

        ' ###### See UtilsOccurrences for more options

        For Each Occurrence As SolidEdgeAssembly.Occurrence In SEDoc.Occurrences
            Dim OccDoc As SolidEdgeFramework.SolidEdgeDocument = CType(Occurrence.OccurrenceDocument, SolidEdgeFramework.SolidEdgeDocument)

            If Not DocList.Contains(OccDoc) Then DocList.Add(OccDoc)

            Dim Filename = GetFOAFilename(OccDoc.FullName)
            If IO.File.Exists(Filename) And IO.Path.GetExtension(Filename) = ".asm" Then
                GetOccurrenceDocs(CType(OccDoc, SolidEdgeAssembly.AssemblyDocument), DocList)
            End If
        Next
    End Sub

    Public Sub FindLinked(DMDoc As RevisionManager.Document)

        Dim Filename As String

        Dim LinkedDocs As RevisionManager.LinkedDocuments
        Dim LinkedDoc As RevisionManager.Document

        ' Loop through the items in the assembly
        LinkedDocs = CType(DMDoc.LinkedDocuments, RevisionManager.LinkedDocuments)

        If Not IsNothing(LinkedDocs) Then
            For Each LinkedDoc In LinkedDocs
                Filename = LinkedDoc.FullName
                If Not tmpList.Contains(Filename) Then

                    tmpList.Add(Filename, Filename)

                    If IO.Path.GetExtension(Filename).ToLower = ".asm" Then
                        ' there is a problem in traversing back up through the tree that throws an exception, so using a try-catch.
                        Try
                            FindLinked(LinkedDoc)
                        Catch ex As Exception
                            'MsgBox("Problem with traversing back up the tree " & objLinkedDocs(i).fullname)
                        End Try
                    End If
                End If
            Next
        End If

    End Sub

    Public Function GetDocRange(SEDoc As SolidEdgeFramework.SolidEdgeDocument) As List(Of Double)
        ' Returns range in a list.  The order is X, Y, Z
        Dim Range As New List(Of Double)
        Dim ModelX As Double
        Dim ModelY As Double
        Dim ModelZ As Double
        Dim XMin As Double
        Dim YMin As Double
        Dim ZMin As Double
        Dim XMax As Double
        Dim YMax As Double
        Dim ZMax As Double

        Dim Models As SolidEdgePart.Models = Nothing

        Dim DocType As String = GetDocType(SEDoc)

        Select Case DocType
            Case "asm"
                Dim tmpAsm As SolidEdgeAssembly.AssemblyDocument = CType(SEDoc, SolidEdgeAssembly.AssemblyDocument)
                tmpAsm.Range(XMin, YMin, ZMin, XMax, YMax, ZMax)
                ModelX = XMax - XMin
                ModelY = YMax - YMin
                ModelZ = ZMax - ZMin

            Case "par"
                Dim tmpPar As SolidEdgePart.PartDocument = CType(SEDoc, SolidEdgePart.PartDocument)
                Models = tmpPar.Models

            Case "psm"
                Dim tmpPsm As SolidEdgePart.SheetMetalDocument = CType(SEDoc, SolidEdgePart.SheetMetalDocument)
                Models = tmpPsm.Models

            Case Else
                MsgBox($"UtilsCommon DocType '{DocType}' not recognized")
        End Select

        If (DocType = "par") Or (DocType = "psm") Then

            Dim Model As SolidEdgePart.Model
            Dim Body As SolidEdgeGeometry.Body

            'Dim UF As New UtilsFeatures
            Dim PointsList As New List(Of Double)
            Dim tmpPointsList As New List(Of Double)
            Dim Point As Double

            If (Models.Count = 0) Then
                ModelX = 0
                ModelY = 0
                ModelZ = 0
            Else
                For Each Model In Models
                    ' Some Models do not have a Body
                    Try
                        Body = CType(Model.Body, SolidEdgeGeometry.Body)
                        tmpPointsList = GetBodyRange(Body)
                        If PointsList.Count = 0 Then
                            For Each Point In tmpPointsList
                                PointsList.Add(Point)
                            Next
                        Else
                            For i As Integer = 0 To 2
                                If tmpPointsList(i) < PointsList(i) Then
                                    PointsList(i) = tmpPointsList(i)
                                End If
                            Next
                            For i As Integer = 3 To 5
                                If tmpPointsList(i) > PointsList(i) Then
                                    PointsList(i) = tmpPointsList(i)
                                End If
                            Next
                        End If

                    Catch ex As Exception
                        ModelX = 0
                        ModelY = 0
                        ModelZ = 0
                    End Try
                Next

                ModelX = PointsList(3) - PointsList(0) ' XMax - XMin
                ModelY = PointsList(4) - PointsList(1) ' YMax - YMin
                ModelZ = PointsList(5) - PointsList(2) ' ZMax - ZMin

            End If

        End If

        Range.Add(ModelX)
        Range.Add(ModelY)
        Range.Add(ModelZ)

        Return Range
    End Function

    Public Function GetBodyRange(Body As SolidEdgeGeometry.Body) As List(Of Double)
        Dim minmax As New List(Of Double)
        Dim MinRangePoint = Array.CreateInstance(GetType(Double), 3)
        Dim MaxRangePoint = Array.CreateInstance(GetType(Double), 3)
        Dim Point As Double

        Body.GetRange(MinRangePoint, MaxRangePoint)

        For Each Point In MinRangePoint
            minmax.Add(Point)
        Next
        For Each Point In MaxRangePoint
            minmax.Add(Point)
        Next

        Return minmax

    End Function


    Public Function GetDocType(SEDoc As SolidEdgeFramework.SolidEdgeDocument) As String
        ' See SolidEdgeFramework.DocumentTypeConstants

        ' If the type is not recognized, the empty string is returned.
        Dim DocType As String = ""

        If Not IsNothing(SEDoc) Then
            Select Case SEDoc.Type

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igAssemblyDocument
                    DocType = "asm"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igWeldmentAssemblyDocument
                    DocType = "asm"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igSyncAssemblyDocument
                    DocType = "asm"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igPartDocument
                    DocType = "par"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igSyncPartDocument
                    DocType = "par"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igSheetMetalDocument
                    DocType = "psm"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igSyncSheetMetalDocument
                    DocType = "psm"

                Case Is = SolidEdgeFramework.DocumentTypeConstants.igDraftDocument
                    DocType = "dft"

                Case Else
                    MsgBox($"UtilsCommon DocType '{DocType}' not recognized")
            End Select
        End If

        Return DocType
    End Function


    Public Function FormatMsgBoxText(
        ErrorList As List(Of String),
        Title As String,
        Optional MaxErrorsToShow As Integer = 20
        ) As String

        Dim ErrorMessage As String = ""

        If Not ErrorList.Count = 0 Then
            Dim s As String = ""
            Dim Indent As String = "    "
            If MaxErrorsToShow <= 0 Then MaxErrorsToShow = 1

            For i As Integer = 0 To ErrorList.Count - 1
                s = $"{s}{Indent}{ErrorList(i)}{vbCrLf}"
                If i = MaxErrorsToShow - 1 Then Exit For
            Next

            If ErrorList.Count > MaxErrorsToShow Then
                ErrorMessage = $"{Title}{vbCrLf}"
                ErrorMessage = $"{ErrorMessage}{Indent}(Showing {MaxErrorsToShow} of {ErrorList.Count}){vbCrLf}"
            Else
                ErrorMessage = $"{Title}{vbCrLf}"
            End If

            ErrorMessage = $"{ErrorMessage}{s}"
        End If

        Return ErrorMessage
    End Function


    '###### DIMENSIONS AND VARIABLES ######

    Public Function GetDocDimensions(SEDoc As SolidEdgeFramework.SolidEdgeDocument
    ) As Dictionary(Of String, SolidEdgeFrameworkSupport.Dimension)
        Dim DocDimensionDict As New Dictionary(Of String, SolidEdgeFrameworkSupport.Dimension)

        Dim Variables As SolidEdgeFramework.Variables = Nothing
        Dim VariableListObject As SolidEdgeFramework.VariableList = Nothing
        Dim Variable As SolidEdgeFramework.variable = Nothing
        Dim Dimension As SolidEdgeFrameworkSupport.Dimension = Nothing
        Dim VariableTypeName As String

        Try
            Variables = DirectCast(SEDoc.Variables, SolidEdgeFramework.Variables)

            VariableListObject = DirectCast(Variables.Query(pFindCriterium:="*",
                                  NamedBy:=SolidEdgeConstants.VariableNameBy.seVariableNameByBoth,
                                  VarType:=SolidEdgeConstants.VariableVarType.SeVariableVarTypeBoth),
                                  SolidEdgeFramework.VariableList)

            ' Populate dictionary
            For Each VariableListItem In VariableListObject.OfType(Of Object)()
                VariableTypeName = Microsoft.VisualBasic.Information.TypeName(VariableListItem)

                If VariableTypeName.ToLower() = "dimension" Then
                    Dimension = CType(VariableListItem, SolidEdgeFrameworkSupport.Dimension)
                    DocDimensionDict(Dimension.DisplayName) = Dimension
                End If
            Next

        Catch ex As Exception
        End Try

        Return DocDimensionDict
    End Function

    Public Function GetDocVariables(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        UseDisplayName As Boolean
        ) As Dictionary(Of String, SolidEdgeFramework.variable)

        Dim DocVariableDict As New Dictionary(Of String, SolidEdgeFramework.variable)

        Dim Variables As SolidEdgeFramework.Variables = Nothing
        Dim VariableListObject As SolidEdgeFramework.VariableList = Nothing
        Dim Variable As SolidEdgeFramework.variable = Nothing
        Dim Dimension As SolidEdgeFrameworkSupport.Dimension = Nothing
        Dim VariableTypeName As String

        Try
            Variables = DirectCast(SEDoc.Variables, SolidEdgeFramework.Variables)

            VariableListObject = DirectCast(Variables.Query(pFindCriterium:="*",
                                  NamedBy:=SolidEdgeConstants.VariableNameBy.seVariableNameByBoth,
                                  VarType:=SolidEdgeConstants.VariableVarType.SeVariableVarTypeBoth),
                                  SolidEdgeFramework.VariableList)

            ' Populate dictionary
            For Each VariableListItem In VariableListObject.OfType(Of Object)()
                VariableTypeName = Microsoft.VisualBasic.Information.TypeName(VariableListItem)

                If VariableTypeName.ToLower() = "variable" Then
                    Variable = CType(VariableListItem, SolidEdgeFramework.variable)
                    If UseDisplayName Then
                        DocVariableDict(Variable.DisplayName) = Variable
                    Else
                        DocVariableDict(Variable.Name) = Variable
                    End If
                End If
            Next

        Catch ex As Exception
        End Try

        Return DocVariableDict
    End Function

    Public Function IsVariablePresent(SEDoc As SolidEdgeFramework.SolidEdgeDocument, VariableName As String) As Boolean
        Dim VariableFound As Boolean = False
        Dim DocVariableDict As New Dictionary(Of String, SolidEdgeFramework.variable)

        Dim UseDisplayName As Boolean = False
        DocVariableDict = GetDocVariables(SEDoc, UseDisplayName)
        VariableFound = False

        For Each Key As String In DocVariableDict.Keys
            If Key.ToLower = VariableName.ToLower Then
                VariableFound = True
                Exit For
            End If
        Next

        Return VariableFound
    End Function

    Public Function IsDimensionPresent(SEDoc As SolidEdgeFramework.SolidEdgeDocument, DimensionName As String) As Boolean
        Dim DimensionFound As Boolean = False
        Dim DocDimensionDict As New Dictionary(Of String, SolidEdgeFrameworkSupport.Dimension)

        DocDimensionDict = GetDocDimensions(SEDoc)
        DimensionFound = False

        For Each Key As String In DocDimensionDict.Keys
            If Key.ToLower = DimensionName.ToLower Then
                DimensionFound = True
                Exit For
            End If
        Next

        Return DimensionFound
    End Function

    Public Function GetUnitType(Name As String) As SolidEdgeConstants.UnitTypeConstants
        Dim UnitType As SolidEdgeConstants.UnitTypeConstants

        UnitType = SolidEdgeConstants.UnitTypeConstants.igUnitDistance

        For Each UnitTypeConstant As SolidEdgeConstants.UnitTypeConstants In System.Enum.GetValues(GetType(SolidEdgeConstants.UnitTypeConstants))
            If Name = UnitTypeConstant.ToString.Replace("igUnit", "") Then
                UnitType = UnitTypeConstant
                Exit For
            End If
        Next

        Return UnitType
    End Function


    Public Function GetSheets(
        Doc As SolidEdgeDraft.DraftDocument,
        SectionType As String
        ) As List(Of SolidEdgeDraft.Sheet)

        Dim SheetList As New List(Of SolidEdgeDraft.Sheet)
        Dim Sheet As SolidEdgeDraft.Sheet
        Dim Section As SolidEdgeDraft.Section = Nothing
        Dim SectionSheets As SolidEdgeDraft.SectionSheets
        Dim SheetGroups As SolidEdgeDraft.SheetGroups
        Dim SheetGroup As SolidEdgeDraft.SheetGroup

        Dim count As Integer

        If SectionType = "Working" Then
            Section = Doc.Sections.WorkingSection
        ElseIf SectionType = "Background" Then
            Section = Doc.Sections.BackgroundSection
        ElseIf SectionType = "2DModel" Then
            Section = Doc.Sections.WorkingSection  ' Ignored below
        ElseIf SectionType = "UserGenerated" Then
            Section = Doc.Sections.WorkingSection
            SheetGroups = CType(Doc.SheetGroups, SolidEdgeDraft.SheetGroups)
        ElseIf SectionType = "AutoGenerated" Then
            Section = Doc.Sections.WorkingSection
            SheetGroups = CType(Doc.SheetGroups, SolidEdgeDraft.SheetGroups)
        Else
            MsgBox($"SectionType '{SectionType}' not recognized.  Quitting...")
        End If

        SectionSheets = Section.Sheets

        If (SectionType = "Working") Or (SectionType = "Background") Then
            For Each Sheet In SectionSheets.OfType(Of SolidEdgeDraft.Sheet)()
                SheetList.Add(Sheet)
            Next

        ElseIf (SectionType = "2DModel") Then
            SheetList.Add(Doc.Sections.Get2DModelSheet)

        Else  ' So, 'UserGenerated' or 'AutoGenerated'
            SheetGroups = CType(Doc.SheetGroups, SolidEdgeDraft.SheetGroups)

            ' 'count' is an index on SheetGroups.  The first SheetGroup is user generated.
            ' The others appear to be automatically generated for PartsLists
            count = 0

            For Each SheetGroup In SheetGroups
                For Each Sheet In SheetGroup.Sheets.OfType(Of SolidEdgeDraft.Sheet)()
                    If (SectionType = "UserGenerated") And (count = 0) Then
                        SheetList.Add(Sheet)
                    End If
                    If (SectionType = "AutoGenerated") And (count > 0) Then
                        SheetList.Add(Sheet)
                    End If
                Next
                count += 1
            Next
        End If

        Return SheetList

    End Function

    Public Function GlobToRegex(GlobString As String) As String

        Dim wildcard As String = GlobString
        Dim outstring As String = ""
        Dim in_character_class As Boolean = False
        Dim r As String

        For i As Integer = 0 To Len(wildcard) - 1
            If in_character_class Then
                If wildcard(i) = "]" Then
                    in_character_class = False
                    outstring = outstring + "_META_CLOSE_BRACKET_"
                ElseIf wildcard(i) = "*" Then
                    outstring = outstring + "_LITERAL_ASTERIX_"
                ElseIf wildcard(i) = "?" Then
                    outstring = outstring + "_LITERAL_QUESTION_MARK_"
                ElseIf wildcard(i) = "[" Then
                    outstring = outstring + "_LITERAL_OPEN_BRACKET_"
                ElseIf wildcard(i) = "#" Then
                    outstring = outstring + "_LITERAL_HASH_MARK_"
                Else
                    outstring = outstring + wildcard(i)
                End If
            Else
                If wildcard(i) = "[" Then
                    in_character_class = True
                    outstring = outstring + "_META_OPEN_BRACKET_"
                Else
                    outstring = outstring + wildcard(i)
                End If
            End If
        Next

        r = Text.RegularExpressions.Regex.Escape(outstring)

        r = r.Replace("\*", ".*")
        r = r.Replace("\?", ".")
        r = r.Replace("\[", "[")
        ' r = r.Replace("[!", "[^")
        r = r.Replace("_META_OPEN_BRACKET_!", "[^")
        r = r.Replace("_META_OPEN_BRACKET_", "[")
        r = r.Replace("\#", "[0-9]")
        r = r.Replace("_LITERAL_OPEN_BRACKET_", "\[")
        r = r.Replace("_META_CLOSE_BRACKET_", "]")
        r = r.Replace("_LITERAL_ASTERIX_", "\*")
        r = r.Replace("_LITERAL_QUESTION_MARK_", "\?")
        r = r.Replace("_LITERAL_HASH_MARK_", "\#")

        ' The following prevents a second match on the ending empty string.
        ' https://stackoverflow.com/questions/52351217/why-do-some-regex-engines-match-twice-in-a-single-input-string/52352744#52352744
        If r = ".*" Then
            r = "^.*"
        End If

        Return r

    End Function

    Public Function ReadExcel(FileName As String) As List(Of String)

        Dim tmpList As New List(Of String)

        Using stream = System.IO.File.Open(FileName, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite)
            ' Auto-detect format, supports:
            '  - Binary Excel files (2.0-2003 format; *.xls)
            '  - OpenXml Excel files (2007 format; *.xlsx, *.xlsb)
            Using reader = ExcelDataReader.ExcelReaderFactory.CreateReader(stream)
                ' Choose one of either 1 or 2:

                ' 1. Use the reader methods

                'Do
                '    While reader.Read()
                '        tmpList.Add(CStr(reader.GetValue(0)))
                '    End While
                'Loop While reader.NextResult()

                While reader.Read()
                    tmpList.Add(If(CStr(reader.GetValue(0)), "").Trim) ' Empty cells converted from Nothing to ""
                End While

                '' 2. Use the AsDataSet extension method
                'Dim result = reader.AsDataSet()

                '' The result of each spreadsheet is in result.Tables
            End Using
        End Using

        Return tmpList

    End Function


    Public Sub SaveAsPNG(
        View As SolidEdgeFramework.View,
        NewFilename As String,
        ErrorLogger As Logger
        )

        Dim TempFilename As String = NewFilename.Replace(".png", "-Housekeeper.tif")

        Try

            View.SaveAsImage(TempFilename)

            Try

                Using fs As New IO.FileStream(TempFilename, IO.FileMode.Open, IO.FileAccess.Read)
                    System.Drawing.Image.FromStream(fs).Save(NewFilename, Imaging.ImageFormat.Png)
                End Using

                IO.File.Delete(TempFilename)

            Catch ex As Exception
                ErrorLogger.AddMessage($"Unable to save '{NewFilename}'.  Exception: {ex.Message}")
            End Try

        Catch ex As Exception
            ErrorLogger.AddMessage($"Unable to save '{TempFilename}'.  Exception: {ex.Message}")
        End Try

    End Sub

    Public Function GetFOAFilename(SEDocFullName As String) As String
        Return GetFOASplit(SEDocFullName).Filename
    End Function

    Public Function GetFOAMembername(SEDocFullName As String) As String
        Return GetFOASplit(SEDocFullName).Membername
    End Function

    Private Function GetFOASplit(SEDocFullName As String) As (Filename As String, Membername As String)
        ' C:\Proj\AA.asm
        ' C:\Proj\AA.asm!M1
        ' C:\Proj\!AA.asm
        ' C:\Proj\!AA.asm!M1
        ' AA.asm
        ' AA.asm!M1
        ' !!AA.asm
        ' C:\Proj\My.asm!AA.asm

        ' Member names cannot contain "!" or ".", among a few others.

        Dim SlashIdx As Integer = SEDocFullName.LastIndexOf("\"c)   ' -1 if no folder
        Dim BangIdx As Integer = SEDocFullName.LastIndexOf("!"c)    ' -1 if no "!"

        Dim Filename As String
        Dim Membername As String

        If BangIdx > SlashIdx Then                                  ' C:\Proj\AA.asm!M1, C:\Proj\!AA.asm, AA.asm!M1, !!AA.asm
            Dim BeforeText = SEDocFullName.Substring(0, BangIdx)
            Dim AfterText = SEDocFullName.Substring(BangIdx + 1)
            Dim IsMember = BeforeText.EndsWith(".asm", StringComparison.OrdinalIgnoreCase) And Not AfterText.Contains(".")
            If Not IsMember Then
                Filename = SEDocFullName
                Membername = ""
            Else
                Filename = BeforeText
                Membername = AfterText
            End If
        Else                                                          ' C:\Proj\AA.asm, C:\!Proj\AA.asm, AA.asm
            Filename = SEDocFullName
            Membername = ""
        End If

        Return (Filename, Membername)

    End Function

    Public Function CompareListOfColumns(A As List(Of PropertyColumn), B As List(Of PropertyColumn)) As Boolean
        Dim IsEqual As Boolean = True

        If A Is Nothing Or B Is Nothing Then
            IsEqual = False
        End If

        If IsEqual Then
            If Not A.Count = B.Count Then
                IsEqual = False
            End If
        End If

        If IsEqual Then
            Dim AJSON As String
            Dim BJSON As String
            For i As Integer = 0 To A.Count - 1
                AJSON = A(i).ToJSON
                BJSON = B(i).ToJSON
                IsEqual = AJSON = BJSON
                If Not IsEqual Then Exit For
            Next
        End If

        Return IsEqual
    End Function

    Public Function CompareListOfJSON(A As List(Of String), B As List(Of String)) As Boolean
        Dim IsEqual As Boolean = True

        If A Is Nothing Or B Is Nothing Then
            IsEqual = False
        End If

        If IsEqual Then
            If Not A.Count = B.Count Then
                IsEqual = False
            End If
        End If

        If IsEqual Then
            For i As Integer = 0 To A.Count - 1
                IsEqual = A(i) = B(i)
                If Not IsEqual Then Exit For
            Next
        End If

        Return IsEqual
    End Function



    '###### PROPERTY FUNCTIONS ######

    Public Function GetPropValue(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        PropertySetName As String,
        PropertyName As String,
        ModelLinkIdx As Integer,
        AddProp As Boolean
        ) As Object

        Dim PropValue As Object = Nothing

        PropValue = ProcessSpecialProperty(SEDoc, PropertySetName, PropertyName, ModelLinkIdx)

        If PropValue Is Nothing Then
            Dim Prop As SolidEdgeFramework.Property

            Prop = GetProp(SEDoc, PropertySetName, PropertyName, ModelLinkIdx, AddProp)

            If Prop IsNot Nothing Then
                PropValue = Prop.Value
            End If
        End If

        Return PropValue

    End Function

    Public Function SetPropValue(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        PropertySetName As String,
        PropertyName As String,
        ModelLinkIdx As Integer,
        AddProp As Boolean,
        PropValue As Object,
        ErrorLogger As Logger
        ) As Boolean

        Dim Success As Boolean = True

        Dim PropertySets As SolidEdgeFramework.PropertySets
        Dim Prop As SolidEdgeFramework.Property

        PropertySets = CType(SEDoc.Properties, SolidEdgeFramework.PropertySets)

        Dim UC As New UtilsCommon

        Prop = GetProp(SEDoc, PropertySetName, PropertyName, ModelLinkIdx, AddProp)

        Dim SETypeName As String = ""

        Try
            Dim TypeName = Microsoft.VisualBasic.Information.TypeName(Prop.Value) ' Integer, String, Double, Date, Boolean

            Select Case TypeName.ToLower
                Case "string"
                    SETypeName = "Text"
                    Dim tmpPropValue As String = CStr(PropValue)
                    If Not tmpPropValue.Trim = "" Then
                        Prop.Value = tmpPropValue.Trim
                    Else
                        Prop.Value = " "  ' Cannot set Prop.Value = "" with API.  Works in UI.
                    End If

                Case "integer"
                    SETypeName = "Number"

                    Success = False
                    Dim s As String = $"Property '{PropertyName}': Currently unable to process variable type '{SETypeName}'"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)

                    ' See the note under "double" below.  Integers have the same problem.

                                ' First try int, then double
                                'Try
                                '    Dim i As Integer = CInt(PropValue)
                                '    Prop.Value = i  <- This doesn't work, but doesn't throw an exception
                                '    If Not CInt(Prop.Value) = i Then  <- This breaks something.  Bombs out later getting SEDoc.Fullname.
                                '        Dim k = 0
                                '    End If
                                '    Dim j = 0
                                'Catch ex2 As Exception
                                '    Dim d As Double = CDbl(PropValue)
                                '    Prop.Value = d
                                '    Dim j = 0
                                'End Try

                Case "double"
                    SETypeName = "Number"

                    Success = False
                    Dim s As String = $"Property '{PropertyName}': Currently unable to process variable type '{SETypeName}'"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)

                    ' Do not set numeric properties on an open document.  It corrupts memory in Solid Edge
                    ' and crashes it, sometimes later on.  No exception is thrown by the assignment itself.
                    ' Tested with Double on SE 2025 (225.0.0.114), 2026-12-30.  Reported to Siemens.
                    ' Works on closed files with SolidEdge.FileProperties or structured storage.

                                'Dim d As Double = CDbl(PropValue)
                                'Prop.Value = d

                Case "date"
                    SETypeName = "Date"
                    Prop.Value = CType(PropValue, DateTime)

                Case "boolean"
                    SETypeName = "Yes or No"
                    Prop.Value = CBool(PropValue)
            End Select

        Catch ex As Exception
            Success = False
            Dim s As String = $"Unable to set '{PropertyName}' (variable type '{SETypeName}') to '{PropValue}'.  Exception: {ex.Message}"
            If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
        End Try









        'If Prop IsNot Nothing AndAlso Not Prop.Value.ToString = PropValue.ToString Then
        '    Try
        '        Prop.Value = PropValue
        '    Catch ex As Exception
        '        Success = False
        '    End Try
        'Else
        '    Success = False
        'End If

        If Success Then PropertySets.Save()

        Return Success
    End Function

    Public Function DeleteProp(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        PropertySetName As String,
        PropertyName As String
        ) As Boolean

        Dim Success As Boolean = True

        Dim PropertySets As SolidEdgeFramework.PropertySets
        Dim Prop As SolidEdgeFramework.Property

        PropertySets = CType(SEDoc.Properties, SolidEdgeFramework.PropertySets)

        Dim UC As New UtilsCommon

        Prop = GetProp(SEDoc, PropertySetName, PropertyName, 0, AddProp:=False)

        If Prop IsNot Nothing Then
            Try
                Prop.Delete()
            Catch ex As Exception
                Success = False
            End Try
        Else
            ' Not an error to not delete a non-existent property
        End If

        If Success Then PropertySets.Save()

        Return Success
    End Function


    Public Function GetProp(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        PropertySetName As String,
        PropertyName As String,
        ModelLinkIdx As Integer,
        AddProp As Boolean
        ) As SolidEdgeFramework.Property

        Dim PropertySets As SolidEdgeFramework.PropertySets = Nothing
        Dim PropertySet As SolidEdgeFramework.Properties = Nothing
        Dim Prop As SolidEdgeFramework.Property = Nothing
        Dim FoundProp As SolidEdgeFramework.Property = Nothing
        Dim Proceed As Boolean = True
        Dim tf As Boolean
        Dim tf1 As Boolean
        Dim tf2 As Boolean
        Dim PropertyFound As Boolean

        If ModelLinkIdx = 0 Then  ' Implies the document is a model file
            Try
                PropertySets = CType(SEDoc.Properties, SolidEdgeFramework.PropertySets)
            Catch ex As Exception
                Proceed = False
            End Try

        Else  ' Must be a draft file
            Dim ModelLink As SolidEdgeDraft.ModelLink
            Dim Typename As String = ""
            Dim ModelDocName As String = ""

            Try
                Dim tmpSEDoc As SolidEdgeDraft.DraftDocument
                tmpSEDoc = CType(SEDoc, SolidEdgeDraft.DraftDocument)

                ModelLink = tmpSEDoc.ModelLinks.Item(ModelLinkIdx)
                Typename = GetDocType(CType(ModelLink.ModelDocument, SolidEdgeFramework.SolidEdgeDocument))

                tf = True

                If Typename.ToLower = "par" Then
                    Dim ModelDoc As SolidEdgePart.PartDocument = CType(ModelLink.ModelDocument, SolidEdgePart.PartDocument)
                    PropertySets = CType(ModelDoc.Properties, SolidEdgeFramework.PropertySets)
                    ModelDocName = ModelDoc.FullName
                End If

                If Typename.ToLower = "psm" Then
                    Dim ModelDoc As SolidEdgePart.SheetMetalDocument = CType(ModelLink.ModelDocument, SolidEdgePart.SheetMetalDocument)
                    PropertySets = CType(ModelDoc.Properties, SolidEdgeFramework.PropertySets)
                    ModelDocName = ModelDoc.FullName
                End If

                If Typename.ToLower = "asm" Then
                    Dim ModelDoc As SolidEdgeAssembly.AssemblyDocument = CType(ModelLink.ModelDocument, SolidEdgeAssembly.AssemblyDocument)
                    PropertySets = CType(ModelDoc.Properties, SolidEdgeFramework.PropertySets)
                    ModelDocName = ModelDoc.FullName
                End If
            Catch ex As Exception
                Proceed = False
            End Try

        End If


        If Proceed Then
            For Each PropertySet In PropertySets
                For Each Prop In PropertySet

                    'Check if both names are 'custom' or neither are
                    tf1 = (PropertySetName.ToLower = "custom") And (PropertySet.Name.ToLower = "custom")
                    tf2 = (PropertySetName.ToLower <> "custom") And (PropertySet.Name.ToLower <> "custom")

                    tf = tf1 Or tf2
                    If Not tf Then
                        Continue For
                    End If

                    ' Some properties do not have names.
                    Try
                        If Prop.Name.ToLower = PropertyName.ToLower Then
                            FoundProp = Prop
                            PropertyFound = True
                            Exit For
                        End If
                    Catch ex As Exception
                    End Try

                Next

                If PropertyFound Then
                    Exit For
                End If
            Next

        End If


        'If the property was not found, add it.
        tf = PropertySetName.ToLower = "custom"
        tf = tf And AddProp
        tf = tf And (Not PropertyFound)

        If tf Then
            ' Can't add a duplicate property
            Try
                PropertySet = PropertySets.Item("Custom")

                ' PropertySet.Add arguments are (Name As Object, Value As Object)
                ' Documentation says the value's Type determines the new property's Type.
                ' So we are currently creating a String property.
                ' If PropertiesData holds the Type info for the new property,
                ' we could make the appropriate decision here.
                FoundProp = PropertySet.Add(PropertyName, "")

                PropertySet.Save()
                PropertySets.Save()
            Catch ex As Exception
                ' Might want to report an error.
            End Try

        End If

        Return FoundProp

    End Function

    Private Function ProcessSpecialProperty(
        SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        PropSetName As String,
        PropName As String,
        ModelLinkIdx As Integer
        ) As String

        ' Returns Nothing if not a special property
        ' Special properties:
        '     "System.File Name (full path)"     ' C:\project\part.par -> C:\project\part.par
        '     "System.File Name"                 ' C:\project\part.par -> part.par
        '     "System.File Name (no extension)"  ' C:\project\part.par -> part

        ' We could eventually add other Housekeeper special properties if the need arises.
        '     Current date/time
        '     ???

        PropName = PropName.ToLower

        Dim Proceed As Boolean = True
        Dim Fullname As String = Nothing
        Dim SpecialProperty As String = Nothing

        If ModelLinkIdx = 0 Then  ' Model file
            Fullname = GetFOAFilename(SEDoc.FullName)

        Else  ' Must be a draft file
            Dim ModelLink As SolidEdgeDraft.ModelLink

            Try
                Dim tmpSEDoc As SolidEdgeDraft.DraftDocument
                tmpSEDoc = CType(SEDoc, SolidEdgeDraft.DraftDocument)

                ModelLink = tmpSEDoc.ModelLinks.Item(ModelLinkIdx)
                Fullname = GetFOAFilename(ModelLink.FileName)

            Catch ex As Exception
                Proceed = False
            End Try
        End If

        If Proceed Then
            If PropSetName.ToLower = "system" Then
                If PropName = "File Name".ToLower Then
                    SpecialProperty = System.IO.Path.GetFileName(Fullname)
                ElseIf PropName = "File Name (full path)".ToLower Then
                    SpecialProperty = Fullname
                ElseIf PropName = "File Name (no extension)".ToLower Then
                    SpecialProperty = System.IO.Path.GetFileNameWithoutExtension(Fullname)
                End If
            End If
        End If

        Return SpecialProperty
    End Function

    Public Function SubstitutePropertyFormulas(
        ByVal SEDoc As SolidEdgeFramework.SolidEdgeDocument,
        ByVal FullName As String,
        ByVal Instring As String,
        PropertiesData As HCPropertiesData,
        ErrorLogger As Logger,
        Optional IsExpression As Boolean = False
        ) As String

        ' Replaces property formulas in a string

        ' Examples
        ' "%{Custom.Engineer|R1}"                                      --> "Fred" (From index reference 1)
        ' "%{System.Titulo}"                                           --> "Ciao Pizza!"
        ' "%{Server.Query|R3}"                                         --> "Some response from server" (From server query 3)
        ' "Material: %{System.Material}, Engineer: %{Custom.Engineer}" --> "Material: STEEL, Engineer: FRED"

        Dim Outstring As String = ""

        Dim Proceed As Boolean = True

        Dim PropertySet As String = ""
        Dim PropertyName As String = ""
        Dim ModelIdx As Integer

        Dim FoundProp As SolidEdgeFramework.Property

        Dim DocValues As New List(Of String)

        Dim i As Integer

        Dim Formulas As New List(Of String)
        Dim Formula As String

        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim MatchString As Text.RegularExpressions.Match
        Dim Pattern As String

        Dim ExpressionLanguage As String = ""

        Dim UFC As New UtilsFilenameCharmap
        Dim UP As New UtilsPreferences

        If IsExpression Then
            If Instring.StartsWith("EXPRESSION_") Then
                Dim TextToRemove As String = Instring.Split(CChar(vbCrLf))(0)  ' EXPRESSION_VB, EXPRESSION_SQL

                Select Case TextToRemove
                    Case "EXPRESSION_VB"
                        ExpressionLanguage = "VB"
                    Case "EXPRESSION_NCalc"
                        ExpressionLanguage = "NCalc"
                    Case Else
                        MsgBox($"SubstitutePropertyFormula: Expression header not recognized '{TextToRemove}'")
                        Return Nothing
                End Select

                Instring = Instring.Replace($"{TextToRemove}{vbCrLf}", "")

            ElseIf Instring.StartsWith("SavedSetting:") Then  ' eg SavedSetting:StdNummer

                Dim SavedExpressions As New HCSavedExpressions

                Dim SaveName As String = Instring.Replace("SavedSetting:", "")
                Dim tmpSE As SavedExpression = SavedExpressions.GetSavedExpression(SaveName)
                If tmpSE IsNot Nothing Then
                    ExpressionLanguage = tmpSE.Language
                    Instring = SavedExpressions.ListOfStringToString(tmpSE.Expression)
                Else
                    MsgBox($"SubstitutePropertyFormula: Saved expression not found '{SaveName}'")
                    Return Nothing
                End If
            End If

        End If


        FullName = GetFOAFilename(FullName)

        Pattern = "%{[^}]*}"  ' Any number of substrings that start with "%{" and end with the first encountered "}".
        Matches = Text.RegularExpressions.Regex.Matches(Instring, Pattern)
        If Matches.Count = 0 Then
            Outstring = Instring
            Proceed = False
        Else
            For Each MatchString In Matches
                Formulas.Add(MatchString.Value)
            Next
        End If

        If Proceed Then
            For Each Formula In Formulas

                PropertySet = PropSetFromFormula(Formula)
                PropertyName = PropNameFromFormula(Formula)
                ModelIdx = ModelIdxFromFormula(Formula)

                If Not ((PropertySet = "System") Or (PropertySet = "Custom") Or (PropertySet = "Server")) Then
                    ErrorLogger.AddMessage($"PropertySet not recognized '{PropertySet}'")
                    Proceed = False
                End If

                'Check for special properties %{System.File Name}, %{System.File Name (full path)}, %{System.File Name (no extension)}

                Dim tmpValue As String = Nothing

                If PropertyName.ToLower = "File Name".ToLower Then
                    tmpValue = System.IO.Path.GetFileName(FullName)                  ' C:\project\part.par -> part.par
                ElseIf PropertyName.ToLower = "File Name (full path)".ToLower Then
                    tmpValue = FullName                                              ' C:\project\part.par -> C:\project\part.par
                ElseIf PropertyName.ToLower = "File Name (no extension)".ToLower Then
                    tmpValue = System.IO.Path.GetFileNameWithoutExtension(FullName)  ' C:\project\part.par -> part

                ElseIf PropertyName = "Query" And PropertySet = "Server" Then
                    'tmpValue = Form_Main.ExecuteQuery(FullName, Form_Main.ServerQuery, ModelIdx).Replace(vbCrLf, " ")

                    Dim tmpServerQuery = SubstitutePropertyFormulas(SEDoc, FullName, Form_Main.ServerQuery, PropertiesData, ErrorLogger)
                    If tmpServerQuery IsNot Nothing Then
                        tmpValue = Form_Main.ExecuteQuery(FullName, tmpServerQuery, ModelIdx).Replace(vbCrLf, " ")
                    Else
                        ErrorLogger.AddMessage($"Unable to process query '{Form_Main.ServerQuery}'")
                    End If

                Else
                    FoundProp = GetProp(SEDoc, PropertySet, PropertyName, ModelIdx, False)
                    If FoundProp IsNot Nothing Then



                        ' ####### 20260831 Dealing with an expression that returns a property conaining trailing vbCrLf characters.
                        'tmpValue = FoundProp.Value.ToString
                        tmpValue = FoundProp.Value.ToString.Trim



                    Else
                        If Not IsExpression Then
                            ErrorLogger.AddMessage($"Unable to process property '{PropertySet}.{PropertyName}' in formula '{Formula}'")
                        Else
                            tmpValue = "<Nothing>"
                        End If
                    End If
                End If

                If tmpValue IsNot Nothing Then
                    'If ValidFilenameRequired Then
                    '    tmpValue = UFC.SubstituteIllegalCharacters(tmpValue)
                    'End If

                    If Not IsExpression Then
                        DocValues.Add(tmpValue)
                    Else
                        DocValues.Add(tmpValue.Replace("""", """"""))
                    End If
                Else
                    Proceed = False
                    Outstring = Nothing
                    Exit For
                End If

            Next
        End If

        If Proceed Then
            Outstring = Instring

            For i = 0 To DocValues.Count - 1
                Outstring = Outstring.Replace(Formulas(i), DocValues(i))
            Next

        End If

        If Proceed Then
            If IsExpression Then
                If ExpressionLanguage = "" Or ExpressionLanguage = "NCalc" Then
                    Dim nCalcExpression As New PanoramicData.NCalcExtensions.ExtendedExpression(Outstring)
                    Try
                        Dim A = nCalcExpression.Evaluate()
                        Outstring = A.ToString
                    Catch ex As Exception
                        ErrorLogger.AddMessage($"Unable to process expression '{Outstring}'.  Exception: {ex.Message}")
                        Outstring = Nothing
                    End Try

                Else  ' Must be VB
                    Dim UPS As New UtilsPowerShell
                    Dim PowerShellFileContents As List(Of String) = UPS.BuildExpressionFile(Outstring.Split(CChar(vbCrLf)).ToList)

                    Dim PowerShellFilename As String = $"{UP.GetTempDirectory}\HousekeeperExpression.ps1"

                    Dim tmpSuccess As Boolean = UPS.WriteExpressionFile(PowerShellFilename, PowerShellFileContents)

                    If tmpSuccess Then
                        Try
                            Outstring = UPS.RunPowerShellFile(PowerShellFilename)
                        Catch ex As Exception
                            ErrorLogger.AddMessage($"Unable to process expression '{Outstring}'.  Exception: {ex.Message}")
                            Outstring = Nothing
                        End Try
                    Else
                        ErrorLogger.AddMessage($"Unable to create file '{PowerShellFilename}'")
                    End If

                End If

            End If
        End If

        Return Outstring

    End Function

    Public Function ContainsPropertyFormula(Instring As String) As Boolean
        Dim HasOne As Boolean = False

        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim MatchString As Text.RegularExpressions.Match
        Dim Pattern As String
        Dim tf As Boolean

        Pattern = "%{[^}]*}"
        Matches = Text.RegularExpressions.Regex.Matches(Instring, Pattern)
        If Matches.Count > 0 Then
            For Each MatchString In Matches
                tf = MatchString.Value.Contains("%{System.")
                tf = tf Or MatchString.Value.Contains("%{Custom.")
                tf = tf Or MatchString.Value.Contains("%{Server.")
                If tf Then
                    HasOne = True
                    Exit For
                End If
            Next
        End If

        Return HasOne

    End Function

    Public Function CheckValidPropertyFormulas(Instring As String) As Boolean

        Dim Valid As Boolean = True

        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim MatchString As Text.RegularExpressions.Match
        Dim Pattern As String
        Dim tf As Boolean

        Pattern = "%{[^}]*}"
        Matches = Text.RegularExpressions.Regex.Matches(Instring, Pattern)
        If Matches.Count > 0 Then
            For Each MatchString In Matches
                tf = MatchString.Value.Contains("%{System.")
                tf = tf Or MatchString.Value.Contains("%{Custom.")
                tf = tf Or MatchString.Value.Contains("%{Server.")
                If Not tf Then
                    Valid = False
                    Exit For
                End If
            Next
        End If

        Return Valid
    End Function

    Public Function PropNameFromFormula(PropFormula As String) As String
        ' '%{System.Title}'            -> 'Title'
        ' '%{Custom.Donut|R12}'        -> 'Donut'
        ' '%{Custom.foo|bar.baz}'      -> 'foo|bar.baz'
        ' '%{Custom.foo|bar.baz|R12}'  -> 'foo|bar.baz'

        Dim PropName As String
        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim Match As Text.RegularExpressions.Match
        Dim Pattern As String

        PropName = PropFormula
        PropName = PropName.Replace("%{System.", "") ' '%{System.Title}' -> 'Title}'
        PropName = PropName.Replace("%{Custom.", "") ' '%{Custom.Donut|R12}' -> 'Donut|R12}'
        PropName = PropName.Replace("%{Server.", "") ' '%{Server.Query|R1}' -> 'Query|R1}'
        PropName = PropName.Replace("}", "") '         'Donut|R12}' -> 'Donut|R12',  'Title}' -> 'Title'

        If PropName.StartsWith("Query") Then PropName = "Query"

        Pattern = "^(.*)(\|R[0-9]+)$"
        Matches = Text.RegularExpressions.Regex.Matches(PropName, Pattern)

        If Matches.Count > 0 Then
            Match = Matches(0)
            PropName = Text.RegularExpressions.Regex.Replace(Match.Value, Pattern, "$1")
        End If

        Return PropName
    End Function

    Public Function PropSetFromFormula(PropFormula As String) As String
        ' '%{System.Title}' -> 'System'
        Dim PropSet As String

        PropSet = PropFormula
        PropSet = PropSet.Replace("%{", "") '    '%{System.Title}' -> 'System.Title}'
        PropSet = PropSet.Split(CChar("."))(0) ' 'System.Title}' -> 'System'

        Return PropSet
    End Function

    Public Function ModelIdxFromFormula(PropFormula As String) As Integer
        ' '%{System.Title}' -> 0
        ' '%{System.Title|R12}' -> 12

        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim Match As Text.RegularExpressions.Match
        Dim Pattern As String

        Dim ModelIdxString As String
        Dim ModelIdx As Integer

        Pattern = "^.*R([0-9]+)}$"
        Matches = Text.RegularExpressions.Regex.Matches(PropFormula, Pattern)

        If Matches.Count = 0 Then
            ModelIdx = 0
        Else
            Match = Matches(Matches.Count - 1)
            ModelIdxString = Text.RegularExpressions.Regex.Replace(Match.Value, Pattern, "$1")
            ModelIdx = CInt(ModelIdxString)
        End If

        Return ModelIdx
    End Function

    Public Sub CopyProperties(Source As Object, Destination As Object, ErrorLogger As Logger)

        Dim sourceType As Type = HCComObject.GetCOMObjectType(Source)
        Dim destType As Type = HCComObject.GetCOMObjectType(Destination)

        Dim sourceProps() As Reflection.PropertyInfo = sourceType.GetProperties()
        Dim destProps() As Reflection.PropertyInfo = destType.GetProperties()

        For Each sourceProp As Reflection.PropertyInfo In sourceProps
            For Each destProp As Reflection.PropertyInfo In destProps
                If destProp.CanWrite Then
                    If destProp.Name <> "Parent" Then
                        If destProp.Name = sourceProp.Name Then
                            If destProp.PropertyType.IsAssignableFrom(sourceProp.PropertyType) Then
                                Try
                                    Dim tmpValue = sourceProp.GetValue(Source, Nothing)
                                    If tmpValue IsNot Nothing Then
                                        Try
                                            destProp.SetValue(Destination, tmpValue, Nothing)
                                        Catch ex2 As Exception
                                            'ErrorLogger.AddMessage($"Unable to set value for '{sourceProp.Name}'.  Exception was '{ex2.Message}'")
                                        End Try
                                    Else
                                        'ErrorLogger.AddMessage($"Null value returned for '{sourceProp.Name}'")
                                    End If
                                Catch ex As Exception
                                    'ErrorLogger.AddMessage($"Exception occurred on '{sourceProp.Name}'.  Exception was '{ex.Message}'")
                                End Try
                            End If
                        End If
                    End If
                End If
            Next
        Next

    End Sub


End Class
