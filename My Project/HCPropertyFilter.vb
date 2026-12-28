Option Strict On

'Imports System.Reflection
'Imports Newtonsoft.Json

Public Class PropertyFilterSavedSettings
    Public Property Items As List(Of PropertyFilterOperations)


    Public Sub New()
        Dim UP As New UtilsPreferences
        Dim Infile As String = UP.GetPropertyFiltersFilename(CheckExisting:=True)
        Dim JSONString As String

        If Not Infile = "" Then
            JSONString = IO.File.ReadAllText(Infile)
            Try
                FromJSON(JSONString)
            Catch ex As Exception
                Me.Items = New List(Of PropertyFilterOperations)

                Dim s As String = $"Unable to load saved Property Filters.{vbCrLf}"
                s = $"{vbCrLf}{s}{vbCrLf}Exception: {ex.Message}."
                MsgBox(s)

                Exit Sub
            End Try
        Else
            Me.Items = New List(Of PropertyFilterOperations)
        End If

    End Sub

    Public Sub New(JSONString As String)
        FromJSON(JSONString)
    End Sub

    Public Function Copy() As PropertyFilterSavedSettings
        Return New PropertyFilterSavedSettings(Me.ToJSON)
    End Function

    Public Sub Save()
        Dim UP As New UtilsPreferences
        Dim JSONString As String
        Dim Outfile As String

        Outfile = UP.GetPropertyFiltersFilename(CheckExisting:=False)
        JSONString = ToJSON()

        IO.File.WriteAllText(Outfile, JSONString)
    End Sub

    Public Sub RemoveItem(_Name As String)
        For idx = 0 To Me.Items.Count - 1
            If String.Equals(Items(idx).Name, _Name, StringComparison.OrdinalIgnoreCase) Then
                Me.Items.RemoveAt(idx)
                Exit For
            End If
        Next
    End Sub

    Public Function GetActivePropertyFilter() As PropertyFilterOperations
        Dim tmpPropertyFilter As PropertyFilterOperations = Nothing

        For Each Item As PropertyFilterOperations In Me.Items
            If Item.IsActiveFilter Then
                tmpPropertyFilter = Item
                Exit For
            End If
        Next

        Return tmpPropertyFilter
    End Function

    Public Function GetPropertyFilter(_Name As String) As PropertyFilterOperations
        Dim tmpPropertyFilter As PropertyFilterOperations = Nothing

        For Each Item As PropertyFilterOperations In Me.Items
            If String.Equals(Item.Name, _Name, StringComparison.OrdinalIgnoreCase) Then
                tmpPropertyFilter = Item
                Exit For
            End If
        Next

        Return tmpPropertyFilter
    End Function

    Public Function GetSavedName(_Name As String) As String
        Dim Existing As PropertyFilterOperations = GetPropertyFilter(_Name)
        If Existing Is Nothing Then Return _Name
        Return Existing.Name
    End Function

    Public Function ToJSON() As String
        Dim JSONString As String

        Dim tmpItemsList As New List(Of String)

        For Each Item As PropertyFilterOperations In Items
            tmpItemsList.Add(Item.ToJSON)
        Next

        JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(tmpItemsList)

        Return JSONString
    End Function

    Public Sub FromJSON(JSONString As String)
        Dim tmpItemsList As List(Of String)

        tmpItemsList = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of String))(JSONString)

        If Me.Items Is Nothing Then
            Me.Items = New List(Of PropertyFilterOperations)
        End If

        Me.Items.Clear()

        If tmpItemsList IsNot Nothing Then
            For Each ItemJSON In tmpItemsList
                Dim P As New PropertyFilterOperations(ItemJSON)
                Me.Items.Add(P)
            Next
        End If
    End Sub

End Class

Public Class PropertyFilterOperations

    Dim _Name As String
    Public Property Name As String
        Get
            Return _Name
        End Get
        Set(value As String)
            _Name = value
        End Set
    End Property
    Public Property Formula As String  ' "A AND NOT ( B OR C )", etc.
    Public Property Conditions As List(Of PropertyFilterOperation)
    Public Property IsActiveFilter As Boolean


    Public Sub New()
        Me.Conditions = New List(Of PropertyFilterOperation)
    End Sub


    Public Sub New(JSONString As String)
        Me.Conditions = New List(Of PropertyFilterOperation)
        FromJSON(JSONString)
    End Sub

    Public Function ToJSON() As String
        Dim JSONString As String

        Dim tmpConditionsList As New List(Of String)
        Dim tmpConditionsListJSON As String
        Dim tmpDict As New Dictionary(Of String, String)

        tmpDict("Name") = Me.Name
        tmpDict("Formula") = Me.Formula
        tmpDict("IsActiveFilter") = CStr(Me.IsActiveFilter)

        For Each Condition As PropertyFilterOperation In Me.Conditions
            tmpConditionsList.Add(Condition.ToJSON)
        Next

        tmpConditionsListJSON = Newtonsoft.Json.JsonConvert.SerializeObject(tmpConditionsList)

        tmpDict("Conditions") = tmpConditionsListJSON

        If Not CheckJSONDict(tmpDict) Then
            MsgBox($"{Me.ToString}: Missing property names in JSON dictionary")
            JSONString = ""
        Else
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(tmpDict)
        End If


        Return JSONString
    End Function

    Public Sub FromJSON(JSONString As String)
        Dim tmpConditionsList As List(Of String)
        Dim tmpConditionsListJSON As String
        Dim tmpDict As Dictionary(Of String, String)

        tmpDict = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(JSONString)

        If tmpDict.Keys.Contains("ConditionsListJSON") Then
            tmpDict("Conditions") = tmpDict("ConditionsListJSON")
        End If

        If Not CheckJSONDict(tmpDict) Then
            Throw New Exception($"{Me.ToString}: Missing property names in JSON dictionary")
        End If

        Me.Name = tmpDict("Name")
        Me.Formula = tmpDict("Formula")
        Me.IsActiveFilter = CBool(tmpDict("IsActiveFilter"))

        tmpConditionsListJSON = tmpDict("Conditions")
        tmpConditionsList = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of String))(tmpConditionsListJSON)

        Me.Conditions.Clear()

        For Each ConditionJSON As String In tmpConditionsList
            Dim C As New PropertyFilterOperation(ConditionJSON)
            Me.Conditions.Add(C)
        Next

    End Sub

    Private Function CheckJSONDict(JSONDict As Dictionary(Of String, String)) As Boolean
        Dim Proceed As Boolean = True

        Dim PropInfos() As Reflection.PropertyInfo = Me.GetType.GetProperties()

        ' Check for missing info
        For Each PropInfo As Reflection.PropertyInfo In PropInfos
            If Not JSONDict.Keys.Contains(PropInfo.Name) Then
                Proceed = False
                Exit For
            End If
        Next

        Return Proceed
    End Function

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Me Then Return True

        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherPropertyFilter As PropertyFilterOperations = DirectCast(obj, PropertyFilterOperations)

        If Not OtherPropertyFilter.Conditions.Count = Me.Conditions.Count Then Return False

        If Not OtherPropertyFilter.Formula = Me.Formula Then Return False

        For i = 0 To OtherPropertyFilter.Conditions.Count - 1
            If Not Me.Conditions(i).Equals(OtherPropertyFilter.Conditions(i)) Then Return False
        Next

        Return True
    End Function

End Class

Public Class PropertyFilterOperation

    Public Property VariableName As String  ' "A", "B", etc.  Used in property filter formulas.
    Public Property PropertySetName As PropertySetNameConstants
    Public Property PropertySetActualName As String  ' "SummaryInformation", "Custom", etc.
    Public Property PropertyName As String  ' "Title", "Titolo", etc.
    Public Property EnglishName As String  ' "Title", etc.
    Public Property Comparison As ComparisonConstants
    Public Property Value As String  ' "aluminum", "%{System.Material|R1}", etc.

    Public Enum PropertySetNameConstants
        Custom
        System
        Duplicate
        Server
        Variable
    End Enum

    Public Enum ComparisonConstants
        Contains
        IsExactly
        WildcardMatch
        RegexMatch
        GreaterThan
        LessThan
        Unknown
    End Enum


    Public Sub New()

    End Sub


    Public Sub New(JSONString As String)
        FromJSON(JSONString)
    End Sub

    Public Function ToJSON() As String
        Dim JSONString As String
        Dim tmpComparisonDict As New Dictionary(Of String, String)

        tmpComparisonDict("VariableName") = Me.VariableName
        tmpComparisonDict("PropertySetName") = CStr(CInt(Me.PropertySetName))
        tmpComparisonDict("PropertySetActualName") = Me.PropertySetActualName
        tmpComparisonDict("PropertyName") = Me.PropertyName
        tmpComparisonDict("EnglishName") = Me.EnglishName
        tmpComparisonDict("Comparison") = CStr(CInt(Me.Comparison))
        tmpComparisonDict("Value") = Me.Value

        If Not CheckJSONDict(tmpComparisonDict) Then
            MsgBox($"{Me.ToString}: Missing property names in JSON dictionary")
            JSONString = ""
        Else
            JSONString = Newtonsoft.Json.JsonConvert.SerializeObject(tmpComparisonDict)
        End If

        Return JSONString
    End Function

    Public Sub FromJSON(JSONString As String)

        Dim tmpComparisonDict As Dictionary(Of String, String)
        tmpComparisonDict = Newtonsoft.Json.JsonConvert.DeserializeObject(Of Dictionary(Of String, String))(JSONString)

        If Not CheckJSONDict(tmpComparisonDict) Then
            Throw New Exception($"{Me.ToString}: Missing property names in JSON dictionary")
        End If

        Me.VariableName = tmpComparisonDict("VariableName")
        Me.PropertySetName = CType(CInt(tmpComparisonDict("PropertySetName")), PropertySetNameConstants)
        Me.PropertySetActualName = tmpComparisonDict("PropertySetActualName")
        Me.PropertyName = tmpComparisonDict("PropertyName")
        Me.EnglishName = tmpComparisonDict("EnglishName")
        Me.Comparison = CType(CInt(tmpComparisonDict("Comparison")), ComparisonConstants)
        Me.Value = tmpComparisonDict("Value")

    End Sub

    Private Function CheckJSONDict(JSONDict As Dictionary(Of String, String)) As Boolean
        Dim Proceed As Boolean = True

        Dim PropInfos() As Reflection.PropertyInfo = Me.GetType.GetProperties()

        ' Check for missing info
        For Each PropInfo As Reflection.PropertyInfo In PropInfos
            If Not JSONDict.Keys.Contains(PropInfo.Name) Then
                Proceed = False
                Exit For
            End If
        Next

        Return Proceed
    End Function

    Public Overrides Function Equals(obj As Object) As Boolean
        If obj Is Nothing OrElse [GetType]() <> obj.GetType() Then Return False

        Dim OtherCondition As PropertyFilterOperation = DirectCast(obj, PropertyFilterOperation)

        If Not OtherCondition.PropertySetName = Me.PropertySetName Then Return False
        If Not OtherCondition.PropertyName = Me.PropertyName Then Return False
        If Not OtherCondition.Comparison = Me.Comparison Then Return False
        If Not OtherCondition.Value = Me.Value Then Return False

        Return True
    End Function

End Class
