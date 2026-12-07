Option Strict On
Option Explicit On

Imports System.Globalization
Imports UtilityBillingSystem.Services

Partial Public Class frmBudget
    Private Shared ReadOnly Navy As Color = Color.FromArgb(18, 43, 69)
    Private Shared ReadOnly Teal As Color = Color.FromArgb(18, 153, 145)
    Private Shared ReadOnly MutedText As Color = Color.FromArgb(100, 115, 129)
    Private ReadOnly budgetService As BudgetService = UtilityTrackingStore.Budgets
    Private ReadOnly expenditureService As InMemoryExpenditureService = UtilityTrackingStore.Expenditures

    Private txtWaterBudget As TextBox
    Private txtElectricityBudget As TextBox
    Private txtCombinedBudget As TextBox
    Private txtExpenditureAmount As TextBox
    Private cmbExpenditureUtility As ComboBox
    Private dtpExpenditureDate As DateTimePicker
    Private dtpSelectedMonth As DateTimePicker
    Private lblWaterExpenditure As Label
    Private lblElectricityExpenditure As Label
    Private lblTotalExpenditure As Label
    Private lblRemainingBudget As Label
    Private lblBudgetStatus As Label
    Private lblWaterUtilisation As Label
    Private lblElectricityUtilisation As Label
    Private lblCombinedUtilisation As Label
    Private prgWaterBudget As ProgressBar
    Private prgElectricityBudget As ProgressBar
    Private prgCombinedBudget As ProgressBar
    Private expenditureGrid As DataGridView
    Private statusLabel As Label
    Private ReadOnly dashboardOwner As frmDashboard

    Public Sub New(Optional ByVal dashboard As frmDashboard = Nothing)
        InitializeComponent()
        dashboardOwner = dashboard
        InitializeBudgetComponents()
        LoadBudgetInputs()
        RefreshBudgetOverview()
    End Sub

    Private Sub InitializeBudgetComponents()
        Dim root As New TableLayoutPanel With {
            .Name = "budgetRootLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .BackColor = Color.FromArgb(246, 249, 251),
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 90.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
        root.Controls.Add(CreateHeader(), 0, 0)
        root.Controls.Add(CreateMainContent(), 0, 1)

        Dim statusPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White}
        statusLabel = New Label With {
            .Name = "lblBudgetMessage",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Padding = New Padding(22, 0, 18, 0),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Temporary in-memory tracking only; records disappear when the application closes."
        }
        statusPanel.Controls.Add(statusLabel)
        root.Controls.Add(statusPanel, 0, 2)
        Controls.Add(root)
    End Sub

    Private Function CreateHeader() As Panel
        Dim header As New Panel With {.Name = "budgetHeader", .Dock = DockStyle.Fill, .BackColor = Navy}
        Dim mark As New Label With {
            .Name = "budgetBrandMark",
            .BackColor = Teal,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
            .Text = "U",
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(22, 17),
            .Size = New Size(52, 52)
        }
        Dim title As New Label With {
            .Name = "budgetTitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Budget Management",
            .Location = New Point(90, 14)
        }
        Dim subtitle As New Label With {
            .Name = "budgetSubtitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(194, 215, 228),
            .Text = "Configure monthly limits and review temporary expenditure records",
            .Location = New Point(92, 51)
        }
        Dim backButton As Button = CreateButton("btnBudgetBackToDashboard", "Back to Dashboard", Teal, Color.White, 190)
        backButton.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        backButton.Location = New Point(ClientSize.Width - backButton.Width - 22, 27)
        AddHandler backButton.Click, AddressOf BackToDashboard_Click
        header.Controls.Add(mark)
        header.Controls.Add(title)
        header.Controls.Add(subtitle)
        header.Controls.Add(backButton)
        AddHandler header.Resize, Sub(sender As Object, e As EventArgs)
                                      backButton.Location = New Point(header.ClientSize.Width - backButton.Width - 22, 27)
                                  End Sub
        Return header
    End Function

    Private Function CreateMainContent() As Panel
        Dim host As New Panel With {
            .Name = "budgetContentHost",
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .BackColor = Color.FromArgb(246, 249, 251),
            .Padding = New Padding(22, 14, 22, 14)
        }
        Dim layout As New TableLayoutPanel With {
            .Name = "budgetContentLayout",
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .ColumnCount = 1,
            .RowCount = 5,
            .BackColor = Color.FromArgb(246, 249, 251),
            .Margin = New Padding(0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 174.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 126.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 192.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 250.0F))
        layout.Controls.Add(CreateConfigurationSection(), 0, 0)
        layout.Controls.Add(CreateRecordSection(), 0, 1)
        layout.Controls.Add(CreateExpenditureOverview(), 0, 2)
        layout.Controls.Add(CreateProgressSection(), 0, 3)
        layout.Controls.Add(CreateHistorySection(), 0, 4)
        host.Controls.Add(layout)
        Return host
    End Function

    Private Function CreateSection(title As String, name As String) As Panel
        Dim section As New Panel With {
            .Name = name,
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(16, 10, 16, 10),
            .Margin = New Padding(0, 0, 0, 10)
        }
        Dim heading As New Label With {
            .Name = name & "Title",
            .Dock = DockStyle.Top,
            .Height = 27,
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = title
        }
        section.Controls.Add(heading)
        Return section
    End Function

    Private Function CreateConfigurationSection() As Control
        Dim section As Panel = CreateSection("Monthly budget configuration", "budgetConfigurationSection")
        Dim layout As New TableLayoutPanel With {
            .Name = "budgetConfigurationLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 2,
            .BackColor = Color.White,
            .Padding = New Padding(0, 5, 0, 0)
        }
        For column As Integer = 0 To 3
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0F))
        layout.Controls.Add(CreateBudgetInput("Water budget (KES)", "txtWaterBudget", txtWaterBudget), 0, 0)
        layout.Controls.Add(CreateBudgetInput("Electricity budget (KES)", "txtElectricityBudget", txtElectricityBudget), 1, 0)
        layout.Controls.Add(CreateBudgetInput("Combined budget (KES)", "txtCombinedBudget", txtCombinedBudget), 2, 0)

        Dim actionPanel As New FlowLayoutPanel With {
            .Name = "budgetConfigurationActions",
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .Padding = New Padding(4, 22, 0, 0)
        }
        Dim saveButton As Button = CreateButton("btnSaveBudget", "Save Budget", Navy, Color.White, 125)
        Dim clearButton As Button = CreateButton("btnClearBudget", "Clear", Color.White, Navy, 82)
        AddHandler saveButton.Click, AddressOf SaveBudget_Click
        AddHandler clearButton.Click, AddressOf ClearBudget_Click
        actionPanel.Controls.Add(saveButton)
        actionPanel.Controls.Add(clearButton)
        layout.Controls.Add(actionPanel, 3, 0)
        Dim warning As New Label With {
            .Name = "lblBudgetWarningThreshold",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Warning threshold: " & BudgetService.DefaultWarningThresholdPercentage.ToString("0", CultureInfo.CurrentCulture) & "% utilization.",
            .TextAlign = ContentAlignment.MiddleLeft
        }
        layout.Controls.Add(warning, 0, 1)
        layout.SetColumnSpan(warning, 4)
        section.Controls.Add(layout)
        Return section
    End Function

    Private Function CreateBudgetInput(caption As String, controlName As String, ByRef input As TextBox) As Control
        Dim cell As New TableLayoutPanel With {
            .Name = controlName & "Cell",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .Margin = New Padding(0, 2, 12, 4)
        }
        cell.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        cell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim label As New Label With {
            .Name = controlName & "Label",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(42, 59, 75),
            .Text = caption
        }
        input = New TextBox With {
            .Name = controlName,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        }
        cell.Controls.Add(label, 0, 0)
        cell.Controls.Add(input, 0, 1)
        Return cell
    End Function

    Private Function CreateRecordSection() As Control
        Dim section As Panel = CreateSection("Record an expenditure · temporary until the application closes", "recordExpenditureSection")
        Dim layout As New TableLayoutPanel With {
            .Name = "recordExpenditureLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 4,
            .RowCount = 2,
            .BackColor = Color.White,
            .Padding = New Padding(0, 4, 0, 0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 24.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 26.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        layout.Controls.Add(CreateFieldLabel("Utility", "lblRecordUtilityLabel"), 0, 0)
        layout.Controls.Add(CreateFieldLabel("Amount (KES)", "lblRecordAmountLabel"), 1, 0)
        layout.Controls.Add(CreateFieldLabel("Date", "lblRecordDateLabel"), 2, 0)
        cmbExpenditureUtility = New ComboBox With {
            .Name = "cmbExpenditureUtility",
            .Dock = DockStyle.Fill,
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .Margin = New Padding(0, 2, 10, 2)
        }
        cmbExpenditureUtility.Items.AddRange(New Object() {"Water", "Electricity"})
        cmbExpenditureUtility.SelectedIndex = 0
        txtExpenditureAmount = New TextBox With {
            .Name = "txtExpenditureAmount",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .Margin = New Padding(0, 2, 10, 2)
        }
        dtpExpenditureDate = New DateTimePicker With {
            .Name = "dtpExpenditureDate",
            .Dock = DockStyle.Fill,
            .Format = DateTimePickerFormat.Short,
            .Value = DateTime.Today,
            .Margin = New Padding(0, 2, 10, 2)
        }
        layout.Controls.Add(cmbExpenditureUtility, 0, 1)
        layout.Controls.Add(txtExpenditureAmount, 1, 1)
        layout.Controls.Add(dtpExpenditureDate, 2, 1)
        Dim recordButton As Button = CreateButton("btnRecordExpenditure", "Record", Teal, Color.White, 120)
        recordButton.Anchor = AnchorStyles.Left Or AnchorStyles.Top
        recordButton.Margin = New Padding(0, 2, 0, 2)
        AddHandler recordButton.Click, AddressOf RecordExpenditure_Click
        layout.Controls.Add(recordButton, 3, 1)
        section.Controls.Add(layout)
        Return section
    End Function

    Private Shared Function CreateFieldLabel(caption As String, name As String) As Label
        Return New Label With {
            .Name = name,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = MutedText,
            .Text = caption
        }
    End Function

    Private Function CreateExpenditureOverview() As Control
        Dim section As Panel = CreateSection("Selected month expenditure overview", "expenditureOverviewSection")
        Dim layout As New TableLayoutPanel With {
            .Name = "expenditureOverviewLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 2,
            .BackColor = Color.White,
            .Padding = New Padding(0, 4, 0, 0)
        }
        For column As Integer = 0 To 4
            layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
        Next
        layout.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        layout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        dtpSelectedMonth = New DateTimePicker With {
            .Name = "dtpSelectedMonth",
            .Dock = DockStyle.Fill,
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "MMMM yyyy",
            .ShowUpDown = True,
            .Value = DateTime.Today,
            .Margin = New Padding(2, 2, 8, 2)
        }
        layout.Controls.Add(dtpSelectedMonth, 0, 0)
        layout.SetColumnSpan(dtpSelectedMonth, 2)
        AddHandler dtpSelectedMonth.ValueChanged, AddressOf SelectedMonth_ValueChanged
        lblWaterExpenditure = CreateMetricLabel("lblWaterExpenditure")
        lblElectricityExpenditure = CreateMetricLabel("lblElectricityExpenditure")
        lblTotalExpenditure = CreateMetricLabel("lblTotalExpenditure")
        lblRemainingBudget = CreateMetricLabel("lblRemainingBudget")
        layout.Controls.Add(CreateMetricCell("Water", lblWaterExpenditure), 0, 1)
        layout.Controls.Add(CreateMetricCell("Electricity", lblElectricityExpenditure), 1, 1)
        layout.Controls.Add(CreateMetricCell("Total", lblTotalExpenditure), 2, 1)
        layout.Controls.Add(CreateMetricCell("Budget remaining", lblRemainingBudget), 3, 1)
        Dim totalLabel As New Label With {
            .Name = "lblSelectedMonthTotal",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Totals for selected month"
        }
        layout.Controls.Add(totalLabel, 4, 0)
        section.Controls.Add(layout)
        Return section
    End Function

    Private Shared Function CreateMetricLabel(name As String) As Label
        Return New Label With {
            .Name = name,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "KES 0.00"
        }
    End Function

    Private Shared Function CreateMetricCell(caption As String, valueLabel As Label) As Control
        Dim cell As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2,
            .Margin = New Padding(2, 0, 8, 0)
        }
        cell.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        cell.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim title As New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 7.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = caption
        }
        cell.Controls.Add(title, 0, 0)
        cell.Controls.Add(valueLabel, 0, 1)
        Return cell
    End Function

    Private Function CreateProgressSection() As Control
        Dim section As Panel = CreateSection("Budget utilization and status", "budgetProgressSection")
        Dim layout As New TableLayoutPanel With {
            .Name = "budgetProgressLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(0, 2, 0, 0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        For row As Integer = 0 To 2
            layout.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333F))
        Next
        AddProgressRow(layout, 0, "Water", "prgWaterBudget", "lblWaterUtilisation", Color.FromArgb(20, 155, 181))
        AddProgressRow(layout, 1, "Electricity", "prgElectricityBudget", Color.FromArgb(66, 122, 190))
        AddProgressRow(layout, 2, "Combined", "prgCombinedBudget", Teal)
        section.Controls.Add(layout)
        Return section
    End Function

    Private Sub AddProgressRow(layout As TableLayoutPanel, rowIndex As Integer, caption As String, progressName As String, utilisationName As String, accent As Color)
        Dim row As New TableLayoutPanel With {
            .Name = progressName & "Row",
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1,
            .Margin = New Padding(0, 1, 0, 1)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 138.0F))
        Dim nameLabel As New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = caption,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        Dim progress As New ProgressBar With {
            .Name = progressName,
            .Dock = DockStyle.Fill,
            .Maximum = 100,
            .Style = ProgressBarStyle.Continuous,
            .Margin = New Padding(4, 6, 8, 6)
        }
        progress.AccessibleDescription = accent.ToArgb().ToString(CultureInfo.InvariantCulture)
        Dim status As New Label With {
            .Name = utilisationName,
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "0% · Within budget",
            .TextAlign = ContentAlignment.MiddleLeft
        }
        row.Controls.Add(nameLabel, 0, 0)
        row.Controls.Add(progress, 1, 0)
        row.Controls.Add(status, 2, 0)
        layout.Controls.Add(row, 0, rowIndex)
        Select Case caption
            Case "Water"
                prgWaterBudget = progress
                lblWaterUtilisation = status
            Case "Electricity"
                prgElectricityBudget = progress
                lblElectricityUtilisation = status
            Case Else
                prgCombinedBudget = progress
                lblCombinedUtilisation = status
        End Select
    End Sub

    Private Sub AddProgressRow(layout As TableLayoutPanel, rowIndex As Integer, caption As String, progressName As String, accent As Color)
        Dim utilisationName As String = If(caption = "Electricity", "lblElectricityUtilisation", "lblCombinedUtilisation")
        AddProgressRow(layout, rowIndex, caption, progressName, utilisationName, accent)
    End Sub

    Private Function CreateHistorySection() As Control
        Dim section As Panel = CreateSection("Temporary expenditure records for selected month", "expenditureHistorySection")
        expenditureGrid = New DataGridView With {
            .Name = "dgvExpenditureRecords",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = True,
            .MultiSelect = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .GridColor = Color.FromArgb(231, 236, 240),
            .EnableHeadersVisualStyles = False,
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular)
        }
        expenditureGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 244, 247)
        expenditureGrid.ColumnHeadersDefaultCellStyle.ForeColor = Navy
        expenditureGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
        expenditureGrid.ColumnHeadersHeight = 28
        expenditureGrid.RowTemplate.Height = 25
        expenditureGrid.Columns.Add("recordDateColumn", "Date")
        expenditureGrid.Columns.Add("recordUtilityColumn", "Utility")
        expenditureGrid.Columns.Add("recordAmountColumn", "Amount (KES)")
        section.Controls.Add(expenditureGrid)
        Return section
    End Function

    Private Shared Function CreateButton(name As String, caption As String, background As Color, foreground As Color, width As Integer) As Button
        Return New Button With {
            .Name = name,
            .Text = caption,
            .Width = width,
            .Height = 32,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = background,
            .ForeColor = foreground,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .UseVisualStyleBackColor = False,
            .Margin = New Padding(0, 0, 8, 0)
        }
    End Function

    Private Sub LoadBudgetInputs()
        txtWaterBudget.Text = budgetService.WaterBudget.ToString(CultureInfo.CurrentCulture)
        txtElectricityBudget.Text = budgetService.ElectricityBudget.ToString(CultureInfo.CurrentCulture)
        txtCombinedBudget.Text = budgetService.CombinedBudget.ToString(CultureInfo.CurrentCulture)
    End Sub

    Private Sub SaveBudget_Click(sender As Object, e As EventArgs)
        Dim waterBudget As Decimal
        Dim electricityBudget As Decimal
        Dim combinedBudget As Decimal
        If Not TryReadAmount(txtWaterBudget, "Water budget", waterBudget) Then Return
        If Not TryReadAmount(txtElectricityBudget, "Electricity budget", electricityBudget) Then Return
        If Not TryReadAmount(txtCombinedBudget, "Combined budget", combinedBudget) Then Return

        Try
            budgetService.SaveBudgets(waterBudget, electricityBudget, combinedBudget)
            RefreshBudgetOverview()
            SetStatus("Monthly budgets updated in memory for this application session.", False)
        Catch ex As ArgumentOutOfRangeException
            SetStatus(ex.Message, True)
        End Try
    End Sub

    Private Sub ClearBudget_Click(sender As Object, e As EventArgs)
        txtWaterBudget.Clear()
        txtElectricityBudget.Clear()
        txtCombinedBudget.Clear()
        SetStatus("Budget entry fields cleared. Previously saved in-memory budgets remain unchanged until you save new values.", False)
        txtWaterBudget.Focus()
    End Sub

    Private Sub RecordExpenditure_Click(sender As Object, e As EventArgs)
        Dim amount As Decimal
        If Not TryReadAmount(txtExpenditureAmount, "Expenditure amount", amount) Then Return
        If cmbExpenditureUtility.SelectedIndex < 0 Then
            SetStatus("Select water or electricity for this expenditure.", True)
            cmbExpenditureUtility.Focus()
            Return
        End If

        Dim selectedUtility As UtilityKind
        Select Case Convert.ToString(cmbExpenditureUtility.SelectedItem, CultureInfo.CurrentCulture)
            Case "Water"
                selectedUtility = UtilityKind.Water
            Case "Electricity"
                selectedUtility = UtilityKind.Electricity
            Case Else
                SetStatus("Select a valid utility type.", True)
                Return
        End Select

        expenditureService.RecordExpenditure(selectedUtility, amount, dtpExpenditureDate.Value.Date)
        txtExpenditureAmount.Clear()
        RefreshBudgetOverview()
        If dtpExpenditureDate.Value.Year = dtpSelectedMonth.Value.Year AndAlso dtpExpenditureDate.Value.Month = dtpSelectedMonth.Value.Month Then
            SetStatus("Expenditure recorded for the selected month. This record is temporary and will disappear when the application closes.", False)
        Else
            SetStatus("Expenditure recorded. It is not included in the currently selected month.", False)
        End If
    End Sub

    Private Function TryReadAmount(input As TextBox, fieldName As String, ByRef amount As Decimal) As Boolean
        Dim enteredValue As String = input.Text.Trim()
        If enteredValue.Length = 0 Then
            SetStatus(fieldName & " is required.", True)
            input.Focus()
            Return False
        End If
        If Not Decimal.TryParse(enteredValue, NumberStyles.Number, CultureInfo.CurrentCulture, amount) Then
            SetStatus(fieldName & " must be a valid numeric amount.", True)
            input.Focus()
            input.SelectAll()
            Return False
        End If
        If amount < Decimal.Zero Then
            SetStatus(fieldName & " cannot be negative.", True)
            input.Focus()
            input.SelectAll()
            Return False
        End If
        Return True
    End Function

    Private Sub SelectedMonth_ValueChanged(sender As Object, e As EventArgs)
        RefreshBudgetOverview()
    End Sub

    Private Sub RefreshBudgetOverview()
        Dim selectedMonth As DateTime = dtpSelectedMonth.Value
        Dim waterAmount As Decimal = expenditureService.GetExpenditureTotal(UtilityKind.Water, selectedMonth)
        Dim electricityAmount As Decimal = expenditureService.GetExpenditureTotal(UtilityKind.Electricity, selectedMonth)
        Dim combinedAmount As Decimal = budgetService.CalculateCombinedExpenditure(waterAmount, electricityAmount)

        lblWaterExpenditure.Text = FormatCurrency(waterAmount)
        lblElectricityExpenditure.Text = FormatCurrency(electricityAmount)
        lblTotalExpenditure.Text = FormatCurrency(combinedAmount)
        lblRemainingBudget.Text = FormatCurrency(budgetService.CalculateRemainingBudget(budgetService.CombinedBudget, combinedAmount))

        UpdateProgress(prgWaterBudget, lblWaterUtilisation, budgetService.WaterBudget, waterAmount)
        UpdateProgress(prgElectricityBudget, lblElectricityUtilisation, budgetService.ElectricityBudget, electricityAmount)
        UpdateProgress(prgCombinedBudget, lblCombinedUtilisation, budgetService.CombinedBudget, combinedAmount)
        RefreshExpenditureGrid(selectedMonth)
    End Sub

    Private Sub UpdateProgress(progress As ProgressBar, status As Label, budget As Decimal, expenditure As Decimal)
        Dim percentage As Decimal = budgetService.CalculateBudgetUtilisationPercentage(budget, expenditure)
        Dim budgetStatus As BudgetStatus = budgetService.DetermineBudgetStatus(budget, expenditure)
        progress.Value = CInt(Math.Min(100D, Math.Max(0D, Decimal.Round(percentage, 0, MidpointRounding.AwayFromZero))))

        Dim statusText As String
        Select Case budgetStatus
            Case BudgetStatus.Exceeded
                statusText = "Budget exceeded"
                status.ForeColor = Color.FromArgb(179, 54, 54)
                If budget = Decimal.Zero Then
                    status.Text = "N/A · " & statusText
                    Return
                End If
            Case BudgetStatus.ApproachingLimit
                statusText = "Approaching limit"
                status.ForeColor = Color.FromArgb(173, 112, 20)
            Case Else
                statusText = "Within budget"
                status.ForeColor = Color.FromArgb(48, 119, 81)
        End Select
        status.Text = percentage.ToString("N1", CultureInfo.CurrentCulture) & "% · " & statusText
    End Sub

    Private Sub RefreshExpenditureGrid(selectedMonth As DateTime)
        expenditureGrid.Rows.Clear()
        For Each record As ExpenditureRecord In expenditureService.GetRecordsForMonth(selectedMonth)
            Dim utilityName As String
            Select Case record.Utility
                Case UtilityKind.Water
                    utilityName = "Water"
                Case UtilityKind.Electricity
                    utilityName = "Electricity"
                Case Else
                    utilityName = "Unknown"
            End Select
            expenditureGrid.Rows.Add(record.ExpenseDate.ToString("dd MMM yyyy", CultureInfo.CurrentCulture), utilityName, FormatCurrency(record.Amount))
        Next
    End Sub

    Private Shared Function FormatCurrency(amount As Decimal) As String
        Return "KES " & amount.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    Private Sub SetStatus(message As String, isError As Boolean)
        statusLabel.Text = message
        statusLabel.ForeColor = If(isError, Color.FromArgb(179, 54, 54), MutedText)
    End Sub

    Private Sub BackToDashboard_Click(sender As Object, e As EventArgs)
        Close()
    End Sub
End Class
