Option Strict On
Option Explicit On

Namespace Services
    Public Class BillingService
        Public Function CalculateConsumption(ByVal previousReading As Decimal, ByVal currentReading As Decimal) As Decimal
            If previousReading < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(NameOf(previousReading), "Previous meter reading cannot be negative.")
            End If

            If currentReading < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(NameOf(currentReading), "Current meter reading cannot be negative.")
            End If

            If currentReading < previousReading Then
                Throw New ArgumentException("Current meter reading cannot be less than the previous reading.", NameOf(currentReading))
            End If

            Return currentReading - previousReading
        End Function

        Public Function CalculateBill(ByVal consumption As Decimal, ByVal rate As Decimal) As Decimal
            If consumption < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(NameOf(consumption), "Consumption cannot be negative.")
            End If

            If rate < Decimal.Zero Then
                Throw New ArgumentOutOfRangeException(NameOf(rate), "Unit rate cannot be negative.")
            End If

            Return consumption * rate
        End Function
    End Class
End Namespace
