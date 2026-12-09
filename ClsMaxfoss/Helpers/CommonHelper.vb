Imports System.Globalization
Imports System.Reflection

Namespace Helpers
    Public Class CommonHelper
        Public Shared Function ConvertToDate(ByVal strFormat As String, ByVal strDate As String) As DateTime
            Dim formats As String() = New String(0) {}
            formats(0) = strFormat

            Try
                Return _
                    DateTime.ParseExact(strDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal)
            Catch ex As Exception
                Return DateTime.MinValue
            End Try
        End Function

        ''' <summary>
        ''' Fungsi ini akan melakukan konversi dari DateTime ke Date String Format yyyy-MM-dd
        ''' </summary>
        ''' <param name="dateToConvert"></param>
        ''' <returns></returns>
        Public Shared Function ConvertDateToString(dateToConvert As Date) As String
            Dim strDateConverted As String = dateToConvert.Year & "-" & dateToConvert.Month.ToString().PadLeft(2, "0") &
                                             "-" & dateToConvert.Day.ToString().PadLeft(2, "0")
            Return strDateConverted
        End Function

        Public Shared Function BuildDateTimeFromSeparatedDate(txtDate As String, txtTime As String) As DateTime
            Dim dateValue As DateTime = CType(txtDate, DateTime)
            Dim timeValue As DateTime = CType(txtTime, DateTime)

            Dim oDate As DateTime = New DateTime(dateValue.Year, dateValue.Month, dateValue.Day, timeValue.Hour,
                                                 timeValue.Minute, timeValue.Second)

            Return oDate
        End Function
        Public Shared Function ConvertToDataTable(Of T)(ByVal list As IList(Of T)) As DataTable
            Dim table As New DataTable()
            Dim fields() As FieldInfo = GetType(T).GetFields()
            For Each field As FieldInfo In fields
                table.Columns.Add(field.Name, field.FieldType)
            Next
            For Each item As T In list
                Dim row As DataRow = table.NewRow()
                For Each field As FieldInfo In fields
                    row(field.Name) = field.GetValue(item)
                Next
                table.Rows.Add(row)
            Next
            Return table
        End Function
    End Class
End Namespace