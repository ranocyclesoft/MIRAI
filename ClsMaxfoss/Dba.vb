Imports System.Data.SqlClient

Public Class Dba

    Dim ConnectionString As String = Configuration.ConfigurationManager.ConnectionStrings("IBSConnectionString").ToString


    Public Function SingleDecimal(ByRef Query As String) As Decimal


        Dim SDA As SqlDataAdapter = New SqlDataAdapter(Query, ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        Dim Result As Decimal

        Result = Convert.ToDecimal(DT.Rows(0)(0))

        Return Result

    End Function

    Public Function SingleInteger(ByRef Query As String) As Integer


        Dim SDA As SqlDataAdapter = New SqlDataAdapter(Query, ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        Dim Result As Integer

        Result = Convert.ToInt64(DT.Rows(0)(0))

        Return Result

    End Function

    Public Function SingleString(ByRef Query As String) As String

        Dim SDA As SqlDataAdapter = New SqlDataAdapter(Query, ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        Dim Result As String

        Result = DT.Rows(0)(0).ToString()

        Return Result

    End Function

    Public Function SingleDatatable(ByRef Query As String) As DataTable

        Dim SDA As SqlDataAdapter = New SqlDataAdapter(Query, ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        Dim Result As DataTable

        Result = DT

        Return Result

    End Function
End Class