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
        lblMathProblem = New Label()
        btnExit = New Button()
        btnAnswer = New Button()
        SuspendLayout()
        ' 
        ' lblMathProblem
        ' 
        lblMathProblem.AutoSize = True
        lblMathProblem.Font = New Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMathProblem.Location = New Point(370, 124)
        lblMathProblem.Name = "lblMathProblem"
        lblMathProblem.Size = New Size(96, 24)
        lblMathProblem.TabIndex = 0
        lblMathProblem.Text = "18 + 64 = ?"
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(360, 298)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 1
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnAnswer
        ' 
        btnAnswer.Location = New Point(360, 228)
        btnAnswer.Name = "btnAnswer"
        btnAnswer.Size = New Size(106, 29)
        btnAnswer.TabIndex = 2
        btnAnswer.Text = "Show Answer"
        btnAnswer.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnAnswer)
        Controls.Add(btnExit)
        Controls.Add(lblMathProblem)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblMathProblem As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnAnswer As Button

End Class
