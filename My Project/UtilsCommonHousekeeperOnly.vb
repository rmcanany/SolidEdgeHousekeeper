Option Strict On


Partial Public Class UtilsCommon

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


End Class