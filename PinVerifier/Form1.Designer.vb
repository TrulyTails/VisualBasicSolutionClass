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
        txtDigi1 = New TextBox()
        txtDigi2 = New TextBox()
        txtDigi3 = New TextBox()
        txtDigi4 = New TextBox()
        txtDigi5 = New TextBox()
        txtDigi6 = New TextBox()
        txtDigi7 = New TextBox()
        GroupBox1 = New GroupBox()
        btnVerify = New Button()
        btnClear = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' txtDigi1
        ' 
        txtDigi1.Location = New Point(85, 62)
        txtDigi1.Name = "txtDigi1"
        txtDigi1.Size = New Size(38, 27)
        txtDigi1.TabIndex = 0
        ' 
        ' txtDigi2
        ' 
        txtDigi2.Location = New Point(129, 62)
        txtDigi2.Name = "txtDigi2"
        txtDigi2.Size = New Size(38, 27)
        txtDigi2.TabIndex = 1
        ' 
        ' txtDigi3
        ' 
        txtDigi3.Location = New Point(173, 62)
        txtDigi3.Name = "txtDigi3"
        txtDigi3.Size = New Size(38, 27)
        txtDigi3.TabIndex = 2
        ' 
        ' txtDigi4
        ' 
        txtDigi4.Location = New Point(217, 62)
        txtDigi4.Name = "txtDigi4"
        txtDigi4.Size = New Size(38, 27)
        txtDigi4.TabIndex = 3
        ' 
        ' txtDigi5
        ' 
        txtDigi5.Location = New Point(261, 62)
        txtDigi5.Name = "txtDigi5"
        txtDigi5.Size = New Size(38, 27)
        txtDigi5.TabIndex = 4
        ' 
        ' txtDigi6
        ' 
        txtDigi6.Location = New Point(304, 62)
        txtDigi6.Name = "txtDigi6"
        txtDigi6.Size = New Size(38, 27)
        txtDigi6.TabIndex = 5
        ' 
        ' txtDigi7
        ' 
        txtDigi7.Location = New Point(348, 62)
        txtDigi7.Name = "txtDigi7"
        txtDigi7.Size = New Size(38, 27)
        txtDigi7.TabIndex = 6
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Location = New Point(55, 35)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(353, 72)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        GroupBox1.Text = "Enter The Pin"
        ' 
        ' btnVerify
        ' 
        btnVerify.Location = New Point(55, 137)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(94, 36)
        btnVerify.TabIndex = 8
        btnVerify.Text = "Verify"
        btnVerify.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(182, 137)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 36)
        btnClear.TabIndex = 9
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(314, 137)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 36)
        btnExit.TabIndex = 10
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(488, 214)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnVerify)
        Controls.Add(txtDigi7)
        Controls.Add(txtDigi6)
        Controls.Add(txtDigi5)
        Controls.Add(txtDigi4)
        Controls.Add(txtDigi3)
        Controls.Add(txtDigi2)
        Controls.Add(txtDigi1)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "PIN Verifier"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDigi1 As TextBox
    Friend WithEvents txtDigi2 As TextBox
    Friend WithEvents txtDigi3 As TextBox
    Friend WithEvents txtDigi4 As TextBox
    Friend WithEvents txtDigi5 As TextBox
    Friend WithEvents txtDigi6 As TextBox
    Friend WithEvents txtDigi7 As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnVerify As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

End Class
