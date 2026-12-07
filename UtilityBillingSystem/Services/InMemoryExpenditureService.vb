Option Strict On
Option Explicit On

Namespace Services
    Public Enum UtilityKind
        Water
        Electricity
    End Enum

    Public NotInheritable Class ExpenditureRecord
        Public Sub New(ByVal utility As UtilityKind, ByVal amount As Decimal, ByVal expenseDate As DateTime)
            If amount < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(NameOf(amount), "Expenditure amount cannot be negative.")
            End If

            Me.Utility = utility
            Me.Amount = amount
            Me.ExpenseDate = expenseDate.Date
        End Sub

        Public ReadOnly Property Utility As UtilityKind
        Public ReadOnly Property Amount As Decimal
        Public ReadOnly Property ExpenseDate As DateTime
    End Class

    Public Class InMemoryExpenditureService
        Private ReadOnly records As New List(Of ExpenditureRecord)()

        Public Function RecordExpenditure(ByVal utility As UtilityKind, ByVal amount As Decimal, ByVal expenseDate As DateTime) As ExpenditureRecord
            If Not [Enum].IsDefined(GetType(UtilityKind), utility) Then
                Throw New ArgumentOutOfRangeException(NameOf(utility), "Select water or electricity for the expenditure.")
            End If

            Dim record As New ExpenditureRecord(utility, amount, expenseDate)
            records.Add(record)
            Return record
        End Function

        Public Function GetRecordsForMonth(ByVal selectedMonth As DateTime) As IReadOnlyList(Of ExpenditureRecord)
            Dim monthRecords As List(Of ExpenditureRecord) = records.
                Where(Function(record) record.ExpenseDate.Year = selectedMonth.Year AndAlso record.ExpenseDate.Month = selectedMonth.Month).
                OrderByDescending(Function(record) record.ExpenseDate).
                ToList()
            Return monthRecords.AsReadOnly()
        End Function

        Public Function GetExpenditureTotal(ByVal utility As UtilityKind, ByVal selectedMonth As DateTime) As Decimal
            Dim total As Decimal = Decimal.Zero
            For Each record As ExpenditureRecord In records
                If record.Utility = utility AndAlso
                   record.ExpenseDate.Year = selectedMonth.Year AndAlso
                   record.ExpenseDate.Month = selectedMonth.Month Then
                    total += record.Amount
                End If
            Next
            Return total
        End Function

        Public Function GetCombinedExpenditure(ByVal selectedMonth As DateTime, ByVal budgetService As BudgetService) As Decimal
            If budgetService Is Nothing Then
                Throw New ArgumentNullException(NameOf(budgetService))
            End If

            Dim waterTotal As Decimal = GetExpenditureTotal(UtilityKind.Water, selectedMonth)
            Dim electricityTotal As Decimal = GetExpenditureTotal(UtilityKind.Electricity, selectedMonth)
            Return budgetService.CalculateCombinedExpenditure(waterTotal, electricityTotal)
        End Function
    End Class
End Namespace
