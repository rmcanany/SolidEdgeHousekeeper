' Housekeeper-only part of HCStructuredStorageDoc.  Do not copy to Storekeeper.
' The shared code is in HCStructuredStorageDoc.vb.

Option Strict On

Partial Public Class HCStructuredStorageDoc

    Private Property Vars As Variables
    Private Property ExposedVariablePropIDs As List(Of UInteger)


    Public Function SubstitutePropertyFormulas(
     InString As String,
     ErrorLogger As Logger,
     Optional IsExpression As Boolean = False
     ) As String

        ' Replaces property formulas in a string.
        ' Returns Nothing if an error occurs

        ' Examples
        ' "Material: %{System.Material}, Engineer: %{Custom.Engineer}" --> "Material: STEEL, Engineer: FRED"
        ' "%{System.Titulo}"                                           --> "Ciao Pizza!"
        ' "%{Custom.Engineer|R1}"                                      --> "Fred" (From index reference 1)
        ' "%{Server.Query|R3}"                                         --> "Some response from server" (From server query 3)

        If Me.PropSets Is Nothing Then
            Throw New Exception("Properties not initialized")
        End If

        Dim OutString As String = Nothing

        Dim UC As New UtilsCommon
        Dim UP As New UtilsPreferences

        Dim Proceed As Boolean = True

        Dim DocValues As New List(Of String)
        Dim DocValue As String

        Dim Formulas As New List(Of String)
        Dim Formula As String

        Dim Matches As Text.RegularExpressions.MatchCollection
        Dim MatchString As Text.RegularExpressions.Match
        Dim Pattern As String

        Dim ExpressionLanguage As String = ""

        If IsExpression Then
            If InString.StartsWith("EXPRESSION_") Then
                Dim TextToRemove As String = InString.Split(CChar(vbCrLf))(0)  ' EXPRESSION_VB, EXPRESSION_SQL

                Select Case TextToRemove
                    Case "EXPRESSION_VB"
                        ExpressionLanguage = "VB"
                    Case "EXPRESSION_NCalc"
                        ExpressionLanguage = "NCalc"
                    Case Else
                        MsgBox($"SubstitutePropertyFormula: Expression header not recognized '{TextToRemove}'")
                        Return Nothing
                End Select

                InString = InString.Replace($"{TextToRemove}{vbCrLf}", "")

            ElseIf InString.StartsWith("SavedSetting:") Then  ' eg SavedSetting:StdNummer

                Dim SavedExpressions As New HCSavedExpressions

                Dim SaveName As String = InString.Replace("SavedSetting:", "")
                Dim tmpSE As SavedExpression = SavedExpressions.GetSavedExpression(SaveName)
                If tmpSE IsNot Nothing Then
                    ExpressionLanguage = tmpSE.Language
                    InString = SavedExpressions.ListOfStringToString(tmpSE.Expression)
                Else
                    MsgBox($"SubstitutePropertyFormula: Saved expression not found '{SaveName}'")
                    Return Nothing
                End If
            Else
                MsgBox($"SubstitutePropertyFormula: Expression header not recognized '{InString.Split(CChar(vbCrLf))(0)}'")
                Return Nothing
            End If

        End If


        ' Any number of substrings that start with "%{" and end with the first encountered "}".
        Pattern = "%{[^}]*}"
        Matches = Text.RegularExpressions.Regex.Matches(InString, Pattern)
        If Matches.Count = 0 Then
            OutString = InString
            Proceed = False
        Else
            For Each MatchString In Matches
                Formulas.Add(MatchString.Value)
            Next
        End If

        If Proceed Then
            For Each Formula In Formulas
                DocValue = ProcessFormula(Formula, ErrorLogger, IsExpression)
                If DocValue Is Nothing Then
                    ErrorLogger.AddMessage($"Could not process formula '{Formula}'")
                    Return Nothing
                Else
                    If Not IsExpression Then
                        DocValues.Add(DocValue)
                    Else
                        DocValues.Add(DocValue.Replace("""", """"""))
                    End If
                End If
            Next
        End If

        If Proceed Then
            OutString = InString

            For i = 0 To DocValues.Count - 1
                OutString = OutString.Replace(Formulas(i), DocValues(i))
            Next

        End If

        If Proceed Then
            If IsExpression Then

                If ExpressionLanguage = "" Or ExpressionLanguage = "NCalc" Then
                    Dim nCalcExpression As New PanoramicData.NCalcExtensions.ExtendedExpression(OutString)
                    Try
                        Dim A = nCalcExpression.Evaluate()
                        OutString = A.ToString
                    Catch ex As Exception
                        ErrorLogger.AddMessage($"Could not process expression '{OutString}'.  Exception: {ex.Message}")
                        OutString = Nothing
                    End Try

                Else  ' Must be VB
                    Dim UPS As New UtilsPowerShell
                    Dim PowerShellFileContents As List(Of String) = UPS.BuildExpressionFile(OutString.Split(CChar(vbCrLf)).ToList)

                    Dim PowerShellFilename As String = $"{UP.GetTempDirectory}\HousekeeperExpression.ps1"

                    Dim tmpSuccess As Boolean = UPS.WriteExpressionFile(PowerShellFilename, PowerShellFileContents)

                    If tmpSuccess Then
                        Try
                            OutString = UPS.RunPowerShellFile(PowerShellFilename)
                        Catch ex As Exception
                            ErrorLogger.AddMessage($"Unable to process expression '{OutString}'.  Exception: {ex.Message}")
                            OutString = Nothing
                        End Try
                    Else
                        ErrorLogger.AddMessage($"Unable to create file '{PowerShellFilename}'")
                    End If

                End If

            End If
        End If


        Return OutString
    End Function


    Private Function ProcessFormula(
        Formula As String,
        ErrorLogger As Logger,
        IsExpression As Boolean
        ) As String

        Dim DocValue As String = Nothing

        Dim UC As New UtilsCommon

        Dim PropertySetName As String
        Dim PropertyName As String
        Dim PropertyNameEnglish As String = Nothing
        Dim ModelIdx As Integer

        Dim LinkName As String


        PropertySetName = UC.PropSetFromFormula(Formula)
        PropertyName = UC.PropNameFromFormula(Formula)
        ModelIdx = UC.ModelIdxFromFormula(Formula)

        If Not ((PropertySetName = "System") Or (PropertySetName = "Custom") Or (PropertySetName = "Server")) Then
            ErrorLogger.AddMessage($"PropertySet not recognized '{PropertySetName}'")
            Return Nothing
        End If

        If (PropertySetName = "Server") And (PropertyName = "Query") Then
            Dim tmpServerQuery = SubstitutePropertyFormulas(Form_Main.ServerQuery, ErrorLogger)
            Return Form_Main.ExecuteQuery(FullName, tmpServerQuery, ModelIdx).Replace(vbCrLf, " ")
        End If

        Dim tmpPropertyData As PropertyData = Me.PropertiesData.GetPropertyData(PropertySetName, PropertyName)
        If tmpPropertyData IsNot Nothing Then
            PropertyNameEnglish = tmpPropertyData.EnglishName
        Else
            ErrorLogger.AddMessage($"Property not recognized '{PropertyName}'")
            Return Nothing
        End If

        If Not IsNothing(PropertyNameEnglish) Then

            If ModelIdx = 0 Then
                DocValue = CStr(GetPropValue(PropertySetName, PropertyNameEnglish))
                If DocValue Is Nothing Then
                    If Not IsExpression Then
                        ErrorLogger.AddMessage($"No value found for '{PropertySetName}.{PropertyNameEnglish}'")
                        Return Nothing
                    Else
                        DocValue = "<Nothing>"
                    End If
                End If

            Else
                If Me.LinkNames Is Nothing Then
                    ErrorLogger.AddMessage("LinkNames not initialized")
                    Return Nothing
                End If

                If Not Me.DocType = "dft" Then
                    ErrorLogger.AddMessage($"*.{DocType} files do not support '|R1' type references")
                    Return Nothing
                End If

                If ModelIdx > Me.LinkNames.Items.Count Then
                    Return Nothing
                End If

                LinkName = Me.LinkNames.Items(ModelIdx - 1)

                Dim SSDoc As HCStructuredStorageDoc = Nothing
                Try
                    SSDoc = New HCStructuredStorageDoc(LinkName, _OpenReadWrite:=False)
                    SSDoc.ReadProperties(Me.PropertiesData)
                Catch ex As Exception
                    If SSDoc IsNot Nothing Then SSDoc.Close()
                    Return Nothing
                End Try

                DocValue = CStr(SSDoc.GetPropValue(PropertySetName, PropertyNameEnglish))
                If DocValue Is Nothing Then
                    If Not IsExpression Then
                        SSDoc.Close()
                        Return Nothing
                    Else
                        DocValue = "<Nothing>"
                    End If
                End If

                SSDoc.Close()
            End If

        End If

        Return DocValue

    End Function


    Public Sub ReadVariables()
        Dim Extension As String = IO.Path.GetExtension(Me.FullName)

        If Extension = ".dft" Then
            Throw New Exception($"Cannot get variable names for '{Extension}' file types")
        End If

        Me.Vars = New Variables(Me.cf, Me.FullName)
    End Sub

    Public Function GetVariable(Name As String) As SolidEdgeExplorerDLL.Variable
        Dim tmpVariable As SolidEdgeExplorerDLL.Variable = Nothing
        If Me.Vars IsNot Nothing Then
            tmpVariable = Me.Vars.GetVariable(Name)
        End If
        Return tmpVariable
    End Function

    Public Function IsExposedVariable(PropName As String) As Boolean

        If Me.Vars Is Nothing Then
            Me.Vars = New Variables(Me.cf, Me.FullName)
            Me.ExposedVariablePropIDs = Me.Vars.ExposedVariablePropIDs
        End If

        Dim tmpProp As Prop = GetProp("Custom", PropName)

        Return tmpProp IsNot Nothing AndAlso Me.ExposedVariablePropIDs.Contains(tmpProp.PropertyIdentifier)

    End Function

    Private Class Variables
        Public Property Items As List(Of SolidEdgeExplorerDLL.Variable)
        Public Property ExposedVariablePropIDs As List(Of UInteger)
        Private Property FullName As String

        Public Sub New(cf As OpenMcdf.RootStorage, _FullName As String)

            Me.Items = New List(Of SolidEdgeExplorerDLL.Variable)
            Me.ExposedVariablePropIDs = New List(Of UInteger)
            Me.FullName = _FullName

            Dim stream As OpenMcdf.CfbStream = SSTools.GetStream(cf, "PartsLiteData")

            If stream IsNot Nothing Then
                Dim PartsLiteData = New SolidEdgeExplorerDLL.PartsLiteData
                PartsLiteData.FindData(stream)

                Me.Items = PartsLiteData.Variables

                ' ####### Find exposed variables ######

                Dim tmpVariableInfos As New SolidEdgeExplorerDLL.CustomPropertyVariableInfo
                stream = SSTools.GetStream(cf, "CustomPropertyVariableInfo")

                If stream IsNot Nothing Then
                    tmpVariableInfos.FindData(stream)


                    For Each V As SolidEdgeExplorerDLL.Variable In Me.Items
                        If tmpVariableInfos.VariableInfos.Exists(Function(x) x.Variable_ID = V.ID) Then
                            ExposedVariablePropIDs.Add(tmpVariableInfos.VariableInfos.Find(Function(x) x.Variable_ID = V.ID).Property_ID)
                        End If
                    Next
                End If
            End If

        End Sub

        Public Function GetVariable(Name As String) As SolidEdgeExplorerDLL.Variable
            ''Variable check and retrieval examples
            'Dim exists As Boolean = tmpPartsLiteData.Variables.Exists(Function(x) x.Name = "Volume")
            'Dim VolumeVariable = tmpPartsLiteData.Variables.Find(Function(x) x.Name = "Volume")

            Dim tmpVariable As SolidEdgeExplorerDLL.Variable = Nothing

            If Me.Items.Exists(Function(x) x.Name = Name) Then
                tmpVariable = Me.Items.Find(Function(x) x.Name = Name)
            End If

            Return tmpVariable
        End Function

    End Class



End Class