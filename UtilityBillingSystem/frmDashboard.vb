Option Strict On
Option Explicit On

Imports System.Globalization

Partial Public Class frmDashboard
    Private Shared ReadOnly Navy As Color = Color.FromArgb(18, 43, 69)
    Private Shared ReadOnly Teal As Color = Color.FromArgb(18, 153, 145)
    Private Shared ReadOnly Canvas As Color = Color.FromArgb(246, 249, 251)
    Private Shared ReadOnly MutedText As Color = Color.FromArgb(100, 115, 129)
    Private ReadOnly summaryValues As New Dictionary(Of String, Label)(StringComparer.Ordinal)
    Private contentStack As FlowLayoutPanel
    Private contentHost As Panel
    Private dashboardStatus As Label
    Private recentActivityGrid As DataGridView

    Public Sub New()
        InitializeComponent()
        InitializeDashboardComponents()
        UpdateSummaryCards()
        LoadDemonstrationData()
    End Sub

    Private Sub InitializeDashboardComponents()
        Dim rootLayout As New TableLayoutPanel With {
            .ColumnCount = 2,
            .RowCount = 1,
            .Dock = DockStyle.Fill,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 228.0F))
        rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim sidebar As Panel = CreateSidebar()
        Dim workspace As TableLayoutPanel = CreateWorkspace()
        rootLayout.Controls.Add(sidebar, 0, 0)
        rootLayout.Controls.Add(workspace, 1, 0)
        Controls.Add(rootLayout)
    End Sub

    Private Function CreateSidebar() As Panel
        Dim sidebar As New Panel With {
            .Name = "sidebarPanel",
            .BackColor = Navy,
            .Dock = DockStyle.Fill
        }
        Dim sidebarLayout As New TableLayoutPanel With {
            .ColumnCount = 1,
            .RowCount = 3,
            .Dock = DockStyle.Fill,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        sidebarLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 112.0F))
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        sidebarLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 62.0F))

        Dim brand As New Panel With {.Dock = DockStyle.Fill, .BackColor = Navy}
        Dim mark As New Label With {
            .Name = "sidebarBrandMark",
            .BackColor = Teal,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .Text = "U",
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(18, 24),
            .Size = New Size(48, 48)
        }
        Dim brandName As New Label With {
            .Name = "sidebarBrandName",
            .AutoSize = True,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .Text = "UTILITY BILLING",
            .Location = New Point(78, 28)
        }
        Dim brandSubheading As New Label With {
            .Name = "sidebarBrandTagline",
            .AutoSize = True,
            .ForeColor = Color.FromArgb(194, 215, 228),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .Text = "Water & Electricity",
            .Location = New Point(78, 52)
        }
        brand.Controls.Add(mark)
        brand.Controls.Add(brandName)
        brand.Controls.Add(brandSubheading)

        Dim navigation As New FlowLayoutPanel With {
            .Name = "navigationPanel",
            .BackColor = Navy,
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .AutoScroll = True,
            .Padding = New Padding(10, 8, 8, 8)
        }
        AddNavigationButton(navigation, "btnDashboard", "Dashboard", True)
        AddNavigationButton(navigation, "btnWaterBilling", "Water Billing", False)
        AddNavigationButton(navigation, "btnElectricityBilling", "Electricity Billing", False)
        AddNavigationButton(navigation, "btnBudgetManagement", "Budget Management", False)
        AddNavigationButton(navigation, "btnReports", "Reports", False)
        AddNavigationButton(navigation, "btnSettings", "Settings", False)

        Dim logoutButton As Button = CreateNavigationButton("btnLogout", "Logout", False)
        logoutButton.Dock = DockStyle.Fill
        logoutButton.Margin = New Padding(10, 6, 10, 8)
        AddHandler logoutButton.Click, AddressOf btnLogout_Click

        sidebarLayout.Controls.Add(brand, 0, 0)
        sidebarLayout.Controls.Add(navigation, 0, 1)
        sidebarLayout.Controls.Add(logoutButton, 0, 2)
        sidebar.Controls.Add(sidebarLayout)
        Return sidebar
    End Function

    Private Sub AddNavigationButton(container As FlowLayoutPanel, name As String, caption As String, isSelected As Boolean)
        Dim navigationButton As Button = CreateNavigationButton(name, caption, isSelected)
        AddHandler navigationButton.Click, AddressOf NavigationButton_Click
        container.Controls.Add(navigationButton)
    End Sub

    Private Function CreateNavigationButton(name As String, caption As String, isSelected As Boolean) As Button
        Return New Button With {
            .Name = name,
            .Text = caption,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(14, 0, 4, 0),
            .Size = New Size(194, 44),
            .Margin = New Padding(0, 3, 0, 3),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = If(isSelected, Color.FromArgb(35, 75, 101), Navy),
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.5F, If(isSelected, FontStyle.Bold, FontStyle.Regular)),
            .UseVisualStyleBackColor = False
        }
    End Function

    Private Function CreateWorkspace() As TableLayoutPanel
        Dim workspace As New TableLayoutPanel With {
            .Name = "workspaceLayout",
            .ColumnCount = 1,
            .RowCount = 3,
            .Dock = DockStyle.Fill,
            .BackColor = Canvas,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        workspace.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        workspace.RowStyles.Add(New RowStyle(SizeType.Absolute, 88.0F))
        workspace.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        workspace.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        workspace.Controls.Add(CreateHeader(), 0, 0)

        contentHost = New Panel With {
            .Name = "dashboardContentHost",
            .Dock = DockStyle.Fill,
            .BackColor = Canvas,
            .AutoScroll = True,
            .Padding = New Padding(18, 12, 18, 16)
        }
        contentStack = New FlowLayoutPanel With {
            .Name = "dashboardContentStack",
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        contentHost.Controls.Add(contentStack)
        AddHandler contentHost.SizeChanged, AddressOf ContentHost_SizeChanged
        contentStack.Controls.Add(CreateDemonstrationNotice())
        contentStack.Controls.Add(CreateSummaryCards())
        contentStack.Controls.Add(CreateUsageOverview())
        contentStack.Controls.Add(CreateRecentActivity())
        workspace.Controls.Add(contentHost, 0, 1)
        ContentHost_SizeChanged(contentHost, EventArgs.Empty)

        dashboardStatus = New Label With {
            .Name = "dashboardStatusLabel",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .ForeColor = MutedText,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .Text = "Dashboard preview · Values shown are demonstration data only.",
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(18, 0, 0, 0)
        }
        workspace.Controls.Add(dashboardStatus, 0, 2)
        Return workspace
    End Function

    Private Function CreateHeader() As Panel
        Dim header As New Panel With {
            .Name = "dashboardHeader",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Padding = New Padding(24, 12, 24, 8)
        }
        Dim title As New Label With {
            .Name = "dashboardTitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Dashboard",
            .Location = New Point(24, 12)
        }
        Dim welcome As New Label With {
            .Name = "dashboardWelcomeLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Welcome · Utility Billing System",
            .Location = New Point(26, 49)
        }
        Dim currentDate As New Label With {
            .Name = "currentDateLabel",
            .AutoSize = True,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", CultureInfo.CurrentCulture)
        }
        header.Controls.Add(title)
        header.Controls.Add(welcome)
        header.Controls.Add(currentDate)
        AddHandler header.Resize, Sub(sender As Object, e As EventArgs)
                                      currentDate.Location = New Point(Math.Max(24, header.ClientSize.Width - currentDate.Width - 24), 34)
                                  End Sub
        Return header
    End Function

    Private Function CreateDemonstrationNotice() As Panel
        Dim notice As New Panel With {
            .Name = "demonstrationDataNotice",
            .Height = 42,
            .BackColor = Color.FromArgb(255, 246, 222),
            .Margin = New Padding(0, 0, 0, 12),
            .Padding = New Padding(12, 0, 12, 0)
        }
        Dim noticeText As New Label With {
            .Name = "demonstrationDataNoticeLabel",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(126, 82, 15),
            .Text = "DEMONSTRATION DATA — NOT REAL CUSTOMER OR BILLING RECORDS",
            .TextAlign = ContentAlignment.MiddleLeft
        }
        notice.Controls.Add(noticeText)
        Return notice
    End Function

    Private Function CreateSummaryCards() As TableLayoutPanel
        Dim cards As New TableLayoutPanel With {
            .Name = "summaryCardsLayout",
            .ColumnCount = 4,
            .RowCount = 1,
            .Height = 132,
            .Margin = New Padding(0, 0, 0, 14),
            .Padding = New Padding(0),
            .BackColor = Canvas
        }
        For column As Integer = 0 To 3
            cards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        cards.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        cards.Controls.Add(CreateSummaryCard("Monthly expenditure", "summaryMonthlyExpenditure", "KES", Teal), 0, 0)
        cards.Controls.Add(CreateSummaryCard("Water consumption", "summaryWaterConsumption", "m³", Color.FromArgb(20, 155, 181)), 1, 0)
        cards.Controls.Add(CreateSummaryCard("Electricity consumption", "summaryElectricityConsumption", "kWh", Color.FromArgb(66, 122, 190)), 2, 0)
        cards.Controls.Add(CreateSummaryCard("Remaining budget", "summaryRemainingBudget", "KES", Color.FromArgb(109, 145, 91)), 3, 0)
        Return cards
    End Function

    Private Function CreateSummaryCard(title As String, valueKey As String, unit As String, accent As Color) As Panel
        Dim card As New Panel With {
            .Name = valueKey & "Card",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Margin = New Padding(6),
            .Padding = New Padding(15, 13, 12, 10)
        }
        Dim accentBar As New Panel With {
            .Dock = DockStyle.Left,
            .Width = 4,
            .BackColor = accent
        }
        Dim titleLabel As New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = title,
            .Location = New Point(17, 15)
        }
        Dim valueLabel As New Label With {
            .Name = valueKey,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 17.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Location = New Point(16, 43)
        }
        Dim unitLabel As New Label With {
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = unit,
            .Location = New Point(18, 78)
        }
        card.Controls.Add(accentBar)
        card.Controls.Add(titleLabel)
        card.Controls.Add(valueLabel)
        card.Controls.Add(unitLabel)
        summaryValues.Add(valueKey, valueLabel)
        Return card
    End Function

    Private Function CreateUsageOverview() As Panel
        Dim section As New Panel With {
            .Name = "usageOverviewSection",
            .Height = 286,
            .BackColor = Canvas,
            .Margin = New Padding(0, 0, 0, 12)
        }
        Dim sectionTitle As New Label With {
            .Name = "usageOverviewTitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Usage overview · last 6 months",
            .Location = New Point(2, 0)
        }
        Dim charts As New TableLayoutPanel With {
            .Name = "usageChartsLayout",
            .ColumnCount = 3,
            .RowCount = 1,
            .Height = 246,
            .Location = New Point(0, 35),
            .BackColor = Canvas,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        For column As Integer = 0 To 2
            charts.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
        Next
        charts.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        charts.Controls.Add(CreateChartCard("Water consumption · m³", New Decimal() {28D, 31D, 26D, 34D, 37D, 38.6D}, Color.FromArgb(20, 155, 181)), 0, 0)
        charts.Controls.Add(CreateChartCard("Electricity consumption · kWh", New Decimal() {184D, 201D, 194D, 210D, 207D, 214D}, Color.FromArgb(66, 122, 190)), 1, 0)
        charts.Controls.Add(CreateChartCard("Monthly expenditure · KES", New Decimal() {10400D, 11250D, 9800D, 12000D, 11750D, 12450D}, Teal), 2, 0)
        section.Controls.Add(sectionTitle)
        section.Controls.Add(charts)
        AddHandler section.Resize, Sub(sender As Object, e As EventArgs)
                                       charts.Width = section.ClientSize.Width
                                   End Sub
        Return section
    End Function

    Private Function CreateChartCard(title As String, values As Decimal(), accent As Color) As Panel
        Dim card As New Panel With {
            .Name = "chartCard" & title.Replace(" ", String.Empty).Replace("·", String.Empty),
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Margin = New Padding(6),
            .Padding = New Padding(10)
        }
        Dim titleLabel As New Label With {
            .AutoSize = False,
            .Dock = DockStyle.Top,
            .Height = 36,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = title,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        Dim canvas As New Panel With {
            .Name = "chartCanvas",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .AccessibleDescription = "Demonstration chart values"
        }
        AddHandler canvas.Paint, Sub(sender As Object, e As PaintEventArgs)
                                     DrawMiniChart(e.Graphics, canvas.ClientRectangle, values, accent)
                                 End Sub
        card.Controls.Add(canvas)
        card.Controls.Add(titleLabel)
        Return card
    End Function

    Private Shared Sub DrawMiniChart(graphics As Graphics, bounds As Rectangle, values As Decimal(), accent As Color)
        If values.Length = 0 OrElse bounds.Width < 30 OrElse bounds.Height < 40 Then
            Return
        End If

        graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Dim plotLeft As Integer = 14
        Dim plotTop As Integer = 8
        Dim plotBottom As Integer = bounds.Height - 28
        Dim plotWidth As Integer = bounds.Width - plotLeft - 8
        Dim plotHeight As Integer = plotBottom - plotTop
        If plotWidth <= 0 OrElse plotHeight <= 0 Then
            Return
        End If

        Using gridPen As New Pen(Color.FromArgb(229, 235, 239), 1.0F),
              barBrush As New SolidBrush(accent),
              labelBrush As New SolidBrush(MutedText),
              monthFont As New Font("Segoe UI", 7.0F, FontStyle.Regular)
            For line As Integer = 0 To 2
                Dim y As Integer = plotTop + CInt(plotHeight * line / 2.0R)
                graphics.DrawLine(gridPen, plotLeft, y, plotLeft + plotWidth, y)
            Next

            Dim maximum As Decimal = values.Max()
            If maximum <= Decimal.Zero Then
                Return
            End If
            Dim slotWidth As Double = CDbl(plotWidth) / values.Length
            Dim barWidth As Integer = Math.Max(5, CInt(slotWidth * 0.48R))
            Dim monthNames As String() = {"Jul", "Aug", "Sep", "Oct", "Nov", "Dec"}
            For index As Integer = 0 To values.Length - 1
                Dim barHeight As Integer = CInt(CDbl(values(index) / maximum) * (plotHeight - 4))
                Dim x As Integer = plotLeft + CInt(index * slotWidth + (slotWidth - barWidth) / 2.0R)
                Dim y As Integer = plotBottom - barHeight
                graphics.FillRectangle(barBrush, x, y, barWidth, barHeight)
                Dim labelBounds As New Rectangle(plotLeft + CInt(index * slotWidth), plotBottom + 5, CInt(slotWidth), 17)
                Dim format As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Near}
                graphics.DrawString(monthNames(index), monthFont, labelBrush, labelBounds, format)
                format.Dispose()
            Next
        End Using
    End Sub

    Private Function CreateRecentActivity() As Panel
        Dim section As New Panel With {
            .Name = "recentActivitySection",
            .Height = 292,
            .BackColor = Color.White,
            .Padding = New Padding(14, 10, 14, 12),
            .Margin = New Padding(0, 0, 0, 10)
        }
        Dim sectionTitle As New Label With {
            .Name = "recentActivityTitleLabel",
            .Dock = DockStyle.Top,
            .Height = 32,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Recent activity · demonstration records"
        }
        recentActivityGrid = New DataGridView With {
            .Name = "recentActivityGrid",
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
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular)
        }
        recentActivityGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(239, 244, 247)
        recentActivityGrid.ColumnHeadersDefaultCellStyle.ForeColor = Navy
        recentActivityGrid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        recentActivityGrid.ColumnHeadersHeight = 34
        recentActivityGrid.RowTemplate.Height = 30
        recentActivityGrid.Columns.Add("activityDateColumn", "Date")
        recentActivityGrid.Columns.Add("utilityTypeColumn", "Utility type")
        recentActivityGrid.Columns.Add("consumptionColumn", "Consumption")
        recentActivityGrid.Columns.Add("amountColumn", "Amount (KES)")
        recentActivityGrid.Columns.Add("paymentStatusColumn", "Payment status")
        section.Controls.Add(recentActivityGrid)
        section.Controls.Add(sectionTitle)
        Return section
    End Function

    Private Sub ContentHost_SizeChanged(sender As Object, e As EventArgs)
        If contentHost IsNot Nothing AndAlso contentStack IsNot Nothing Then
            Dim availableWidth As Integer = Math.Max(760, contentHost.ClientSize.Width - contentHost.Padding.Horizontal)
            contentStack.Width = availableWidth
            For Each section As Control In contentStack.Controls
                section.Width = availableWidth
            Next
        End If
    End Sub

    Private Sub UpdateSummaryCards()
        summaryValues("summaryMonthlyExpenditure").Text = FormatCurrencyValue(12450D)
        summaryValues("summaryWaterConsumption").Text = 38.6D.ToString("N1", CultureInfo.CurrentCulture)
        summaryValues("summaryElectricityConsumption").Text = 214D.ToString("N0", CultureInfo.CurrentCulture)
        summaryValues("summaryRemainingBudget").Text = FormatCurrencyValue(7550D)
    End Sub

    Private Shared Function FormatCurrencyValue(amount As Decimal) As String
        Return amount.ToString("N2", CultureInfo.CurrentCulture)
    End Function

    Private Sub LoadDemonstrationData()
        recentActivityGrid.Rows.Clear()
        recentActivityGrid.Rows.Add("06 Dec 2026", "Water", "6.4 m³", "1,920.00", "Paid")
        recentActivityGrid.Rows.Add("04 Dec 2026", "Electricity", "42 kWh", "2,730.00", "Pending")
        recentActivityGrid.Rows.Add("28 Nov 2026", "Water", "5.8 m³", "1,740.00", "Paid")
        For Each row As DataGridViewRow In recentActivityGrid.Rows
            row.Cells("amountColumn").Value = "KES " & Convert.ToString(row.Cells("amountColumn").Value, CultureInfo.CurrentCulture)
        Next
    End Sub

    Private Sub NavigationButton_Click(sender As Object, e As EventArgs)
        Dim clickedButton As Button = DirectCast(sender, Button)
        Select Case clickedButton.Name
            Case "btnDashboard"
                dashboardStatus.Text = "Dashboard preview · Values shown are demonstration data only."
            Case "btnWaterBilling"
                OpenBillingForm("Water")
            Case "btnElectricityBilling"
                OpenBillingForm("Electricity")
            Case "btnBudgetManagement"
                OpenBudgetForm()
            Case Else
                dashboardStatus.Text = clickedButton.Text & " is not available in this dashboard stage."
        End Select
    End Sub

    Private Sub OpenBudgetForm()
        Dim budgetForm As New frmBudget(Me)
        AddHandler budgetForm.FormClosed, AddressOf BudgetForm_FormClosed
        budgetForm.Show()
        Hide()
    End Sub

    Private Sub BudgetForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        If Not IsDisposed Then
            Show()
            Activate()
        End If
    End Sub

    Private Sub OpenBillingForm(utilityName As String)
        Dim billingForm As New frmBilling(utilityName, Me)
        AddHandler billingForm.FormClosed, AddressOf BillingForm_FormClosed
        billingForm.Show()
        Hide()
    End Sub

    Private Sub BillingForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        If Not IsDisposed Then
            Show()
            Activate()
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        dashboardStatus.Text = "No authenticated session exists. Returning to sign-in."
        Dim loginForm As New frmLogin()
        AddHandler loginForm.FormClosed, AddressOf SignInForm_FormClosed
        loginForm.Show()
        Hide()
    End Sub

    Private Sub SignInForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        Close()
    End Sub
End Class
