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
        txtGallonsTotal = New TextBox()
        txtMilesDriven = New TextBox()
        lblPrompt1 = New Label()
        lblPrompt2 = New Label()
        lblOutputPrompt = New Label()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        lblOutput = New Label()
        SuspendLayout()
        ' 
        ' txtGallonsTotal
        ' 
        txtGallonsTotal.Location = New Point(342, 80)
        txtGallonsTotal.Name = "txtGallonsTotal"
        txtGallonsTotal.Size = New Size(125, 27)
        txtGallonsTotal.TabIndex = 0
        ' 
        ' txtMilesDriven
        ' 
        txtMilesDriven.Location = New Point(342, 146)
        txtMilesDriven.Name = "txtMilesDriven"
        txtMilesDriven.Size = New Size(125, 27)
        txtMilesDriven.TabIndex = 1
        ' 
        ' lblPrompt1
        ' 
        lblPrompt1.Location = New Point(191, 80)
        lblPrompt1.Name = "lblPrompt1"
        lblPrompt1.Size = New Size(123, 47)
        lblPrompt1.TabIndex = 2
        lblPrompt1.Text = "Gallons of gas the car can hold."
        ' 
        ' lblPrompt2
        ' 
        lblPrompt2.Location = New Point(191, 146)
        lblPrompt2.Name = "lblPrompt2"
        lblPrompt2.Size = New Size(123, 72)
        lblPrompt2.TabIndex = 3
        lblPrompt2.Text = "Number of miles that can be driven on a full tank."
        ' 
        ' lblOutputPrompt
        ' 
        lblOutputPrompt.AutoSize = True
        lblOutputPrompt.Location = New Point(191, 239)
        lblOutputPrompt.Name = "lblOutputPrompt"
        lblOutputPrompt.Size = New Size(116, 20)
        lblOutputPrompt.TabIndex = 4
        lblOutputPrompt.Text = "Miles per gallon"
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(203, 308)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(111, 48)
        btnCalc.TabIndex = 5
        btnCalc.Text = "Calculate MPG"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(348, 306)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(111, 48)
        btnClear.TabIndex = 6
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(492, 306)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(111, 48)
        btnExit.TabIndex = 7
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblOutput
        ' 
        lblOutput.BorderStyle = BorderStyle.Fixed3D
        lblOutput.Location = New Point(342, 240)
        lblOutput.Name = "lblOutput"
        lblOutput.Size = New Size(125, 34)
        lblOutput.TabIndex = 8
        lblOutput.Text = "output"
        lblOutput.TextAlign = ContentAlignment.TopCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(794, 450)
        Controls.Add(lblOutput)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(lblOutputPrompt)
        Controls.Add(lblPrompt2)
        Controls.Add(lblPrompt1)
        Controls.Add(txtMilesDriven)
        Controls.Add(txtGallonsTotal)
        Name = "Form1"
        Text = "MPG Calc"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtGallonsTotal As TextBox
    Friend WithEvents txtMilesDriven As TextBox
    Friend WithEvents lblPrompt1 As Label
    Friend WithEvents lblPrompt2 As Label
    Friend WithEvents lblOutputPrompt As Label
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblOutput As Label

End Class
