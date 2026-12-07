Option Strict On
Option Explicit On

Namespace Services
    Public Module UtilityTrackingStore
        Public ReadOnly Budgets As New BudgetService()
        Public ReadOnly Expenditures As New InMemoryExpenditureService()
    End Module
End Namespace
