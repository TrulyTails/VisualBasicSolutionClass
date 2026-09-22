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
        txtW1 = New TextBox()
        txtW2 = New TextBox()
        txtW3 = New TextBox()
        txtW4 = New TextBox()
        txtW5 = New TextBox()
        lblWeek1 = New Label()
        lblWeek2 = New Label()
        lblWeek3 = New Label()
        lblWeek4 = New Label()
        lblWeek5 = New Label()
        lblAverage = New Label()
        lblOutput = New Label()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        lblErr = New Label()
        SuspendLayout()
        ' 
        ' txtW1
        ' 
        txtW1.Location = New Point(332, 47)
        txtW1.Name = "txtW1"
        txtW1.Size = New Size(125, 27)
        txtW1.TabIndex = 0
        ' 
        ' txtW2
        ' 
        txtW2.Location = New Point(332, 90)
        txtW2.Name = "txtW2"
        txtW2.Size = New Size(125, 27)
        txtW2.TabIndex = 1
        ' 
        ' txtW3
        ' 
        txtW3.Location = New Point(332, 135)
        txtW3.Name = "txtW3"
        txtW3.Size = New Size(125, 27)
        txtW3.TabIndex = 2
        ' 
        ' txtW4
        ' 
        txtW4.Location = New Point(332, 180)
        txtW4.Name = "txtW4"
        txtW4.Size = New Size(125, 27)
        txtW4.TabIndex = 3
        ' 
        ' txtW5
        ' 
        txtW5.Location = New Point(332, 223)
        txtW5.Name = "txtW5"
        txtW5.Size = New Size(125, 27)
        txtW5.TabIndex = 4
        ' 
        ' lblWeek1
        ' 
        lblWeek1.AutoSize = True
        lblWeek1.Location = New Point(211, 47)
        lblWeek1.Name = "lblWeek1"
        lblWeek1.Size = New Size(69, 20)
        lblWeek1.TabIndex = 5
        lblWeek1.Text = "Week #1:"
        ' 
        ' lblWeek2
        ' 
        lblWeek2.AutoSize = True
        lblWeek2.Location = New Point(211, 90)
        lblWeek2.Name = "lblWeek2"
        lblWeek2.Size = New Size(69, 20)
        lblWeek2.TabIndex = 6
        lblWeek2.Text = "Week #2:"
        ' 
        ' lblWeek3
        ' 
        lblWeek3.AutoSize = True
        lblWeek3.Location = New Point(211, 135)
        lblWeek3.Name = "lblWeek3"
        lblWeek3.Size = New Size(69, 20)
        lblWeek3.TabIndex = 7
        lblWeek3.Text = "Week #3:"
        ' 
        ' lblWeek4
        ' 
        lblWeek4.AutoSize = True
        lblWeek4.Location = New Point(211, 180)
        lblWeek4.Name = "lblWeek4"
        lblWeek4.Size = New Size(69, 20)
        lblWeek4.TabIndex = 8
        lblWeek4.Text = "Week #4:"
        ' 
        ' lblWeek5
        ' 
        lblWeek5.AutoSize = True
        lblWeek5.Location = New Point(211, 223)
        lblWeek5.Name = "lblWeek5"
        lblWeek5.Size = New Size(69, 20)
        lblWeek5.TabIndex = 9
        lblWeek5.Text = "Week #5:"
        ' 
        ' lblAverage
        ' 
        lblAverage.AutoSize = True
        lblAverage.Location = New Point(211, 296)
        lblAverage.Name = "lblAverage"
        lblAverage.Size = New Size(67, 20)
        lblAverage.TabIndex = 10
        lblAverage.Text = "Average:"
        ' 
        ' lblOutput
        ' 
        lblOutput.BorderStyle = BorderStyle.Fixed3D
        lblOutput.Location = New Point(332, 292)
        lblOutput.Name = "lblOutput"
        lblOutput.Size = New Size(125, 24)
        lblOutput.TabIndex = 11
        lblOutput.Text = "Output"
        lblOutput.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(230, 360)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(94, 29)
        btnCalc.TabIndex = 12
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(342, 360)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 13
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(459, 360)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 14
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblErr
        ' 
        lblErr.Font = New Font("Segoe UI", 12F)
        lblErr.ForeColor = Color.Red
        lblErr.Location = New Point(513, 145)
        lblErr.Name = "lblErr"
        lblErr.Size = New Size(246, 45)
        lblErr.TabIndex = 15
        lblErr.Text = "Incorrect Value Provided"
        lblErr.Visible = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblErr)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(lblOutput)
        Controls.Add(lblAverage)
        Controls.Add(lblWeek5)
        Controls.Add(lblWeek4)
        Controls.Add(lblWeek3)
        Controls.Add(lblWeek2)
        Controls.Add(lblWeek1)
        Controls.Add(txtW5)
        Controls.Add(txtW4)
        Controls.Add(txtW3)
        Controls.Add(txtW2)
        Controls.Add(txtW1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtW1 As TextBox
    Friend WithEvents txtW2 As TextBox
    Friend WithEvents txtW3 As TextBox
    Friend WithEvents txtW4 As TextBox
    Friend WithEvents txtW5 As TextBox
    Friend WithEvents lblWeek1 As Label
    Friend WithEvents lblWeek2 As Label
    Friend WithEvents lblWeek3 As Label
    Friend WithEvents lblWeek4 As Label
    Friend WithEvents lblWeek5 As Label
    Friend WithEvents lblAverage As Label
    Friend WithEvents lblOutput As Label
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblErr As Label

End Class
