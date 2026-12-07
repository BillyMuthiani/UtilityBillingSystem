Option Strict On
Option Explicit On

Partial Public Class frmLogin
    Private passwordVisible As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        txtUsername.Text = username

        If username.Length = 0 AndAlso txtPassword.Text.Length = 0 Then
            SetStatus("Enter your username or email and password.", True)
            txtUsername.Focus()
        ElseIf username.Length = 0 Then
            SetStatus("Enter your username or email.", True)
            txtUsername.Focus()
        ElseIf txtPassword.Text.Length = 0 Then
            SetStatus("Enter your password.", True)
            txtPassword.Focus()
        Else
            SetStatus("Account authentication is unavailable until database and user-account setup are confirmed.", False)
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUsername.Clear()
        txtPassword.Clear()
        passwordVisible = False
        txtPassword.UseSystemPasswordChar = True
        btnTogglePassword.Text = "Show"
        SetStatus("Enter your account details to continue.", False)
        txtUsername.Focus()
    End Sub

    Private Sub btnTogglePassword_Click(sender As Object, e As EventArgs) Handles btnTogglePassword.Click
        passwordVisible = Not passwordVisible
        txtPassword.UseSystemPasswordChar = Not passwordVisible
        btnTogglePassword.Text = If(passwordVisible, "Hide", "Show")
        txtPassword.Focus()
        txtPassword.SelectionStart = txtPassword.TextLength
    End Sub

    Private Sub SetStatus(message As String, isError As Boolean)
        lblStatus.Text = message
        lblStatus.ForeColor = If(isError, Color.FromArgb(179, 54, 54), Color.FromArgb(74, 91, 107))
    End Sub
End Class
