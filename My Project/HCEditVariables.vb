Option Strict On

Public Class EditVariableOperations
    Public Property Items As New List(Of EditVariableOperation)
    Public Property Version As Integer = 0

    Public Const CurrentVersion As Integer = 1

    Private ErrorLogger As Logger

    Public Sub New()
    End Sub

    Public Sub New(JSONString As String, _ErrorLogger As Logger)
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

        Dim tmpOperations As EditVariableOperations = Nothing

        Try
            tmpOperations = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EditVariableOperations)(JSONString)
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
                        Dim tmpOperation As New EditVariableOperation With {
                            .VariableName = LegacyJSONDict(IdxString)("VariableName"),
                            .Formula = LegacyJSONDict(IdxString)("Formula"),
                            .UnitType = LegacyJSONDict(IdxString)("UnitType").Trim,
                            .ChangeName = CBool(LegacyJSONDict(IdxString)("ChangeName")),
                            .NewName = LegacyJSONDict(IdxString)("NewName"),
                            .Expose = CBool(LegacyJSONDict(IdxString)("Expose")),
                            .ExposeName = LegacyJSONDict(IdxString)("ExposeName")
                        }

                        Me.Items.Add(tmpOperation)
                    Catch ex As Exception
                        If ErrorLogger IsNot Nothing Then
                            Dim s = $"Error reading variables to edit.  Exception: {ex.Message}"
                            If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                        End If
                    End Try

                Next
            Catch ex As Exception
                If ErrorLogger IsNot Nothing Then
                    Dim s = $"Error reading variables to edit.  Exception: {ex.Message}"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If
            End Try

        End If

    End Sub

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherOperations As EditVariableOperations = DirectCast(obj, EditVariableOperations)

        If Not OtherOperations.Items.Count = Me.Items.Count Then Return False
        For i = 0 To OtherOperations.Items.Count - 1
            If Not Me.Items(i).Equals(OtherOperations.Items(i)) Then Return False
        Next
        Return True
    End Function
End Class

Public Class EditVariableOperation
    ' Legacy dictionary format
    '{
    '    "1":
    '    {
    '        "VariableName":"v1"
    '        "Formula":"1",
    '        "UnitType":"Distance",
    '        "ChangeName":"True",
    '        "NewName":"length"
    '        "Expose":"True",
    '        "ExposeName":"var1"
    '    },
    '    "2":
    '    ...
    '}

    Public Property VariableName As String = ""
    Public Property Formula As String = ""
    Public Property UnitType As String = ""
    Public Property ChangeName As Boolean = False
    Public Property NewName As String = ""
    Public Property Expose As Boolean = False
    Public Property ExposeName As String = ""

    Public Sub New()

    End Sub

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherOperation As EditVariableOperation = DirectCast(obj, EditVariableOperation)

        If Not OtherOperation.VariableName = Me.VariableName Then Return False
        If Not OtherOperation.Formula = Me.Formula Then Return False
        If Not OtherOperation.UnitType = Me.UnitType Then Return False
        If Not OtherOperation.ChangeName = Me.ChangeName Then Return False
        If Not OtherOperation.NewName = Me.NewName Then Return False
        If Not OtherOperation.Expose = Me.Expose Then Return False
        If Not OtherOperation.ExposeName = Me.ExposeName Then Return False

        Return True
    End Function

End Class

Public Class EditVariableSavedSettings
    Public Property Items As New Dictionary(Of String, EditVariableOperations)(StringComparer.OrdinalIgnoreCase)
    Public Property Version As Integer = 0

    Public Const CurrentVersion As Integer = 1

    Private ErrorLogger As Logger

    Public Sub New()
    End Sub

    Public Sub New(_ErrorLogger As Logger)
        ErrorLogger = _ErrorLogger

        Dim UP As New UtilsPreferences
        Dim Filename = UP.GetEditVariablesSavedSettingsFilename(CheckExisting:=True)
        If Not Filename = "" Then
            Dim JSONString As String = IO.File.ReadAllText(Filename)
            FromJSON(JSONString)
        End If

    End Sub

    Public Sub New(JSONString As String, _ErrorLogger As Logger)
        ErrorLogger = _ErrorLogger

        FromJSON(JSONString)
    End Sub

    Public Sub Save(SaveLogger As Logger)
        Dim UP As New UtilsPreferences
        Dim Filename = UP.GetEditVariablesSavedSettingsFilename(CheckExisting:=False)

        Dim JSONString = ToJSON()

        If Not JSONString = "" Then
            Try
                IO.File.WriteAllText(Filename, JSONString)
            Catch ex As Exception
                SaveLogger.AddMessage($"Could not save '{IO.Path.GetFileName(Filename)}'.  Exception: {ex.Message}")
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

        Dim tmpSavedSettings As EditVariableSavedSettings = Nothing

        Try
            tmpSavedSettings = Newtonsoft.Json.JsonConvert.DeserializeObject(Of EditVariableSavedSettings)(JSONString)
            Me.Version = tmpSavedSettings.Version
            Me.Items = tmpSavedSettings.Items
        Catch ex As Exception
            tmpSavedSettings = Nothing
        End Try

        If Me.Version = 0 Then
            ' Back up legacy format file.
            Dim UP As New UtilsPreferences
            Dim Filename = UP.GetEditVariablesSavedSettingsFilename(CheckExisting:=False) ' C:\...\Preferences\edit_variables_saved_settings.json
            Dim BackupOK As Boolean
            Dim NewFilename = Filename.Replace("edit_variables_saved_settings", "edit_variables_saved_settings_previous_format_backup")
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
                    Dim tmpItem = New EditVariableOperations(tmpJSONString, ConvertLogger)

                    Me.Items(Name) = tmpItem
                Next

                If BackupOK AndAlso Not ConvertLogger.HasErrors Then
                    Me.Save(ConvertLogger)
                End If

            Catch ex As Newtonsoft.Json.JsonException
                If ErrorLogger IsNot Nothing Then
                    Dim s = "Error reading variables to edit.  File format not recognized."
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If

            Catch ex As Exception
                If ErrorLogger IsNot Nothing Then
                    Dim s = $"Error reading variables to edit.  Exception: {ex.Message}"
                    If Not ErrorLogger.ContainsMessage(s) Then ErrorLogger.AddMessage(s)
                End If
            End Try

        End If

    End Sub
End Class

