<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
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
        components = New System.ComponentModel.Container()
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(246, 249, 251)
        ClientSize = New Size(1280, 820)
        MinimumSize = New Size(1050, 700)
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Dashboard - Utility Billing System"
    End Sub
End Class
