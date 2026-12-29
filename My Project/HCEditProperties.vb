Option Strict On

Public Class EditPropertyOperations
    Public Property Items As New List(Of EditPropertyOperation)
    Public Property Version As Integer = 0

    Public Const CurrentVersion As Integer = 1

    Private PropertiesData As HCPropertiesData
    Private ErrorLogger As Logger

    Public Sub New()
    End Sub

    Public Sub New(JSONString As String, _PropertiesData As HCPropertiesData, _ErrorLogger As Logger)
        PropertiesData = _PropertiesData
        ErrorLogger = _ErrorLogger

        FromJSON(JSONString)
    End Sub

    Public Function ToJSON() As String
        Dim JSONString As String = ""
        Me.Version = CurrentVersion
        Try
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(Me)
        Catch ex As Exception
            JSONString = ""
        End Try
        Return JSONString
    End Function

    Public Sub FromJSON(JSONString As String)

        Me.Items.Clear()

        If String.IsNullOrWhiteSpace(JSONString) Then Exit Sub

        Dim tmpOperations As EditPropertyOperations = Nothing

        Try
            tmpOperations = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EditPropertyOperations)(JSONString)
            Me.Version = tmpOperations.Version
            Me.Items = tmpOperations.Items
        Catch ex As Exception
            tmpOperations = Nothing
        End Try

        If Me.Version = 0 Then
            Dim LegacyJSONDict As Dictionary(Of String, Dictionary(Of String, String))
            Try
                LegacyJSONDict = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Dictionary(Of String, String)))(JSONString)

                For Each IdxString As String In LegacyJSONDict.Keys
                    Try
                        If Not LegacyJSONDict(IdxString)("PropertyName") = "" Then
                            Dim tmpOperation As New EditPropertyOperation With {
                            .PropertySet = LegacyJSONDict(IdxString)("PropertySet"),
                            .PropertyName = LegacyJSONDict(IdxString)("PropertyName"),
                            .FindSearch = LegacyJSONDict(IdxString)("FindSearch"),
                            .FindString = LegacyJSONDict(IdxString)("FindString"),
                            .ReplaceSearch = LegacyJSONDict(IdxString)("ReplaceSearch"),
                            .ReplaceString = LegacyJSONDict(IdxString)("ReplaceString").Replace(Chr(182), vbCrLf)
                        }
                            If tmpOperation.PropertySet = "" Then
                                Dim PropertyData = PropertiesData.GetPropertyData(tmpOperation.PropertyName)

                                If PropertyData Is Nothing Then
                                    If ErrorLogger IsNot Nothing Then
                                        ErrorLogger.AddMessage($"Could not get property set for property '{tmpOperation.PropertyName}'")
                                    End If
                                    Continue For
                                End If

                                tmpOperation.PropertySet = PropertyData.PropertySetName.ToString
                            End If

                            Me.Items.Add(tmpOperation)
                        End If
                    Catch ex As Exception
                        If ErrorLogger IsNot Nothing Then
                            Dim s = $"Error reading properties to edit.  Exception: {ex.Message}"
                            If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                        End If
                    End Try

                Next
            Catch ex As Exception
                If ErrorLogger IsNot Nothing Then
                    Dim s = $"Error reading properties to edit.  Exception: {ex.Message}"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If
            End Try

        End If

    End Sub

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherOperations As EditPropertyOperations = DirectCast(obj, EditPropertyOperations)

        If Not OtherOperations.Items.Count = Me.Items.Count Then Return False
        For i = 0 To OtherOperations.Items.Count - 1
            If Not Me.Items(i).Equals(OtherOperations.Items(i)) Then Return False
        Next
        Return True
    End Function
End Class

Public Class EditPropertyOperation
    Public Property PropertySet As String = ""
    Public Property PropertyName As String = ""
    Public Property FindSearch As String = ""
    Public Property FindString As String = ""
    Public Property ReplaceSearch As String = ""
    Public Property ReplaceString As String = ""
    ReadOnly Property PropSetNamePair As String
        Get
            If Not Me.PropertyName = "" Then
                Return $"{Me.PropertySet}.{Me.PropertyName}"
            Else
                Return ""
            End If
        End Get
    End Property

    Public Sub New()

    End Sub

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherOperation As EditPropertyOperation = DirectCast(obj, EditPropertyOperation)

        If Not OtherOperation.PropertySet = Me.PropertySet Then Return False
        If Not OtherOperation.PropertyName = Me.PropertyName Then Return False
        If Not OtherOperation.FindSearch = Me.FindSearch Then Return False
        If Not OtherOperation.FindString = Me.FindString Then Return False
        If Not OtherOperation.ReplaceSearch = Me.ReplaceSearch Then Return False
        If Not OtherOperation.ReplaceString = Me.ReplaceString Then Return False

        Return True
    End Function

End Class

Public Class EditPropertySavedSettings
    Public Property Items As New Dictionary(Of String, EditPropertyOperations)(StringComparer.OrdinalIgnoreCase)
    Public Property Version As Integer = 0

    Private PropertiesData As HCPropertiesData
    Public Const CurrentVersion As Integer = 1

    Private ErrorLogger As Logger

    Public Sub New()
    End Sub

    Public Sub New(_PropertiesData As HCPropertiesData, _ErrorLogger As Logger)
        PropertiesData = _PropertiesData
        ErrorLogger = _ErrorLogger

        Dim UP As New UtilsPreferences
        Dim Filename = UP.GetEditPropertiesSavedSettingsFilename(CheckExisting:=True)
        If Not Filename = "" Then
            Dim JSONString As String = IO.File.ReadAllText(Filename)
            FromJSON(JSONString)
        End If

    End Sub

    Public Sub New(JSONString As String, _PropertiesData As HCPropertiesData, _ErrorLogger As Logger)
        PropertiesData = _PropertiesData
        ErrorLogger = _ErrorLogger

        FromJSON(JSONString)
    End Sub

    Public Sub Save(SaveLogger As Logger)
        Dim UP As New UtilsPreferences
        Dim Filename = UP.GetEditPropertiesSavedSettingsFilename(CheckExisting:=False)

        Dim JSONString = ToJSON()

        If Not JSONString = "" Then
            Try
                IO.File.WriteAllText(Filename, JSONString)
            Catch ex As Exception
                SaveLogger.AddWarning($"Could not save '{IO.Path.GetFileName(Filename)}'.  Exception: {ex.Message}")
            End Try
        End If
    End Sub

    Public Function ToJSON() As String
        Dim JSONString As String = ""
        Me.Version = CurrentVersion
        Try
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(Me, Newtonsoft.Json.Formatting.Indented)
        Catch ex As Exception
            JSONString = ""
        End Try
        Return JSONString
    End Function

    Public Sub FromJSON(JSONString As String)

        Me.Items.Clear()

        If String.IsNullOrWhiteSpace(JSONString) Then Exit Sub

        Dim tmpSavedSettings As EditPropertySavedSettings = Nothing

        Try
            tmpSavedSettings = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EditPropertySavedSettings)(JSONString)
            Me.Version = tmpSavedSettings.Version
            Me.Items = tmpSavedSettings.Items
        Catch ex As Exception
            tmpSavedSettings = Nothing
        End Try

        If Me.Version = 0 Then
            ' Back up legacy format file.
            Dim UP As New UtilsPreferences
            Dim Filename = UP.GetEditPropertiesSavedSettingsFilename(CheckExisting:=False) ' C:\...\Preferences\edit_properties_saved_settings.json
            Dim BackupOK As Boolean
            Dim NewFilename = Filename.Replace("edit_properties_saved_settings", "edit_properties_saved_settings_previous_format_backup")
            Try
                IO.File.WriteAllText(NewFilename, JSONString)
                BackupOK = True
            Catch ex As Exception
                BackupOK = False
                Me.ErrorLogger.AddMessage($"Unable to save backup of '{IO.Path.GetFileName(Filename)}'.  Exception: {ex.Message}")
            End Try


            Dim LegacyJSONDict As Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String)))
            Try
                LegacyJSONDict = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, Dictionary(Of String, Dictionary(Of String, String))))(JSONString)

                Dim ConvertLogger As Logger = Me.ErrorLogger.AddLogger("Convert saved settings")
                For Each Name As String In LegacyJSONDict.Keys

                    Dim tmpJSONString = Newtonsoft.Json.JsonConvert.SerializeObject(LegacyJSONDict(Name))
                    Dim tmpItem = New EditPropertyOperations(tmpJSONString, Me.PropertiesData, ConvertLogger)

                    Me.Items(Name) = tmpItem
                Next

                If BackupOK AndAlso Not ConvertLogger.HasErrors Then
                    Me.Save(ConvertLogger)
                End If

            Catch ex As Newtonsoft.Json.JsonException
                If ErrorLogger IsNot Nothing Then
                    Dim s = "Error reading properties to edit.  File format not recognized."
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If

            Catch ex As Exception
                If ErrorLogger IsNot Nothing Then
                    Dim s = $"Error reading properties to edit.  Exception: {ex.Message}"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If
            End Try

        End If

    End Sub
End Class

