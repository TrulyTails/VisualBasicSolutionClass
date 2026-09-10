<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Page1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnDisplayMessage = New Button()
        lblMessage = New Label()
        SuspendLayout()
        ' 
        ' btnDisplayMessage
        ' 
        btnDisplayMessage.Location = New Point(324, 221)
        btnDisplayMessage.Name = "btnDisplayMessage"
        btnDisplayMessage.Size = New Size(137, 88)
        btnDisplayMessage.TabIndex = 0
        btnDisplayMessage.Text = "Button1"
        btnDisplayMessage.UseVisualStyleBackColor = True
        ' 
        ' lblMessage
        ' 
        lblMessage.AutoSize = True
        lblMessage.ForeColor = Color.MediumOrchid
        lblMessage.Location = New Point(324, 145)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(120, 20)
        lblMessage.TabIndex = 1
        lblMessage.Text = "Click The Button!"
        ' 
        ' Page1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblMessage)
        Controls.Add(btnDisplayMessage)
        Name = "Page1"
        Text = "Application Name"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnDisplayMessage As Button
    Friend WithEvents lblMessage As Label

End Class
