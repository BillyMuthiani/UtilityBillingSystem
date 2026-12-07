<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmBudget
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
        ClientSize = New Size(1120, 900)
        MinimumSize = New Size(920, 740)
        Name = "frmBudget"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Budget Management - Utility Billing System"
    End Sub
End Class
