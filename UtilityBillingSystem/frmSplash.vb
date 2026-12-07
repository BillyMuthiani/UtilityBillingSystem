Option Strict On
Option Explicit On

Partial Public Class frmSplash
    Private ReadOnly loadingTimer As New Timer With {.Interval = 700}
    Private loadingStep As Integer

    Public Sub New()
        InitializeComponent()
        AddHandler loadingTimer.Tick, AddressOf LoadingTimer_Tick
        AddHandler Me.FormClosed, AddressOf frmSplash_FormClosed
    End Sub

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        statusLabel.Text = "Initializing application..."
        loadingTimer.Start()
    End Sub

    Private Sub frmSplash_FormClosed(sender As Object, e As FormClosedEventArgs)
        loadingTimer.Stop()
        loadingTimer.Dispose()
    End Sub

    Private Sub LoadingTimer_Tick(sender As Object, e As EventArgs)
        loadingStep += 1

        Select Case loadingStep
            Case 1
                statusLabel.Text = "Preparing your workspace..."
            Case 2
                statusLabel.Text = "Loading the application interface..."
            Case Else
                loadingTimer.Stop()
                loadingBar.Style = ProgressBarStyle.Continuous
                loadingBar.Value = loadingBar.Maximum
                statusLabel.Text = "Ready. Database setup is pending confirmation."
                ShowLoginForm()
        End Select
    End Sub

    Private Sub ShowLoginForm()
        Dim loginForm As New frmLogin()
        AddHandler loginForm.FormClosed, AddressOf LoginForm_FormClosed
        loginForm.Show()
        Hide()
    End Sub

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        Close()
    End Sub
End Class
