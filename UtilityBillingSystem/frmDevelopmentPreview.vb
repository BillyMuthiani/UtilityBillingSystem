Option Strict On
Option Explicit On

Partial Public Class frmDevelopmentPreview
    Private Shared ReadOnly Navy As Color = Color.FromArgb(18, 43, 69)
    Private Shared ReadOnly Teal As Color = Color.FromArgb(18, 153, 145)
    Private Shared ReadOnly MutedText As Color = Color.FromArgb(100, 115, 129)
    Private activePreviewForm As Form
    Private isClosing As Boolean

    Public Sub New()
        InitializeComponent()
        InitializePreviewLauncher()
        AddHandler FormClosing, AddressOf DevelopmentPreview_FormClosing
    End Sub

    Private Sub InitializePreviewLauncher()
        Dim root As New TableLayoutPanel With {
            .Name = "previewRootLayout",
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 132.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        root.Controls.Add(CreateHeader(), 0, 0)
        root.Controls.Add(CreateFormOptions(), 0, 1)

        Dim footer As New Label With {
            .Name = "lblPreviewInstructions",
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .ForeColor = MutedText,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .Padding = New Padding(20, 0, 20, 0),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Text = "Development-only. Preview forms do not authenticate or connect to a database."
        }
        root.Controls.Add(footer, 0, 2)
        Controls.Add(root)
    End Sub

    Private Function CreateHeader() As Panel
        Dim header As New Panel With {.Name = "previewHeader", .Dock = DockStyle.Fill, .BackColor = Navy}
        Dim mark As New Label With {
            .Name = "previewBrandMark",
            .BackColor = Teal,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 22.0F, FontStyle.Bold),
            .Text = "U",
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(24, 28),
            .Size = New Size(64, 64)
        }
        Dim title As New Label With {
            .Name = "previewTitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 18.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Text = "Utility Billing System",
            .Location = New Point(108, 27)
        }
        Dim subtitle As New Label With {
            .Name = "previewSubtitleLabel",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(194, 215, 228),
            .Text = "Development form preview launcher",
            .Location = New Point(111, 69)
        }
        header.Controls.Add(mark)
        header.Controls.Add(title)
        header.Controls.Add(subtitle)
        Return header
    End Function

    Private Function CreateFormOptions() As Control
        Dim host As New Panel With {
            .Name = "previewOptionsHost",
            .Dock = DockStyle.Fill,
            .AutoScroll = True,
            .Padding = New Padding(26, 22, 26, 18),
            .BackColor = Color.FromArgb(246, 249, 251)
        }
        Dim options As New FlowLayoutPanel With {
            .Name = "previewOptionsPanel",
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .FlowDirection = FlowDirection.TopDown,
            .WrapContents = False,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        Dim sectionTitle As New Label With {
            .Name = "previewSectionTitle",
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Navy,
            .Text = "Open a form independently",
            .Margin = New Padding(0, 0, 0, 6)
        }
        Dim instruction As New Label With {
            .Name = "previewSectionInstructions",
            .AutoSize = True,
            .MaximumSize = New Size(590, 0),
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = "Each form opens in its normal application context. Close the previewed form to return here.",
            .Margin = New Padding(0, 0, 0, 16)
        }
        options.Controls.Add(sectionTitle)
        options.Controls.Add(instruction)
        AddPreviewOption(options, "btnPreviewSplash", "Preview Splash Screen", "Opens the splash and its normal simulated transition to sign-in.", AddressOf OpenSplashPreview)
        AddPreviewOption(options, "btnPreviewLogin", "Preview Login Screen", "Opens sign-in without authenticating.", AddressOf OpenLoginPreview)
        AddPreviewOption(options, "btnPreviewDashboard", "Preview Dashboard", "Opens the dashboard with its existing labelled demonstration data.", AddressOf OpenDashboardPreview)
        AddPreviewOption(options, "btnPreviewWaterBilling", "Preview Billing — Water", "Opens billing with water selected (m³).", AddressOf OpenWaterBillingPreview)
        AddPreviewOption(options, "btnPreviewElectricityBilling", "Preview Billing — Electricity", "Opens billing with electricity selected (kWh).", AddressOf OpenElectricityBillingPreview)
        AddPreviewOption(options, "btnPreviewBudget", "Preview Budget Management", "Opens the implemented budget form with session-only tracking.", AddressOf OpenBudgetPreview)
        host.Controls.Add(options)
        Return host
    End Function

    Private Sub AddPreviewOption(container As FlowLayoutPanel, buttonName As String, caption As String, description As String, handler As EventHandler)
        Dim row As New TableLayoutPanel With {
            .Name = buttonName & "Row",
            .ColumnCount = 2,
            .RowCount = 1,
            .Width = 600,
            .Height = 59,
            .Margin = New Padding(0, 3, 0, 3),
            .Padding = New Padding(0)
        }
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 225.0F))
        row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        Dim previewButton As New Button With {
            .Name = buttonName,
            .Text = caption,
            .Dock = DockStyle.Fill,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = Teal,
            .ForeColor = Color.White,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .UseVisualStyleBackColor = False,
            .Margin = New Padding(0, 2, 12, 2)
        }
        AddHandler previewButton.Click, handler
        Dim descriptionLabel As New Label With {
            .Name = buttonName & "Description",
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Regular),
            .ForeColor = MutedText,
            .Text = description,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Margin = New Padding(0)
        }
        row.Controls.Add(previewButton, 0, 0)
        row.Controls.Add(descriptionLabel, 1, 0)
        container.Controls.Add(row)
    End Sub

    Private Sub OpenSplashPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmSplash())
    End Sub

    Private Sub OpenLoginPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmLogin())
    End Sub

    Private Sub OpenDashboardPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmDashboard())
    End Sub

    Private Sub OpenWaterBillingPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmBilling("Water"))
    End Sub

    Private Sub OpenElectricityBillingPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmBilling("Electricity"))
    End Sub

    Private Sub OpenBudgetPreview(sender As Object, e As EventArgs)
        ShowPreview(New frmBudget())
    End Sub

    Private Sub ShowPreview(previewForm As Form)
        If activePreviewForm IsNot Nothing AndAlso Not activePreviewForm.IsDisposed Then
            previewForm.Dispose()
            Return
        End If

        activePreviewForm = previewForm
        previewForm.StartPosition = FormStartPosition.CenterScreen
        AddHandler previewForm.FormClosed, AddressOf PreviewForm_FormClosed
        previewForm.Show(Me)
        previewForm.BringToFront()
        previewForm.Activate()
        Hide()
    End Sub

    Private Sub PreviewForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        activePreviewForm = Nothing
        If Not isClosing AndAlso Not IsDisposed Then
            Show()
            BringToFront()
            Activate()
        End If
    End Sub

    Private Sub DevelopmentPreview_FormClosing(sender As Object, e As FormClosingEventArgs)
        isClosing = True
        If activePreviewForm IsNot Nothing AndAlso Not activePreviewForm.IsDisposed Then
            activePreviewForm.Close()
        End If
    End Sub
End Class
