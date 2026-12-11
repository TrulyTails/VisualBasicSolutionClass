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
        lblDaysPrompt = New Label()
        lblMedCostPrompt = New Label()
        lblSurgicalPrompt = New Label()
        lblLabFeesPrompt = New Label()
        lblRehabCostPrompt = New Label()
        lblTotalOUTPUT = New Label()
        txtDays = New TextBox()
        txtMedication = New TextBox()
        txtSurgical = New TextBox()
        txtLabFees = New TextBox()
        txtRehab = New TextBox()
        btnCalc = New Button()
        btnReset = New Button()
        lblExit = New Button()
        lblError = New Label()
        SuspendLayout()
        ' 
        ' lblDaysPrompt
        ' 
        lblDaysPrompt.AutoSize = True
        lblDaysPrompt.Font = New Font("Calibri", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDaysPrompt.Location = New Point(144, 77)
        lblDaysPrompt.Name = "lblDaysPrompt"
        lblDaysPrompt.Size = New Size(208, 24)
        lblDaysPrompt.TabIndex = 0
        lblDaysPrompt.Text = "Number of days stayed:"
        ' 
        ' lblMedCostPrompt
        ' 
        lblMedCostPrompt.AutoSize = True
        lblMedCostPrompt.Font = New Font("Calibri", 12.0F)
        lblMedCostPrompt.Location = New Point(243, 116)
        lblMedCostPrompt.Name = "lblMedCostPrompt"
        lblMedCostPrompt.Size = New Size(109, 24)
        lblMedCostPrompt.TabIndex = 1
        lblMedCostPrompt.Text = "Medication:"
        ' 
        ' lblSurgicalPrompt
        ' 
        lblSurgicalPrompt.AutoSize = True
        lblSurgicalPrompt.Font = New Font("Calibri", 12.0F)
        lblSurgicalPrompt.Location = New Point(273, 160)
        lblSurgicalPrompt.Name = "lblSurgicalPrompt"
        lblSurgicalPrompt.Size = New Size(79, 24)
        lblSurgicalPrompt.TabIndex = 2
        lblSurgicalPrompt.Text = "Surgical:"
        ' 
        ' lblLabFeesPrompt
        ' 
        lblLabFeesPrompt.AutoSize = True
        lblLabFeesPrompt.Font = New Font("Calibri", 12.0F)
        lblLabFeesPrompt.Location = New Point(266, 203)
        lblLabFeesPrompt.Name = "lblLabFeesPrompt"
        lblLabFeesPrompt.Size = New Size(86, 24)
        lblLabFeesPrompt.TabIndex = 3
        lblLabFeesPrompt.Text = "Lab Fees:"
        ' 
        ' lblRehabCostPrompt
        ' 
        lblRehabCostPrompt.AutoSize = True
        lblRehabCostPrompt.Font = New Font("Calibri", 12.0F)
        lblRehabCostPrompt.Location = New Point(213, 243)
        lblRehabCostPrompt.Name = "lblRehabCostPrompt"
        lblRehabCostPrompt.Size = New Size(139, 24)
        lblRehabCostPrompt.TabIndex = 4
        lblRehabCostPrompt.Text = "Physical Rehab:"
        ' 
        ' lblTotalOUTPUT
        ' 
        lblTotalOUTPUT.BorderStyle = BorderStyle.FixedSingle
        lblTotalOUTPUT.Font = New Font("Calibri", 12.0F)
        lblTotalOUTPUT.Location = New Point(266, 284)
        lblTotalOUTPUT.Name = "lblTotalOUTPUT"
        lblTotalOUTPUT.Size = New Size(273, 53)
        lblTotalOUTPUT.TabIndex = 5
        lblTotalOUTPUT.Text = "TOTAL OUTPUT"
        lblTotalOUTPUT.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtDays
        ' 
        txtDays.Location = New Point(358, 77)
        txtDays.Name = "txtDays"
        txtDays.Size = New Size(125, 27)
        txtDays.TabIndex = 6
        ' 
        ' txtMedication
        ' 
        txtMedication.Location = New Point(358, 116)
        txtMedication.Name = "txtMedication"
        txtMedication.Size = New Size(125, 27)
        txtMedication.TabIndex = 7
        ' 
        ' txtSurgical
        ' 
        txtSurgical.Location = New Point(358, 157)
        txtSurgical.Name = "txtSurgical"
        txtSurgical.Size = New Size(125, 27)
        txtSurgical.TabIndex = 8
        ' 
        ' txtLabFees
        ' 
        txtLabFees.Location = New Point(358, 200)
        txtLabFees.Name = "txtLabFees"
        txtLabFees.Size = New Size(125, 27)
        txtLabFees.TabIndex = 9
        ' 
        ' txtRehab
        ' 
        txtRehab.Location = New Point(358, 243)
        txtRehab.Name = "txtRehab"
        txtRehab.Size = New Size(125, 27)
        txtRehab.TabIndex = 10
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(213, 356)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(106, 53)
        btnCalc.TabIndex = 11
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(358, 356)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(106, 53)
        btnReset.TabIndex = 12
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' lblExit
        ' 
        lblExit.Location = New Point(503, 356)
        lblExit.Name = "lblExit"
        lblExit.Size = New Size(106, 53)
        lblExit.TabIndex = 13
        lblExit.Text = "Exit"
        lblExit.UseVisualStyleBackColor = True
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.Font = New Font("Calibri", 12.0F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(535, 160)
        lblError.Name = "lblError"
        lblError.Size = New Size(94, 24)
        lblError.TabIndex = 15
        lblError.Text = "WARNING"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblError)
        Controls.Add(lblExit)
        Controls.Add(btnReset)
        Controls.Add(btnCalc)
        Controls.Add(txtRehab)
        Controls.Add(txtLabFees)
        Controls.Add(txtSurgical)
        Controls.Add(txtMedication)
        Controls.Add(txtDays)
        Controls.Add(lblTotalOUTPUT)
        Controls.Add(lblRehabCostPrompt)
        Controls.Add(lblLabFeesPrompt)
        Controls.Add(lblSurgicalPrompt)
        Controls.Add(lblMedCostPrompt)
        Controls.Add(lblDaysPrompt)
        Name = "Form1"
        Text = "Hospital Charges"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblDaysPrompt As Label
    Friend WithEvents lblMedCostPrompt As Label
    Friend WithEvents lblSurgicalPrompt As Label
    Friend WithEvents lblLabFeesPrompt As Label
    Friend WithEvents lblRehabCostPrompt As Label
    Friend WithEvents lblTotalOUTPUT As Label
    Friend WithEvents txtDays As TextBox
    Friend WithEvents txtMedication As TextBox
    Friend WithEvents txtSurgical As TextBox
    Friend WithEvents txtLabFees As TextBox
    Friend WithEvents txtRehab As TextBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents lblExit As Button
    Friend WithEvents lblError As Label

End Class
