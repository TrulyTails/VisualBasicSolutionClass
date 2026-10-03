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
        boxOptions = New GroupBox()
        rbtnYearly = New RadioButton()
        rbtnOneTime = New RadioButton()
        boxFeatures = New GroupBox()
        cbCloud = New CheckBox()
        cbTechSupport = New CheckBox()
        cbTraining = New CheckBox()
        lblBox = New Label()
        lblCostSoftwarePrompt = New Label()
        Label1 = New Label()
        lblSoftwareCostOUTPUT = New Label()
        lblCostFeaturesOUTPUT = New Label()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        lblTotalPrompt = New Label()
        lblTotalOUTPUT = New Label()
        boxOptions.SuspendLayout()
        boxFeatures.SuspendLayout()
        SuspendLayout()
        ' 
        ' boxOptions
        ' 
        boxOptions.Controls.Add(rbtnYearly)
        boxOptions.Controls.Add(rbtnOneTime)
        boxOptions.Location = New Point(68, 54)
        boxOptions.Name = "boxOptions"
        boxOptions.Size = New Size(256, 143)
        boxOptions.TabIndex = 0
        boxOptions.TabStop = False
        boxOptions.Text = "Licensing Options"
        ' 
        ' rbtnYearly
        ' 
        rbtnYearly.AutoSize = True
        rbtnYearly.Location = New Point(31, 38)
        rbtnYearly.Name = "rbtnYearly"
        rbtnYearly.Size = New Size(118, 24)
        rbtnYearly.TabIndex = 2
        rbtnYearly.Text = "Yearly license"
        rbtnYearly.UseVisualStyleBackColor = True
        ' 
        ' rbtnOneTime
        ' 
        rbtnOneTime.AutoSize = True
        rbtnOneTime.Location = New Point(31, 82)
        rbtnOneTime.Name = "rbtnOneTime"
        rbtnOneTime.Size = New Size(158, 24)
        rbtnOneTime.TabIndex = 0
        rbtnOneTime.Text = "One-Time Purchase"
        rbtnOneTime.UseVisualStyleBackColor = True
        ' 
        ' boxFeatures
        ' 
        boxFeatures.Controls.Add(cbCloud)
        boxFeatures.Controls.Add(cbTechSupport)
        boxFeatures.Controls.Add(cbTraining)
        boxFeatures.Location = New Point(490, 54)
        boxFeatures.Name = "boxFeatures"
        boxFeatures.Size = New Size(250, 143)
        boxFeatures.TabIndex = 1
        boxFeatures.TabStop = False
        boxFeatures.Text = "Optional Features (Yearly)"
        ' 
        ' cbCloud
        ' 
        cbCloud.AutoSize = True
        cbCloud.Location = New Point(40, 99)
        cbCloud.Name = "cbCloud"
        cbCloud.Size = New Size(122, 24)
        cbCloud.TabIndex = 9
        cbCloud.Text = "Cloud Backup"
        cbCloud.UseVisualStyleBackColor = True
        ' 
        ' cbTechSupport
        ' 
        cbTechSupport.AutoSize = True
        cbTechSupport.Location = New Point(40, 39)
        cbTechSupport.Name = "cbTechSupport"
        cbTechSupport.Size = New Size(170, 24)
        cbTechSupport.TabIndex = 7
        cbTechSupport.Text = "Level-3 Tech Support"
        cbTechSupport.UseVisualStyleBackColor = True
        ' 
        ' cbTraining
        ' 
        cbTraining.AutoSize = True
        cbTraining.Location = New Point(40, 69)
        cbTraining.Name = "cbTraining"
        cbTraining.Size = New Size(136, 24)
        cbTraining.TabIndex = 8
        cbTraining.Text = "On-site Training"
        cbTraining.UseVisualStyleBackColor = True
        ' 
        ' lblBox
        ' 
        lblBox.BorderStyle = BorderStyle.FixedSingle
        lblBox.Location = New Point(226, 239)
        lblBox.Name = "lblBox"
        lblBox.Size = New Size(351, 118)
        lblBox.TabIndex = 2
        ' 
        ' lblCostSoftwarePrompt
        ' 
        lblCostSoftwarePrompt.AutoSize = True
        lblCostSoftwarePrompt.Location = New Point(248, 251)
        lblCostSoftwarePrompt.Name = "lblCostSoftwarePrompt"
        lblCostSoftwarePrompt.Size = New Size(186, 20)
        lblCostSoftwarePrompt.TabIndex = 3
        lblCostSoftwarePrompt.Text = "Cost of software licensing: "
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(254, 282)
        Label1.Name = "Label1"
        Label1.Size = New Size(180, 20)
        Label1.TabIndex = 4
        Label1.Text = "Cost of optional features: "
        ' 
        ' lblSoftwareCostOUTPUT
        ' 
        lblSoftwareCostOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblSoftwareCostOUTPUT.Location = New Point(460, 246)
        lblSoftwareCostOUTPUT.Name = "lblSoftwareCostOUTPUT"
        lblSoftwareCostOUTPUT.Size = New Size(104, 28)
        lblSoftwareCostOUTPUT.TabIndex = 5
        lblSoftwareCostOUTPUT.Text = "OUTPUT"
        ' 
        ' lblCostFeaturesOUTPUT
        ' 
        lblCostFeaturesOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblCostFeaturesOUTPUT.Location = New Point(460, 281)
        lblCostFeaturesOUTPUT.Name = "lblCostFeaturesOUTPUT"
        lblCostFeaturesOUTPUT.Size = New Size(104, 28)
        lblCostFeaturesOUTPUT.TabIndex = 6
        lblCostFeaturesOUTPUT.Text = "OUTPUT"
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(240, 392)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(94, 29)
        btnCalc.TabIndex = 7
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(380, 392)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 8
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(516, 389)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 9
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblTotalPrompt
        ' 
        lblTotalPrompt.AutoSize = True
        lblTotalPrompt.Location = New Point(356, 316)
        lblTotalPrompt.Name = "lblTotalPrompt"
        lblTotalPrompt.Size = New Size(78, 20)
        lblTotalPrompt.TabIndex = 10
        lblTotalPrompt.Text = "Total Cost:"
        ' 
        ' lblTotalOUTPUT
        ' 
        lblTotalOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTotalOUTPUT.Location = New Point(460, 315)
        lblTotalOUTPUT.Name = "lblTotalOUTPUT"
        lblTotalOUTPUT.Size = New Size(104, 28)
        lblTotalOUTPUT.TabIndex = 11
        lblTotalOUTPUT.Text = "OUTPUT"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblTotalOUTPUT)
        Controls.Add(lblTotalPrompt)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(lblCostFeaturesOUTPUT)
        Controls.Add(lblSoftwareCostOUTPUT)
        Controls.Add(Label1)
        Controls.Add(lblCostSoftwarePrompt)
        Controls.Add(lblBox)
        Controls.Add(boxFeatures)
        Controls.Add(boxOptions)
        Name = "Form1"
        Text = "Form1"
        boxOptions.ResumeLayout(False)
        boxOptions.PerformLayout()
        boxFeatures.ResumeLayout(False)
        boxFeatures.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents boxOptions As GroupBox
    Friend WithEvents boxFeatures As GroupBox
    Friend WithEvents rbtnOneTime As RadioButton
    Friend WithEvents rbtnYearly As RadioButton
    Friend WithEvents lblBox As Label
    Friend WithEvents lblCostSoftwarePrompt As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblSoftwareCostOUTPUT As Label
    Friend WithEvents lblCostFeaturesOUTPUT As Label
    Friend WithEvents cbTechSupport As CheckBox
    Friend WithEvents cbTraining As CheckBox
    Friend WithEvents cbCloud As CheckBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblTotalPrompt As Label
    Friend WithEvents lblTotalOUTPUT As Label

End Class
