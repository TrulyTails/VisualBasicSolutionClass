<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblMainText = New Label()
        btn_first = New Button()
        btn_second = New Button()
        btn_third = New Button()
        btnExt = New Button()
        SuspendLayout()
        ' 
        ' lblMainText
        ' 
        lblMainText.BorderStyle = BorderStyle.FixedSingle
        lblMainText.Font = New Font("Arial", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMainText.Location = New Point(277, 106)
        lblMainText.Name = "lblMainText"
        lblMainText.Size = New Size(275, 40)
        lblMainText.TabIndex = 0
        lblMainText.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btn_first
        ' 
        btn_first.Location = New Point(181, 229)
        btn_first.Name = "btn_first"
        btn_first.Size = New Size(123, 29)
        btn_first.TabIndex = 1
        btn_first.Text = "First Button"
        btn_first.UseVisualStyleBackColor = True
        ' 
        ' btn_second
        ' 
        btn_second.Location = New Point(345, 229)
        btn_second.Name = "btn_second"
        btn_second.Size = New Size(123, 29)
        btn_second.TabIndex = 2
        btn_second.Text = "Second Button"
        btn_second.UseVisualStyleBackColor = True
        ' 
        ' btn_third
        ' 
        btn_third.Location = New Point(504, 229)
        btn_third.Name = "btn_third"
        btn_third.Size = New Size(123, 29)
        btn_third.TabIndex = 3
        btn_third.Text = "Third Button"
        btn_third.UseVisualStyleBackColor = True
        ' 
        ' btnExt
        ' 
        btnExt.Location = New Point(345, 309)
        btnExt.Name = "btnExt"
        btnExt.Size = New Size(123, 29)
        btnExt.TabIndex = 4
        btnExt.Text = "Exit"
        btnExt.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnExt)
        Controls.Add(btn_third)
        Controls.Add(btn_second)
        Controls.Add(btn_first)
        Controls.Add(lblMainText)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblMainText As Label
    Friend WithEvents btn_first As Button
    Friend WithEvents btn_second As Button
    Friend WithEvents btn_third As Button
    Friend WithEvents btnExt As Button

End Class
