<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        brandPanel = New Panel()
        brandMark = New Label()
        brandTitle = New Label()
        taglineLabel = New Label()
        welcomeLabel = New Label()
        instructionLabel = New Label()
        usernameLabel = New Label()
        txtUsername = New TextBox()
        passwordLabel = New Label()
        txtPassword = New TextBox()
        btnTogglePassword = New Button()
        btnLogin = New Button()
        btnClear = New Button()
        lblStatus = New Label()
        footerLabel = New Label()
        brandPanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' brandPanel
        ' 
        brandPanel.BackColor = Color.FromArgb(18, 43, 69)
        brandPanel.Controls.Add(brandMark)
        brandPanel.Controls.Add(brandTitle)
        brandPanel.Controls.Add(taglineLabel)
        brandPanel.Dock = DockStyle.Top
        brandPanel.Location = New Point(0, 0)
        brandPanel.Name = "brandPanel"
        brandPanel.Size = New Size(680, 138)
        brandPanel.TabIndex = 0
        ' 
        ' brandMark
        ' 
        brandMark.BackColor = Color.FromArgb(18, 153, 145)
        brandMark.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold, GraphicsUnit.Point)
        brandMark.ForeColor = Color.White
        brandMark.Location = New Point(38, 29)
        brandMark.Name = "brandMark"
        brandMark.Size = New Size(64, 64)
        brandMark.TabIndex = 0
        brandMark.Text = "U"
        brandMark.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' brandTitle
        ' 
        brandTitle.AutoSize = True
        brandTitle.Font = New Font("Segoe UI", 19.0F, FontStyle.Bold, GraphicsUnit.Point)
        brandTitle.ForeColor = Color.White
        brandTitle.Location = New Point(120, 32)
        brandTitle.Name = "brandTitle"
        brandTitle.Size = New Size(363, 36)
        brandTitle.TabIndex = 1
        brandTitle.Text = "Utility Billing System"
        ' 
        ' taglineLabel
        ' 
        taglineLabel.AutoSize = True
        taglineLabel.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        taglineLabel.ForeColor = Color.FromArgb(194, 215, 228)
        taglineLabel.Location = New Point(123, 75)
        taglineLabel.Name = "taglineLabel"
        taglineLabel.Size = New Size(277, 19)
        taglineLabel.TabIndex = 2
        taglineLabel.Text = "Smart Water & Electricity Management"
        ' 
        ' welcomeLabel
        ' 
        welcomeLabel.AutoSize = True
        welcomeLabel.Font = New Font("Segoe UI", 19.0F, FontStyle.Bold, GraphicsUnit.Point)
        welcomeLabel.ForeColor = Color.FromArgb(18, 43, 69)
        welcomeLabel.Location = New Point(74, 165)
        welcomeLabel.Name = "welcomeLabel"
        welcomeLabel.Size = New Size(213, 36)
        welcomeLabel.TabIndex = 1
        welcomeLabel.Text = "Welcome back"
        ' 
        ' instructionLabel
        ' 
        instructionLabel.AutoSize = True
        instructionLabel.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point)
        instructionLabel.ForeColor = Color.FromArgb(100, 115, 129)
        instructionLabel.Location = New Point(77, 203)
        instructionLabel.Name = "instructionLabel"
        instructionLabel.Size = New Size(208, 17)
        instructionLabel.TabIndex = 2
        instructionLabel.Text = "Sign in to manage your utility bills."
        ' 
        ' usernameLabel
        ' 
        usernameLabel.AutoSize = True
        usernameLabel.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        usernameLabel.ForeColor = Color.FromArgb(42, 59, 75)
        usernameLabel.Location = New Point(78, 244)
        usernameLabel.Name = "usernameLabel"
        usernameLabel.Size = New Size(113, 17)
        usernameLabel.TabIndex = 3
        usernameLabel.Text = "Username or email"
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
        txtUsername.Location = New Point(80, 265)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(520, 27)
        txtUsername.TabIndex = 0
        ' 
        ' passwordLabel
        ' 
        passwordLabel.AutoSize = True
        passwordLabel.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        passwordLabel.ForeColor = Color.FromArgb(42, 59, 75)
        passwordLabel.Location = New Point(78, 307)
        passwordLabel.Name = "passwordLabel"
        passwordLabel.Size = New Size(64, 17)
        passwordLabel.TabIndex = 5
        passwordLabel.Text = "Password"
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.Location = New Point(80, 328)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(415, 27)
        txtPassword.TabIndex = 1
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnTogglePassword
        ' 
        btnTogglePassword.FlatAppearance.BorderColor = Color.FromArgb(196, 209, 218)
        btnTogglePassword.FlatStyle = FlatStyle.Flat
        btnTogglePassword.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        btnTogglePassword.ForeColor = Color.FromArgb(18, 87, 107)
        btnTogglePassword.Location = New Point(503, 328)
        btnTogglePassword.Name = "btnTogglePassword"
        btnTogglePassword.Size = New Size(97, 27)
        btnTogglePassword.TabIndex = 2
        btnTogglePassword.Text = "Show"
        btnTogglePassword.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(18, 87, 107)
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold, GraphicsUnit.Point)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(80, 379)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(250, 40)
        btnLogin.TabIndex = 3
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.White
        btnClear.FlatAppearance.BorderColor = Color.FromArgb(196, 209, 218)
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        btnClear.ForeColor = Color.FromArgb(42, 59, 75)
        btnClear.Location = New Point(350, 379)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(250, 40)
        btnClear.TabIndex = 4
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' lblStatus
        ' 
        lblStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblStatus.ForeColor = Color.FromArgb(74, 91, 107)
        lblStatus.Location = New Point(80, 431)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(520, 43)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Enter your account details to continue."
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' footerLabel
        ' 
        footerLabel.Dock = DockStyle.Bottom
        footerLabel.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point)
        footerLabel.ForeColor = Color.FromArgb(121, 135, 148)
        footerLabel.Location = New Point(0, 499)
        footerLabel.Name = "footerLabel"
        footerLabel.Size = New Size(680, 27)
        footerLabel.TabIndex = 6
        footerLabel.Text = "Version 1.0.0  |  Phase One Prototype"
        footerLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmLogin
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(246, 249, 251)
        ClientSize = New Size(680, 526)
        Controls.Add(footerLabel)
        Controls.Add(lblStatus)
        Controls.Add(btnClear)
        Controls.Add(btnLogin)
        Controls.Add(btnTogglePassword)
        Controls.Add(txtPassword)
        Controls.Add(passwordLabel)
        Controls.Add(txtUsername)
        Controls.Add(usernameLabel)
        Controls.Add(instructionLabel)
        Controls.Add(welcomeLabel)
        Controls.Add(brandPanel)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Sign In - Utility Billing System"
        brandPanel.ResumeLayout(False)
        brandPanel.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Private brandPanel As Panel
    Private brandMark As Label
    Private brandTitle As Label
    Private taglineLabel As Label
    Private welcomeLabel As Label
    Private instructionLabel As Label
    Private usernameLabel As Label
    Private txtUsername As TextBox
    Private passwordLabel As Label
    Private txtPassword As TextBox
    Private WithEvents btnTogglePassword As Button
    Private WithEvents btnLogin As Button
    Private WithEvents btnClear As Button
    Private lblStatus As Label
    Private footerLabel As Label
End Class
