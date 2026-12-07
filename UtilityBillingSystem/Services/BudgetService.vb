Option Strict On
Option Explicit On

Namespace Services
    Public Enum BudgetStatus
        WithinBudget
        ApproachingLimit
        Exceeded
    End Enum

    Public Class BudgetService
        Public Const DefaultWarningThresholdPercentage As Decimal = 80D

        Private _waterBudget As Decimal
        Private _electricityBudget As Decimal
        Private _combinedBudget As Decimal

        Public ReadOnly Property WaterBudget As Decimal
            Get
                Return _waterBudget
            End Get
        End Property

        Public ReadOnly Property ElectricityBudget As Decimal
            Get
                Return _electricityBudget
            End Get
        End Property

        Public ReadOnly Property CombinedBudget As Decimal
            Get
                Return _combinedBudget
            End Get
        End Property

        Public Sub SaveBudgets(ByVal waterBudget As Decimal, ByVal electricityBudget As Decimal, ByVal combinedBudget As Decimal)
            ValidateNonNegative(waterBudget, NameOf(waterBudget))
            ValidateNonNegative(electricityBudget, NameOf(electricityBudget))
            ValidateNonNegative(combinedBudget, NameOf(combinedBudget))

            _waterBudget = waterBudget
            _electricityBudget = electricityBudget
            _combinedBudget = combinedBudget
        End Sub

        Public Function CalculateRemainingBudget(ByVal budget As Decimal, ByVal expenditure As Decimal) As Decimal
            ValidateNonNegative(budget, NameOf(budget))
            ValidateNonNegative(expenditure, NameOf(expenditure))
            Return budget - expenditure
        End Function

        Public Function CalculateBudgetUtilisationPercentage(ByVal budget As Decimal, ByVal expenditure As Decimal) As Decimal
            ValidateNonNegative(budget, NameOf(budget))
            ValidateNonNegative(expenditure, NameOf(expenditure))

            If budget = Decimal.Zero Then
                Return If(expenditure = Decimal.Zero, Decimal.Zero, 100D)
            End If

            Return expenditure / budget * 100D
        End Function

        Public Function DetermineBudgetStatus(ByVal budget As Decimal,
                                              ByVal expenditure As Decimal,
                                              Optional ByVal warningThresholdPercentage As Decimal = DefaultWarningThresholdPercentage) As BudgetStatus
            ValidateNonNegative(budget, NameOf(budget))
            ValidateNonNegative(expenditure, NameOf(expenditure))
            If warningThresholdPercentage < Decimal.Zero OrElse warningThresholdPercentage > 100D Then
                Throw New ArgumentOutOfRangeException(NameOf(warningThresholdPercentage), "Warning threshold must be between 0 and 100 percent.")
            End If

            If expenditure > budget Then
                Return BudgetStatus.Exceeded
            ElseIf expenditure = budget AndAlso budget > Decimal.Zero Then
                Return BudgetStatus.Exceeded
            ElseIf budget = Decimal.Zero AndAlso expenditure > Decimal.Zero Then
                Return BudgetStatus.Exceeded
            ElseIf budget > Decimal.Zero AndAlso expenditure / budget * 100D >= warningThresholdPercentage Then
                Return BudgetStatus.ApproachingLimit
            Else
                Return BudgetStatus.WithinBudget
            End If
        End Function

        Public Function CalculateCombinedExpenditure(ByVal waterExpenditure As Decimal, ByVal electricityExpenditure As Decimal) As Decimal
            ValidateNonNegative(waterExpenditure, NameOf(waterExpenditure))
            ValidateNonNegative(electricityExpenditure, NameOf(electricityExpenditure))
            Return waterExpenditure + electricityExpenditure
        End Function

        Private Shared Sub ValidateNonNegative(ByVal amount As Decimal, ByVal parameterName As String)
            If amount < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(parameterName, "Budgets and expenditures cannot be negative.")
            End If
        End Sub
    End Class
End Namespace
