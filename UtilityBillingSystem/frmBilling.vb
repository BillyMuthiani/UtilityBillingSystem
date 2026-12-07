Option Strict On
Option Explicit On

Imports System.Globalization
Imports UtilityBillingSystem.Services

Partial Public Class frmBilling
    Private Shared ReadOnly Navy As Color = Color.FromArgb(18, 43, 69)
    Private Shared ReadOnly Teal As Color = Color.FromArgb(18, 153, 145)
    Private Shared ReadOnly MutedText As Color = Color.FromArgb(100, 115, 129)
    Private ReadOnly billingService As New BillingService()
    Private ReadOnly expenditureService As InMemoryExpenditureService = UtilityTrackingStore.Expenditures
    Private ReadOnly dashboardOwner As frmDashboard
    Private recordExpenditureButton As Button
    Private calculatedUtility As UtilityKind
    Private calculatedAmount As Decimal

    Private utilitySelector As ComboBox
    Private utilityUnitLabel As Label
    Private rateCaptionLabel As Label
    Private previousReadingInput As TextBox
    Private currentReadingInput As TextBox
    Private unitRateInput As TextBox
    Private consumptionOutput As Label
    Private outputUnitLabel As Label
    Private billAmountOutput As Label
    Private billSummaryOutput As Label
    Private statusOutput As Label

    Public Sub New(Optional ByVal initialUtility As String = "Water", Optional ByVal dashboard As frmDashboard = Nothing)
        InitializeComponent()
        dashboardOwner = dashboard
        InitializeBillingComponents()
        SelectInitialUtility(initialUtility)
    End Sub

    Private Sub InitializeBillingComponents()
        Dim root As New TableLayoutPanel With {
            .Name = "billingRootLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.FromArgb(246, 249, 251),
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 94.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        root.Controls.Add(CreateHeader(), 0, 0)
        root.Controls.Add(CreateBillingContent(), 0, 1)

        Dim footer As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        statusOutput = New Label With {
            .Name = "lblStatus",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Padding = New Padding(24, 0, 24, 0),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Enter meter readings and a configurable unit rate to calculate an estimate."
        }
        footer.Controls.Add(statusOutput)
        root.Controls.Add(footer, 0, 2)
        Controls.Add(root)
    End Sub

    Private Function CreateHeader() As Panel
        Dim header As New Panel With {.Name = "billingHeader", .Dock = DockStyle.Fill, .BackColor = Navy}
        Dim mark As New Label With {
            .Name = "billingBrandMark",
            .BackColor = Teal,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .Text = "U",
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(24, 18),
            .Size = New Size(52, 52)
        }
        Dim title As New Label With {
            .Name = "billingTitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Utility Billing",
            .Location = New Point(92, 17)
        }
        Dim subtitle As New Label With {
            .Name = "billingSubtitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(194, 215, 228),
            .Text = "Estimate consumption and charges · not a saved or issued bill",
            .Location = New Point(94, 53)
        }
        header.Controls.Add(mark)
        header.Controls.Add(title)
        header.Controls.Add(subtitle)
        Return header
    End Function

    Private Function CreateBillingContent() As Panel
        Dim host As New Panel With {
            .Name = "billingContentHost",
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .Padding = New Padding(24, 20, 24, 20),
            .BackColor = Color.FromArgb(246, 249, 251)
        }
        Dim layout As New TableLayoutPanel With {
            .Name = "billingContentLayout",
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 4,
            .BackColor = Color.FromArgb(246, 249, 251),
            .Margin = New Padding(0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 260.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 178.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 74.0F))
        layout.Controls.Add(CreateIntro(), 0, 0)
        layout.Controls.Add(CreateInputCard(), 0, 1)
        layout.Controls.Add(CreateResultCard(), 0, 2)
        layout.Controls.Add(CreateActionButtons(), 0, 3)
        host.Controls.Add(layout)
        Return host
    End Function

    Private Function CreateIntro() As Control
        Dim intro As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.FromArgb(246, 249, 251)}
        Dim title As New Label With {
            .Name = "billingInstructionLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Calculate a bill estimate",
            .Location = New Point(0, 0)
        }
        Dim note As New Label With {
            .Name = "billingDemoRateNotice",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "No official tariffs are assumed. Enter a demonstration/configurable rate below.",
            .Location = New Point(2, 31)
        }
        intro.Controls.Add(title)
        intro.Controls.Add(note)
        Return intro
    End Function

    Private Function CreateInputCard() As Control
        Dim card As New Panel With {
            .Name = "meterReadingsCard",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(20, 16, 20, 14),
            .Margin = New Padding(0, 0, 0, 14)
        }
        Dim grid As New TableLayoutPanel With {
            .Name = "meterInputsLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 4,
            .BackColor = Color.White,
            .Margin = New Padding(0)
        }
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        grid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 49.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 76.0F))
        grid.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))

        Dim utilityLabel As Label = CreateInputLabel("Utility type", "utilityTypeLabel")
        utilitySelector = New ComboBox With {
            .Name = "cmbUtilityType",
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular),
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0, 3, 18, 5)
        }
        utilitySelector.Items.AddRange(New Object() {"Water", "Electricity"})
        AddHandler utilitySelector.SelectedIndexChanged, AddressOf UtilitySelector_SelectedIndexChanged
        Dim utilityCell As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2, .Margin = New Padding(0, 0, 12, 0)}
        utilityCell.RowStyles.Add(New RowStyle(SizeType.Absolute, 21.0F))
        utilityCell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        utilityLabel.Dock = DockStyle.Fill
        utilityCell.Controls.Add(utilityLabel, 0, 0)
        utilityCell.Controls.Add(utilitySelector, 0, 1)
        grid.Controls.Add(utilityCell, 0, 0)

        utilityUnitLabel = New Label With {
            .Name = "lblMeasurementUnit",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = Teal,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Measurement unit: m³"
        }
        grid.Controls.Add(utilityUnitLabel, 1, 0)
        grid.Controls.Add(CreateInputCell("Previous meter reading", "txtPreviousReading", "Enter the previous meter value", previousReadingInput), 0, 1)
        grid.Controls.Add(CreateInputCell("Current meter reading", "txtCurrentReading", "Enter the current meter value", currentReadingInput), 1, 1)
        grid.Controls.Add(CreateInputCell("Unit rate (KES per unit)", "txtUnitRate", "Demonstration/configurable rate", unitRateInput), 0, 2)

        rateCaptionLabel = New Label With {
            .Name = "lblRateNotice",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Rate is user-entered; no official tariff is assumed."
        }
        grid.Controls.Add(rateCaptionLabel, 1, 2)
        Dim validationHint As New Label With {
            .Name = "billingValidationHint",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Use non-negative numeric values. Decimal readings and rates are supported.",
            .TextAlign = ContentAlignment.MiddleLeft
        }
        grid.Controls.Add(validationHint, 0, 3)
        card.Controls.Add(grid)
        Return card
    End Function

    Private Function CreateInputCell(caption As String, controlName As String, placeholderText As String, ByRef textBox As TextBox) As Control
        Dim cell As New TableLayoutPanel With {
            .Name = controlName & "Cell",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .Margin = New Padding(0, 3, 18, 5)
        }
        cell.RowStyles.Add(New RowStyle(SizeType.Absolute, 23.0F))
        cell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim label As Label = CreateInputLabel(caption, controlName & "Label")
        label.Dock = DockStyle.Fill
        textBox = New TextBox With {
            .Name = controlName,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Regular),
            .Margin = New Padding(0, 3, 0, 0),
            .TextAlign = HorizontalAlignment.Left
        }
        textBox.AccessibleDescription = placeholderText
        AddHandler textBox.TextChanged, AddressOf BillingInput_TextChanged
        cell.Controls.Add(label, 0, 0)
        cell.Controls.Add(textBox, 0, 1)
        Return cell
    End Function

    Private Shared Function CreateInputLabel(caption As String, controlName As String) As Label
        Return New Label With {
            .Name = controlName,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(42, 59, 75),
            .Text = caption
        }
    End Function

    Private Function CreateResultCard() As Control
        Dim card As New Panel With {
            .Name = "calculationResultCard",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(20, 12, 20, 12),
            .Margin = New Padding(0, 0, 0, 14)
        }
        Dim layout As New TableLayoutPanel With {
            .Name = "calculationResultLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 4,
            .BackColor = Color.White
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim heading As New Label With {
            .Name = "lblEstimateHeading",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Estimated calculation",
            .Dock = DockStyle.Fill
        }
        layout.Controls.Add(heading, 0, 0)
        consumptionOutput = New Label With {
            .Name = "lblConsumption",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Consumption: —"
        }
        outputUnitLabel = New Label With {
            .Name = "lblOutputUnit",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Unit: m³"
        }
        billAmountOutput = New Label With {
            .Name = "lblBillAmount",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 14.0F, FontStyle.Bold),
            .ForeColor = Teal,
            .Text = "Estimated charge: KES —"
        }
        billSummaryOutput = New Label With {
            .Name = "lblBillSummary",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Estimate only. This calculation is not saved or issued as a bill."
        }
        layout.Controls.Add(consumptionOutput, 0, 1)
        layout.Controls.Add(outputUnitLabel, 1, 1)
        layout.Controls.Add(billAmountOutput, 0, 2)
        layout.SetColumnSpan(billAmountOutput, 2)
        layout.Controls.Add(billSummaryOutput, 0, 3)
        layout.SetColumnSpan(billSummaryOutput, 2)
        card.Controls.Add(layout)
        Return card
    End Function

    Private Function CreateActionButtons() As Control
        Dim buttons As New FlowLayoutPanel With {
            .Name = "billingActionsPanel",
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .Padding = New Padding(0, 8, 0, 0),
            .BackColor = Color.FromArgb(246, 249, 251)
        }
        Dim calculateButton As Button = CreateActionButton("btnCalculateBill", "Calculate Bill", Navy, Color.White, 160)
        Dim clearButton As Button = CreateActionButton("btnClearBilling", "Clear", Color.White, Navy, 110)
        recordExpenditureButton = CreateActionButton("btnRecordEstimatedExpenditure", "Add to Expenditure", Color.FromArgb(237, 243, 246), Navy, 165)
        recordExpenditureButton.Enabled = False
        Dim dashboardButton As Button = CreateActionButton("btnBackToDashboard", "Back to Dashboard", Teal, Color.White, 190)
        AddHandler calculateButton.Click, AddressOf CalculateBill_Click
        AddHandler clearButton.Click, AddressOf ClearBill_Click
        AddHandler recordExpenditureButton.Click, AddressOf RecordEstimatedExpenditure_Click
        AddHandler dashboardButton.Click, AddressOf BackToDashboard_Click
        buttons.Controls.Add(calculateButton)
        buttons.Controls.Add(clearButton)
        buttons.Controls.Add(recordExpenditureButton)
        buttons.Controls.Add(dashboardButton)
        Return buttons
    End Function

    Private Shared Function CreateActionButton(name As String, caption As String, background As Color, foreground As Color, width As Integer) As Button
        Return New Button With {
            .Name = name,
            .Text = caption,
            .Width = width,
            .Height = 42,
            .Margin = New Padding(0, 0, 12, 0),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = background,
            .ForeColor = foreground,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .UseVisualStyleBackColor = False
        }
    End Function

    Private Sub SelectInitialUtility(initialUtility As String)
        Select Case If(initialUtility, String.Empty).Trim().ToUpperInvariant()
            Case "WATER"
                utilitySelector.SelectedItem = "Water"
            Case "ELECTRICITY"
                utilitySelector.SelectedItem = "Electricity"
            Case Else
                utilitySelector.SelectedItem = "Water"
        End Select
    End Sub

    Private Sub UtilitySelector_SelectedIndexChanged(sender As Object, e As EventArgs)
        InvalidateCalculatedEstimate()
        Select Case Convert.ToString(utilitySelector.SelectedItem, CultureInfo.CurrentCulture)
            Case "Water"
                utilityUnitLabel.Text = "Measurement unit: m³"
                outputUnitLabel.Text = "Unit: m³"
                rateCaptionLabel.Text = "Rate is user-entered; no official tariff is assumed."
            Case "Electricity"
                utilityUnitLabel.Text = "Measurement unit: kWh"
                outputUnitLabel.Text = "Unit: kWh"
                rateCaptionLabel.Text = "Rate is user-entered; no official tariff is assumed."
        End Select
    End Sub

    Private Sub CalculateBill_Click(sender As Object, e As EventArgs)
        Dim previousReading As Decimal
        Dim currentReading As Decimal
        Dim rate As Decimal

        If Not TryReadDecimal(previousReadingInput, "Previous meter reading", previousReading) Then
            Return
        End If
        If Not TryReadDecimal(currentReadingInput, "Current meter reading", currentReading) Then
            Return
        End If
        If Not TryReadDecimal(unitRateInput, "Unit rate", rate) Then
            Return
        End If

        Try
            Dim consumption As Decimal = billingService.CalculateConsumption(previousReading, currentReading)
            Dim totalCharge As Decimal = billingService.CalculateBill(consumption, rate)
            DisplayBillSummary(previousReading, currentReading, consumption, rate, totalCharge)
            calculatedUtility = GetSelectedUtility()
            calculatedAmount = totalCharge
            recordExpenditureButton.Enabled = True
            SetStatus("Estimate calculated successfully. Choose Add to Expenditure and confirm to track it temporarily.", False)
        Catch ex As ArgumentOutOfRangeException
            SetStatus(ex.Message, True)
        Catch ex As ArgumentException
            SetStatus(ex.Message, True)
        End Try
    End Sub

    Private Sub BillingInput_TextChanged(sender As Object, e As EventArgs)
        InvalidateCalculatedEstimate()
    End Sub

    Private Sub InvalidateCalculatedEstimate()
        If recordExpenditureButton IsNot Nothing Then
            recordExpenditureButton.Enabled = False
            calculatedAmount = Decimal.Zero
        End If
    End Sub

    Private Function GetSelectedUtility() As UtilityKind
        Select Case Convert.ToString(utilitySelector.SelectedItem, CultureInfo.CurrentCulture)
            Case "Water"
                Return UtilityKind.Water
            Case "Electricity"
                Return UtilityKind.Electricity
            Case Else
                Throw New InvalidOperationException("Select water or electricity before calculating a bill.")
        End Select
    End Function

    Private Sub RecordEstimatedExpenditure_Click(sender As Object, e As EventArgs)
        If Not recordExpenditureButton.Enabled Then
            Return
        End If

        Dim confirmation As DialogResult = MessageBox.Show(
            "Add this estimated charge to temporary expenditure for " & DateTime.Today.ToString("dd MMM yyyy", CultureInfo.CurrentCulture) & "? This does not save or issue a bill.",
            "Confirm temporary expenditure",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)
        If confirmation <> DialogResult.Yes Then
            Return
        End If

        expenditureService.RecordExpenditure(calculatedUtility, calculatedAmount, DateTime.Today)
        recordExpenditureButton.Enabled = False
        SetStatus("Estimate added to temporary in-memory expenditure. It will disappear when the application closes.", False)
    End Sub

    Private Function TryReadDecimal(input As TextBox, fieldName As String, ByRef value As Decimal) As Boolean
        Dim enteredText As String = input.Text.Trim()
        If enteredText.Length = 0 Then
            SetStatus(fieldName & " is required.", True)
            input.Focus()
            Return False
        End If

        If Not Decimal.TryParse(enteredText, NumberStyles.Number, CultureInfo.CurrentCulture, value) Then
            SetStatus(fieldName & " must be a valid numeric value.", True)
            input.Focus()
            input.SelectAll()
            Return False
        End If

        Return True
    End Function

    Private Sub DisplayBillSummary(previousReading As Decimal, currentReading As Decimal, consumption As Decimal, rate As Decimal, totalCharge As Decimal)
        Dim utilityName As String = Convert.ToString(utilitySelector.SelectedItem, CultureInfo.CurrentCulture)
        Dim unit As String
        Select Case utilityName
            Case "Water"
                unit = "m³"
            Case "Electricity"
                unit = "kWh"
            Case Else
                unit = "units"
        End Select

        consumptionOutput.Text = "Consumption: " & consumption.ToString("N2", CultureInfo.CurrentCulture)
        outputUnitLabel.Text = "Unit: " & unit
        billAmountOutput.Text = "Estimated charge: KES " & totalCharge.ToString("N2", CultureInfo.CurrentCulture)
        billSummaryOutput.Text = String.Format(
            CultureInfo.CurrentCulture,
            "{0} estimate | Previous: {1:N2} | Current: {2:N2} | Consumption: {3:N2} {4} | Rate: KES {5:N2}/{4} | Not saved or issued",
            utilityName,
            previousReading,
            currentReading,
            consumption,
            unit,
            rate)
    End Sub

    Private Sub ClearBill_Click(sender As Object, e As EventArgs)
        previousReadingInput.Clear()
        currentReadingInput.Clear()
        unitRateInput.Clear()
        consumptionOutput.Text = "Consumption: —"
        billAmountOutput.Text = "Estimated charge: KES —"
        billSummaryOutput.Text = "Estimate only. This calculation is not saved or issued as a bill."
        recordExpenditureButton.Enabled = False
        calculatedAmount = Decimal.Zero
        SetStatus("Enter meter readings and a configurable unit rate to calculate an estimate.", False)
        previousReadingInput.Focus()
    End Sub

    Private Sub BackToDashboard_Click(sender As Object, e As EventArgs)
        Close()
    End Sub

    Private Sub SetStatus(message As String, isError As Boolean)
        statusOutput.Text = message
        statusOutput.ForeColor = If(isError, Color.FromArgb(179, 54, 54), MutedText)
    End Sub
End Class
