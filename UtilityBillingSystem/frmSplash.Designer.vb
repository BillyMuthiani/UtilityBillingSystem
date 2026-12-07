<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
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
        titleLabel = New Label()
        taglineLabel = New Label()
        loadingBar = New ProgressBar()
        statusLabel = New Label()
        footerLabel = New Label()
        brandPanel.SuspendLayout()
        SuspendLayout()
        ' 
        ' brandPanel
        ' 
        brandPanel.BackColor = Color.FromArgb(18, 43, 69)
        brandPanel.Controls.Add(brandMark)
        brandPanel.Controls.Add(titleLabel)
        brandPanel.Controls.Add(taglineLabel)
        brandPanel.Dock = DockStyle.Top
        brandPanel.Location = New Point(0, 0)
        brandPanel.Name = "brandPanel"
        brandPanel.Size = New Size(680, 278)
        brandPanel.TabIndex = 0
        ' 
        ' brandMark
        ' 
        brandMark.BackColor = Color.FromArgb(18, 153, 145)
        brandMark.Font = New Font("Segoe UI", 29.0F, FontStyle.Bold, GraphicsUnit.Point)
        brandMark.ForeColor = Color.White
        brandMark.Location = New Point(294, 44)
        brandMark.Name = "brandMark"
        brandMark.Size = New Size(92, 92)
        brandMark.TabIndex = 0
        brandMark.Text = "U"
        brandMark.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' titleLabel
        ' 
        titleLabel.AutoSize = True
        titleLabel.Font = New Font("Segoe UI", 25.0F, FontStyle.Bold, GraphicsUnit.Point)
        titleLabel.ForeColor = Color.White
        titleLabel.Location = New Point(98, 151)
        titleLabel.Name = "titleLabel"
        titleLabel.Size = New Size(484, 46)
        titleLabel.TabIndex = 1
        titleLabel.Text = "Utility Billing System"
        titleLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' taglineLabel
        ' 
        taglineLabel.AutoSize = True
        taglineLabel.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular, GraphicsUnit.Point)
        taglineLabel.ForeColor = Color.FromArgb(194, 215, 228)
        taglineLabel.Location = New Point(190, 210)
        taglineLabel.Name = "taglineLabel"
        taglineLabel.Size = New Size(300, 20)
        taglineLabel.TabIndex = 2
        taglineLabel.Text = "Smart Water & Electricity Management"
        taglineLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' loadingBar
        ' 
        loadingBar.Dock = DockStyle.Top
        loadingBar.Location = New Point(0, 278)
        loadingBar.MarqueeAnimationSpeed = 24
        loadingBar.Name = "loadingBar"
        loadingBar.Size = New Size(680, 7)
        loadingBar.Style = ProgressBarStyle.Marquee
        loadingBar.TabIndex = 1
        ' 
        ' statusLabel
        ' 
        statusLabel.Dock = DockStyle.Top
        statusLabel.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular, GraphicsUnit.Point)
        statusLabel.ForeColor = Color.FromArgb(74, 91, 107)
        statusLabel.Location = New Point(0, 285)
        statusLabel.Name = "statusLabel"
        statusLabel.Padding = New Padding(0, 15, 0, 0)
        statusLabel.Size = New Size(680, 47)
        statusLabel.TabIndex = 2
        statusLabel.Text = "Starting..."
        statusLabel.TextAlign = ContentAlignment.TopCenter
        ' 
        ' footerLabel
        ' 
        footerLabel.Dock = DockStyle.Bottom
        footerLabel.Font = New Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point)
        footerLabel.ForeColor = Color.FromArgb(121, 135, 148)
        footerLabel.Location = New Point(0, 359)
        footerLabel.Name = "footerLabel"
        footerLabel.Size = New Size(680, 27)
        footerLabel.TabIndex = 3
        footerLabel.Text = "Version 1.0.0  |  Phase One Prototype"
        footerLabel.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(246, 249, 251)
        ClientSize = New Size(680, 386)
        Controls.Add(footerLabel)
        Controls.Add(statusLabel)
        Controls.Add(loadingBar)
        Controls.Add(brandPanel)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        MinimizeBox = False
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Utility Billing System"
        brandPanel.ResumeLayout(False)
        brandPanel.PerformLayout()
        ResumeLayout(False)
    End Sub

    Private brandPanel As Panel
    Private brandMark As Label
    Private titleLabel As Label
    Private taglineLabel As Label
    Private loadingBar As ProgressBar
    Private statusLabel As Label
    Private footerLabel As Label
End Class
