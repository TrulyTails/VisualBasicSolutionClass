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
        lblPrompt = New Label()
        btnCalc = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' lblPrompt
        ' 
        lblPrompt.BorderStyle = BorderStyle.FixedSingle
        lblPrompt.Location = New Point(167, 157)
        lblPrompt.Name = "lblPrompt"
        lblPrompt.Size = New Size(453, 56)
        lblPrompt.TabIndex = 0
        lblPrompt.Text = "This program will display  the sum  of integers starting from 1 to a maximum value of your choice."
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(212, 256)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(122, 42)
        btnCalc.TabIndex = 1
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(412, 256)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(122, 42)
        btnExit.TabIndex = 2
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnExit)
        Controls.Add(btnCalc)
        Controls.Add(lblPrompt)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblPrompt As Label
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnExit As Button

End Class
