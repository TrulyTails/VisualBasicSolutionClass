<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Family
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        grpModels = New GroupBox()
        rad200 = New RadioButton()
        rad110 = New RadioButton()
        rad100 = New RadioButton()
        grpPackages = New GroupBox()
        radUnlimited = New RadioButton()
        rad1500 = New RadioButton()
        rad800 = New RadioButton()
        grpNotif = New GroupBox()
        chkText = New CheckBox()
        chkEmail = New CheckBox()
        grpTotals = New GroupBox()
        lblTotalMonthOUTPUT = New Label()
        lblPackageChargeOUTPUT = New Label()
        lblTaxOUTPUT = New Label()
        lblPhoneTotalOUTPUT = New Label()
        lblOptionsOUTPUT = New Label()
        lblPhoneSubOUTPUT = New Label()
        lblTotalMonthly = New Label()
        lblPackagePrompt = New Label()
        lblOptions = New Label()
        lblPhoneTotalPrompt = New Label()
        lblTax = New Label()
        lblPhoneSubTotalPrompt = New Label()
        btnClose = New Button()
        lblNumberPrompt = New Label()
        txtPhoneCount = New TextBox()
        btnCalculate = New Button()
        grpModels.SuspendLayout()
        grpPackages.SuspendLayout()
        grpNotif.SuspendLayout()
        grpTotals.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpModels
        ' 
        grpModels.Controls.Add(rad200)
        grpModels.Controls.Add(rad110)
        grpModels.Controls.Add(rad100)
        grpModels.Location = New Point(62, 61)
        grpModels.Name = "grpModels"
        grpModels.Size = New Size(237, 145)
        grpModels.TabIndex = 0
        grpModels.TabStop = False
        grpModels.Text = "Select a phone"
        ' 
        ' rad200
        ' 
        rad200.AutoSize = True
        rad200.Location = New Point(31, 108)
        rad200.Name = "rad200"
        rad200.Size = New Size(101, 24)
        rad200.TabIndex = 2
        rad200.TabStop = True
        rad200.Text = "Model 200"
        rad200.UseVisualStyleBackColor = True
        ' 
        ' rad110
        ' 
        rad110.AutoSize = True
        rad110.Location = New Point(31, 74)
        rad110.Name = "rad110"
        rad110.Size = New Size(101, 24)
        rad110.TabIndex = 1
        rad110.TabStop = True
        rad110.Text = "Model 110"
        rad110.UseVisualStyleBackColor = True
        ' 
        ' rad100
        ' 
        rad100.AutoSize = True
        rad100.Location = New Point(31, 37)
        rad100.Name = "rad100"
        rad100.Size = New Size(101, 24)
        rad100.TabIndex = 0
        rad100.TabStop = True
        rad100.Text = "Model 100"
        rad100.UseVisualStyleBackColor = True
        ' 
        ' grpPackages
        ' 
        grpPackages.Controls.Add(radUnlimited)
        grpPackages.Controls.Add(rad1500)
        grpPackages.Controls.Add(rad800)
        grpPackages.Location = New Point(374, 24)
        grpPackages.Name = "grpPackages"
        grpPackages.Size = New Size(298, 145)
        grpPackages.TabIndex = 1
        grpPackages.TabStop = False
        grpPackages.Text = "Select a Package"
        ' 
        ' radUnlimited
        ' 
        radUnlimited.AutoSize = True
        radUnlimited.Location = New Point(37, 108)
        radUnlimited.Name = "radUnlimited"
        radUnlimited.Size = New Size(226, 24)
        radUnlimited.TabIndex = 2
        radUnlimited.TabStop = True
        radUnlimited.Text = "Unlimited minutes per-month"
        radUnlimited.UseVisualStyleBackColor = True
        ' 
        ' rad1500
        ' 
        rad1500.AutoSize = True
        rad1500.Location = New Point(37, 74)
        rad1500.Name = "rad1500"
        rad1500.Size = New Size(193, 24)
        rad1500.TabIndex = 1
        rad1500.TabStop = True
        rad1500.Text = "1500 Minutes per-month"
        rad1500.UseVisualStyleBackColor = True
        ' 
        ' rad800
        ' 
        rad800.AutoSize = True
        rad800.Location = New Point(37, 37)
        rad800.Name = "rad800"
        rad800.Size = New Size(185, 24)
        rad800.TabIndex = 0
        rad800.TabStop = True
        rad800.Text = "800 Minutes per-month"
        rad800.UseVisualStyleBackColor = True
        ' 
        ' grpNotif
        ' 
        grpNotif.Controls.Add(chkText)
        grpNotif.Controls.Add(chkEmail)
        grpNotif.Location = New Point(62, 212)
        grpNotif.Name = "grpNotif"
        grpNotif.Size = New Size(237, 115)
        grpNotif.TabIndex = 2
        grpNotif.TabStop = False
        grpNotif.Text = "Select Options"
        ' 
        ' chkText
        ' 
        chkText.AutoSize = True
        chkText.Location = New Point(33, 56)
        chkText.Name = "chkText"
        chkText.Size = New Size(120, 24)
        chkText.TabIndex = 1
        chkText.Text = "Text Message"
        chkText.UseVisualStyleBackColor = True
        ' 
        ' chkEmail
        ' 
        chkEmail.AutoSize = True
        chkEmail.Location = New Point(33, 26)
        chkEmail.Name = "chkEmail"
        chkEmail.Size = New Size(68, 24)
        chkEmail.TabIndex = 0
        chkEmail.Text = "Email"
        chkEmail.UseVisualStyleBackColor = True
        ' 
        ' grpTotals
        ' 
        grpTotals.Controls.Add(lblTotalMonthOUTPUT)
        grpTotals.Controls.Add(lblPackageChargeOUTPUT)
        grpTotals.Controls.Add(lblTaxOUTPUT)
        grpTotals.Controls.Add(lblPhoneTotalOUTPUT)
        grpTotals.Controls.Add(lblOptionsOUTPUT)
        grpTotals.Controls.Add(lblPhoneSubOUTPUT)
        grpTotals.Controls.Add(lblTotalMonthly)
        grpTotals.Controls.Add(lblPackagePrompt)
        grpTotals.Controls.Add(lblOptions)
        grpTotals.Controls.Add(lblPhoneTotalPrompt)
        grpTotals.Controls.Add(lblTax)
        grpTotals.Controls.Add(lblPhoneSubTotalPrompt)
        grpTotals.Location = New Point(374, 176)
        grpTotals.Name = "grpTotals"
        grpTotals.Size = New Size(298, 260)
        grpTotals.TabIndex = 3
        grpTotals.TabStop = False
        grpTotals.Text = "Totals"
        ' 
        ' lblTotalMonthOUTPUT
        ' 
        lblTotalMonthOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTotalMonthOUTPUT.Location = New Point(182, 203)
        lblTotalMonthOUTPUT.Name = "lblTotalMonthOUTPUT"
        lblTotalMonthOUTPUT.Size = New Size(81, 25)
        lblTotalMonthOUTPUT.TabIndex = 23
        lblTotalMonthOUTPUT.Text = "OUTPUT"
        lblTotalMonthOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblPackageChargeOUTPUT
        ' 
        lblPackageChargeOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblPackageChargeOUTPUT.Location = New Point(182, 171)
        lblPackageChargeOUTPUT.Name = "lblPackageChargeOUTPUT"
        lblPackageChargeOUTPUT.Size = New Size(81, 25)
        lblPackageChargeOUTPUT.TabIndex = 22
        lblPackageChargeOUTPUT.Text = "OUTPUT"
        lblPackageChargeOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblTaxOUTPUT
        ' 
        lblTaxOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTaxOUTPUT.Location = New Point(182, 74)
        lblTaxOUTPUT.Name = "lblTaxOUTPUT"
        lblTaxOUTPUT.Size = New Size(81, 25)
        lblTaxOUTPUT.TabIndex = 21
        lblTaxOUTPUT.Text = "OUTPUT"
        lblTaxOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblPhoneTotalOUTPUT
        ' 
        lblPhoneTotalOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblPhoneTotalOUTPUT.Location = New Point(182, 107)
        lblPhoneTotalOUTPUT.Name = "lblPhoneTotalOUTPUT"
        lblPhoneTotalOUTPUT.Size = New Size(81, 25)
        lblPhoneTotalOUTPUT.TabIndex = 20
        lblPhoneTotalOUTPUT.Text = "OUTPUT"
        lblPhoneTotalOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblOptionsOUTPUT
        ' 
        lblOptionsOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblOptionsOUTPUT.Location = New Point(182, 139)
        lblOptionsOUTPUT.Name = "lblOptionsOUTPUT"
        lblOptionsOUTPUT.Size = New Size(81, 25)
        lblOptionsOUTPUT.TabIndex = 19
        lblOptionsOUTPUT.Text = "OUTPUT"
        lblOptionsOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblPhoneSubOUTPUT
        ' 
        lblPhoneSubOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblPhoneSubOUTPUT.Location = New Point(182, 42)
        lblPhoneSubOUTPUT.Name = "lblPhoneSubOUTPUT"
        lblPhoneSubOUTPUT.Size = New Size(81, 25)
        lblPhoneSubOUTPUT.TabIndex = 18
        lblPhoneSubOUTPUT.Text = "OUTPUT"
        lblPhoneSubOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' lblTotalMonthly
        ' 
        lblTotalMonthly.AutoSize = True
        lblTotalMonthly.Location = New Point(12, 203)
        lblTotalMonthly.Name = "lblTotalMonthly"
        lblTotalMonthly.Size = New Size(154, 20)
        lblTotalMonthly.TabIndex = 17
        lblTotalMonthly.Text = "Total Monthly Charge:"
        ' 
        ' lblPackagePrompt
        ' 
        lblPackagePrompt.AutoSize = True
        lblPackagePrompt.Location = New Point(49, 171)
        lblPackagePrompt.Name = "lblPackagePrompt"
        lblPackagePrompt.Size = New Size(117, 20)
        lblPackagePrompt.TabIndex = 16
        lblPackagePrompt.Text = "Package Charge:"
        ' 
        ' lblOptions
        ' 
        lblOptions.AutoSize = True
        lblOptions.Location = New Point(102, 140)
        lblOptions.Name = "lblOptions"
        lblOptions.Size = New Size(64, 20)
        lblOptions.TabIndex = 15
        lblOptions.Text = "Options:"
        ' 
        ' lblPhoneTotalPrompt
        ' 
        lblPhoneTotalPrompt.AutoSize = True
        lblPhoneTotalPrompt.Location = New Point(76, 108)
        lblPhoneTotalPrompt.Name = "lblPhoneTotalPrompt"
        lblPhoneTotalPrompt.Size = New Size(90, 20)
        lblPhoneTotalPrompt.TabIndex = 14
        lblPhoneTotalPrompt.Text = "Phone Total:"
        ' 
        ' lblTax
        ' 
        lblTax.AutoSize = True
        lblTax.Location = New Point(133, 74)
        lblTax.Name = "lblTax"
        lblTax.Size = New Size(33, 20)
        lblTax.TabIndex = 13
        lblTax.Text = "Tax:"
        ' 
        ' lblPhoneSubTotalPrompt
        ' 
        lblPhoneSubTotalPrompt.AutoSize = True
        lblPhoneSubTotalPrompt.Location = New Point(53, 42)
        lblPhoneSubTotalPrompt.Name = "lblPhoneSubTotalPrompt"
        lblPhoneSubTotalPrompt.Size = New Size(112, 20)
        lblPhoneSubTotalPrompt.TabIndex = 12
        lblPhoneSubTotalPrompt.Text = "Per-Phone Cost:"
        ' 
        ' btnClose
        ' 
        btnClose.Location = New Point(115, 405)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(145, 57)
        btnClose.TabIndex = 8
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = True
        ' 
        ' lblNumberPrompt
        ' 
        lblNumberPrompt.AutoSize = True
        lblNumberPrompt.Location = New Point(62, 24)
        lblNumberPrompt.Name = "lblNumberPrompt"
        lblNumberPrompt.Size = New Size(135, 20)
        lblNumberPrompt.TabIndex = 9
        lblNumberPrompt.Text = "Number of Phones:"
        ' 
        ' txtPhoneCount
        ' 
        txtPhoneCount.Location = New Point(203, 21)
        txtPhoneCount.Name = "txtPhoneCount"
        txtPhoneCount.Size = New Size(96, 27)
        txtPhoneCount.TabIndex = 10
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(115, 342)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(145, 57)
        btnCalculate.TabIndex = 11
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' Family
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(740, 530)
        Controls.Add(btnCalculate)
        Controls.Add(txtPhoneCount)
        Controls.Add(lblNumberPrompt)
        Controls.Add(btnClose)
        Controls.Add(grpTotals)
        Controls.Add(grpNotif)
        Controls.Add(grpPackages)
        Controls.Add(grpModels)
        Name = "Family"
        Text = "Family"
        grpModels.ResumeLayout(False)
        grpModels.PerformLayout()
        grpPackages.ResumeLayout(False)
        grpPackages.PerformLayout()
        grpNotif.ResumeLayout(False)
        grpNotif.PerformLayout()
        grpTotals.ResumeLayout(False)
        grpTotals.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpModels As GroupBox
    Friend WithEvents rad200 As RadioButton
    Friend WithEvents rad110 As RadioButton
    Friend WithEvents rad100 As RadioButton
    Friend WithEvents grpPackages As GroupBox
    Friend WithEvents radUnlimited As RadioButton
    Friend WithEvents rad1500 As RadioButton
    Friend WithEvents rad800 As RadioButton
    Friend WithEvents grpNotif As GroupBox
    Friend WithEvents chkText As CheckBox
    Friend WithEvents chkEmail As CheckBox
    Friend WithEvents grpTotals As GroupBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnCalc2 As Button
    Friend WithEvents lblNumberPrompt As Label
    Friend WithEvents txtPhoneCount As TextBox
    Friend WithEvents lblTotalMonthly As Label
    Friend WithEvents lblPackagePrompt As Label
    Friend WithEvents lblOptions As Label
    Friend WithEvents lblPhoneTotalPrompt As Label
    Friend WithEvents lblTax As Label
    Friend WithEvents lblPhoneSubTotalPrompt As Label
    Friend WithEvents btnCalculate As Button
    Friend WithEvents lblTotalMonthOUTPUT As Label
    Friend WithEvents lblPackageChargeOUTPUT As Label
    Friend WithEvents lblTaxOUTPUT As Label
    Friend WithEvents lblPhoneTotalOUTPUT As Label
    Friend WithEvents lblOptionsOUTPUT As Label
    Friend WithEvents lblPhoneSubOUTPUT As Label

End Class
