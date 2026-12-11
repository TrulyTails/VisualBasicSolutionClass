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
        MenuStrip1 = New MenuStrip()
        mnuFile = New ToolStripMenuItem()
        SaveToolStripMenuItem = New ToolStripMenuItem()
        OpenToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        mnuReport = New ToolStripMenuItem()
        PrintToolStripMenuItem = New ToolStripMenuItem()
        mnuHelp = New ToolStripMenuItem()
        AboutToolStripMenuItem = New ToolStripMenuItem()
        grpStudentData = New GroupBox()
        lblAverage = New Label()
        lblTests = New Label()
        lblName = New Label()
        txtStudent6T2 = New TextBox()
        txtStudent6T5 = New TextBox()
        txtStudent6T4 = New TextBox()
        txtStudent6T3 = New TextBox()
        txtStudent6T1 = New TextBox()
        txtStudent5T2 = New TextBox()
        txtStudent5T5 = New TextBox()
        txtStudent5T4 = New TextBox()
        txtStudent5T3 = New TextBox()
        txtStudent5T1 = New TextBox()
        txtStudent4T2 = New TextBox()
        txtStudent4T5 = New TextBox()
        txtStudent4T4 = New TextBox()
        txtStudent4T3 = New TextBox()
        txtStudent4T1 = New TextBox()
        txtStudent3T2 = New TextBox()
        txtStudent3T5 = New TextBox()
        txtStudent3T4 = New TextBox()
        txtStudent3T3 = New TextBox()
        txtStudent3T1 = New TextBox()
        txtStudent2T2 = New TextBox()
        txtStudent2T5 = New TextBox()
        txtStudent2T4 = New TextBox()
        txtStudent2T3 = New TextBox()
        txtStudent2T1 = New TextBox()
        txtStudent1T2 = New TextBox()
        txtStudent1T5 = New TextBox()
        txtStudent1T4 = New TextBox()
        txtStudent1T3 = New TextBox()
        txtStudent6 = New TextBox()
        txtStudent5 = New TextBox()
        txtStudent4 = New TextBox()
        txtStudent3 = New TextBox()
        txtStudent1T1 = New TextBox()
        txtStudent2 = New TextBox()
        txtStudent1 = New TextBox()
        lblStudent6avgOUTPUT = New Label()
        lblStudent5avgOUTPUT = New Label()
        lblStudent4avgOUTPUT = New Label()
        lblStudent3avgOUTPUT = New Label()
        lblStudent2avgOUTPUT = New Label()
        lblStudent1avgOUTPUT = New Label()
        btnCalculateAverages = New Button()
        pdPrint = New Printing.PrintDocument()
        MenuStrip1.SuspendLayout()
        grpStudentData.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {mnuFile, mnuReport, mnuHelp})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(697, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' mnuFile
        ' 
        mnuFile.DropDownItems.AddRange(New ToolStripItem() {SaveToolStripMenuItem, OpenToolStripMenuItem, ExitToolStripMenuItem})
        mnuFile.Name = "mnuFile"
        mnuFile.Size = New Size(46, 24)
        mnuFile.Text = "&File"
        ' 
        ' SaveToolStripMenuItem
        ' 
        SaveToolStripMenuItem.Name = "SaveToolStripMenuItem"
        SaveToolStripMenuItem.Size = New Size(128, 26)
        SaveToolStripMenuItem.Text = "Save"
        ' 
        ' OpenToolStripMenuItem
        ' 
        OpenToolStripMenuItem.Name = "OpenToolStripMenuItem"
        OpenToolStripMenuItem.Size = New Size(128, 26)
        OpenToolStripMenuItem.Text = "Open"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(128, 26)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' mnuReport
        ' 
        mnuReport.DropDownItems.AddRange(New ToolStripItem() {PrintToolStripMenuItem})
        mnuReport.Name = "mnuReport"
        mnuReport.Size = New Size(68, 24)
        mnuReport.Text = "&Report"
        ' 
        ' PrintToolStripMenuItem
        ' 
        PrintToolStripMenuItem.Name = "PrintToolStripMenuItem"
        PrintToolStripMenuItem.Size = New Size(122, 26)
        PrintToolStripMenuItem.Text = "Print"
        ' 
        ' mnuHelp
        ' 
        mnuHelp.DropDownItems.AddRange(New ToolStripItem() {AboutToolStripMenuItem})
        mnuHelp.Name = "mnuHelp"
        mnuHelp.Size = New Size(55, 24)
        mnuHelp.Text = "&Help"
        ' 
        ' AboutToolStripMenuItem
        ' 
        AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        AboutToolStripMenuItem.Size = New Size(133, 26)
        AboutToolStripMenuItem.Text = "About"
        ' 
        ' grpStudentData
        ' 
        grpStudentData.Controls.Add(lblAverage)
        grpStudentData.Controls.Add(lblTests)
        grpStudentData.Controls.Add(lblName)
        grpStudentData.Controls.Add(txtStudent6T2)
        grpStudentData.Controls.Add(txtStudent6T5)
        grpStudentData.Controls.Add(txtStudent6T4)
        grpStudentData.Controls.Add(txtStudent6T3)
        grpStudentData.Controls.Add(txtStudent6T1)
        grpStudentData.Controls.Add(txtStudent5T2)
        grpStudentData.Controls.Add(txtStudent5T5)
        grpStudentData.Controls.Add(txtStudent5T4)
        grpStudentData.Controls.Add(txtStudent5T3)
        grpStudentData.Controls.Add(txtStudent5T1)
        grpStudentData.Controls.Add(txtStudent4T2)
        grpStudentData.Controls.Add(txtStudent4T5)
        grpStudentData.Controls.Add(txtStudent4T4)
        grpStudentData.Controls.Add(txtStudent4T3)
        grpStudentData.Controls.Add(txtStudent4T1)
        grpStudentData.Controls.Add(txtStudent3T2)
        grpStudentData.Controls.Add(txtStudent3T5)
        grpStudentData.Controls.Add(txtStudent3T4)
        grpStudentData.Controls.Add(txtStudent3T3)
        grpStudentData.Controls.Add(txtStudent3T1)
        grpStudentData.Controls.Add(txtStudent2T2)
        grpStudentData.Controls.Add(txtStudent2T5)
        grpStudentData.Controls.Add(txtStudent2T4)
        grpStudentData.Controls.Add(txtStudent2T3)
        grpStudentData.Controls.Add(txtStudent2T1)
        grpStudentData.Controls.Add(txtStudent1T2)
        grpStudentData.Controls.Add(txtStudent1T5)
        grpStudentData.Controls.Add(txtStudent1T4)
        grpStudentData.Controls.Add(txtStudent1T3)
        grpStudentData.Controls.Add(txtStudent6)
        grpStudentData.Controls.Add(txtStudent5)
        grpStudentData.Controls.Add(txtStudent4)
        grpStudentData.Controls.Add(txtStudent3)
        grpStudentData.Controls.Add(txtStudent1T1)
        grpStudentData.Controls.Add(txtStudent2)
        grpStudentData.Controls.Add(txtStudent1)
        grpStudentData.Controls.Add(lblStudent6avgOUTPUT)
        grpStudentData.Controls.Add(lblStudent5avgOUTPUT)
        grpStudentData.Controls.Add(lblStudent4avgOUTPUT)
        grpStudentData.Controls.Add(lblStudent3avgOUTPUT)
        grpStudentData.Controls.Add(lblStudent2avgOUTPUT)
        grpStudentData.Controls.Add(lblStudent1avgOUTPUT)
        grpStudentData.Location = New Point(63, 54)
        grpStudentData.Name = "grpStudentData"
        grpStudentData.Size = New Size(596, 339)
        grpStudentData.TabIndex = 1
        grpStudentData.TabStop = False
        grpStudentData.Text = "Student Data"
        ' 
        ' lblAverage
        ' 
        lblAverage.AutoSize = True
        lblAverage.Location = New Point(486, 31)
        lblAverage.Name = "lblAverage"
        lblAverage.Size = New Size(64, 20)
        lblAverage.TabIndex = 43
        lblAverage.Text = "Average"
        ' 
        ' lblTests
        ' 
        lblTests.AutoSize = True
        lblTests.Location = New Point(287, 31)
        lblTests.Name = "lblTests"
        lblTests.Size = New Size(82, 20)
        lblTests.TabIndex = 42
        lblTests.Text = "Test Scores"
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(54, 31)
        lblName.Name = "lblName"
        lblName.Size = New Size(49, 20)
        lblName.TabIndex = 41
        lblName.Text = "Name"
        ' 
        ' txtStudent6T2
        ' 
        txtStudent6T2.Location = New Point(244, 302)
        txtStudent6T2.Name = "txtStudent6T2"
        txtStudent6T2.Size = New Size(36, 27)
        txtStudent6T2.TabIndex = 38
        ' 
        ' txtStudent6T5
        ' 
        txtStudent6T5.Location = New Point(420, 302)
        txtStudent6T5.Name = "txtStudent6T5"
        txtStudent6T5.Size = New Size(36, 27)
        txtStudent6T5.TabIndex = 41
        ' 
        ' txtStudent6T4
        ' 
        txtStudent6T4.Location = New Point(362, 302)
        txtStudent6T4.Name = "txtStudent6T4"
        txtStudent6T4.Size = New Size(36, 27)
        txtStudent6T4.TabIndex = 40
        ' 
        ' txtStudent6T3
        ' 
        txtStudent6T3.Location = New Point(304, 302)
        txtStudent6T3.Name = "txtStudent6T3"
        txtStudent6T3.Size = New Size(36, 27)
        txtStudent6T3.TabIndex = 39
        ' 
        ' txtStudent6T1
        ' 
        txtStudent6T1.Location = New Point(184, 302)
        txtStudent6T1.Name = "txtStudent6T1"
        txtStudent6T1.Size = New Size(36, 27)
        txtStudent6T1.TabIndex = 37
        ' 
        ' txtStudent5T2
        ' 
        txtStudent5T2.Location = New Point(244, 255)
        txtStudent5T2.Name = "txtStudent5T2"
        txtStudent5T2.Size = New Size(36, 27)
        txtStudent5T2.TabIndex = 32
        ' 
        ' txtStudent5T5
        ' 
        txtStudent5T5.Location = New Point(420, 255)
        txtStudent5T5.Name = "txtStudent5T5"
        txtStudent5T5.Size = New Size(36, 27)
        txtStudent5T5.TabIndex = 35
        ' 
        ' txtStudent5T4
        ' 
        txtStudent5T4.Location = New Point(362, 255)
        txtStudent5T4.Name = "txtStudent5T4"
        txtStudent5T4.Size = New Size(36, 27)
        txtStudent5T4.TabIndex = 34
        ' 
        ' txtStudent5T3
        ' 
        txtStudent5T3.Location = New Point(304, 255)
        txtStudent5T3.Name = "txtStudent5T3"
        txtStudent5T3.Size = New Size(36, 27)
        txtStudent5T3.TabIndex = 33
        ' 
        ' txtStudent5T1
        ' 
        txtStudent5T1.Location = New Point(184, 255)
        txtStudent5T1.Name = "txtStudent5T1"
        txtStudent5T1.Size = New Size(36, 27)
        txtStudent5T1.TabIndex = 31
        ' 
        ' txtStudent4T2
        ' 
        txtStudent4T2.Location = New Point(244, 206)
        txtStudent4T2.Name = "txtStudent4T2"
        txtStudent4T2.Size = New Size(36, 27)
        txtStudent4T2.TabIndex = 26
        ' 
        ' txtStudent4T5
        ' 
        txtStudent4T5.Location = New Point(420, 206)
        txtStudent4T5.Name = "txtStudent4T5"
        txtStudent4T5.Size = New Size(36, 27)
        txtStudent4T5.TabIndex = 29
        ' 
        ' txtStudent4T4
        ' 
        txtStudent4T4.Location = New Point(362, 206)
        txtStudent4T4.Name = "txtStudent4T4"
        txtStudent4T4.Size = New Size(36, 27)
        txtStudent4T4.TabIndex = 28
        ' 
        ' txtStudent4T3
        ' 
        txtStudent4T3.Location = New Point(304, 206)
        txtStudent4T3.Name = "txtStudent4T3"
        txtStudent4T3.Size = New Size(36, 27)
        txtStudent4T3.TabIndex = 27
        ' 
        ' txtStudent4T1
        ' 
        txtStudent4T1.Location = New Point(184, 206)
        txtStudent4T1.Name = "txtStudent4T1"
        txtStudent4T1.Size = New Size(36, 27)
        txtStudent4T1.TabIndex = 25
        ' 
        ' txtStudent3T2
        ' 
        txtStudent3T2.Location = New Point(244, 162)
        txtStudent3T2.Name = "txtStudent3T2"
        txtStudent3T2.Size = New Size(36, 27)
        txtStudent3T2.TabIndex = 20
        ' 
        ' txtStudent3T5
        ' 
        txtStudent3T5.Location = New Point(420, 162)
        txtStudent3T5.Name = "txtStudent3T5"
        txtStudent3T5.Size = New Size(36, 27)
        txtStudent3T5.TabIndex = 23
        ' 
        ' txtStudent3T4
        ' 
        txtStudent3T4.Location = New Point(362, 162)
        txtStudent3T4.Name = "txtStudent3T4"
        txtStudent3T4.Size = New Size(36, 27)
        txtStudent3T4.TabIndex = 22
        ' 
        ' txtStudent3T3
        ' 
        txtStudent3T3.Location = New Point(304, 162)
        txtStudent3T3.Name = "txtStudent3T3"
        txtStudent3T3.Size = New Size(36, 27)
        txtStudent3T3.TabIndex = 21
        ' 
        ' txtStudent3T1
        ' 
        txtStudent3T1.Location = New Point(184, 162)
        txtStudent3T1.Name = "txtStudent3T1"
        txtStudent3T1.Size = New Size(36, 27)
        txtStudent3T1.TabIndex = 19
        ' 
        ' txtStudent2T2
        ' 
        txtStudent2T2.Location = New Point(244, 110)
        txtStudent2T2.Name = "txtStudent2T2"
        txtStudent2T2.Size = New Size(36, 27)
        txtStudent2T2.TabIndex = 14
        ' 
        ' txtStudent2T5
        ' 
        txtStudent2T5.Location = New Point(420, 110)
        txtStudent2T5.Name = "txtStudent2T5"
        txtStudent2T5.Size = New Size(36, 27)
        txtStudent2T5.TabIndex = 17
        ' 
        ' txtStudent2T4
        ' 
        txtStudent2T4.Location = New Point(362, 110)
        txtStudent2T4.Name = "txtStudent2T4"
        txtStudent2T4.Size = New Size(36, 27)
        txtStudent2T4.TabIndex = 16
        ' 
        ' txtStudent2T3
        ' 
        txtStudent2T3.Location = New Point(304, 110)
        txtStudent2T3.Name = "txtStudent2T3"
        txtStudent2T3.Size = New Size(36, 27)
        txtStudent2T3.TabIndex = 15
        ' 
        ' txtStudent2T1
        ' 
        txtStudent2T1.Location = New Point(184, 110)
        txtStudent2T1.Name = "txtStudent2T1"
        txtStudent2T1.Size = New Size(36, 27)
        txtStudent2T1.TabIndex = 13
        ' 
        ' txtStudent1T2
        ' 
        txtStudent1T2.Location = New Point(244, 58)
        txtStudent1T2.Name = "txtStudent1T2"
        txtStudent1T2.Size = New Size(36, 27)
        txtStudent1T2.TabIndex = 8
        ' 
        ' txtStudent1T5
        ' 
        txtStudent1T5.Location = New Point(420, 58)
        txtStudent1T5.Name = "txtStudent1T5"
        txtStudent1T5.Size = New Size(36, 27)
        txtStudent1T5.TabIndex = 11
        ' 
        ' txtStudent1T4
        ' 
        txtStudent1T4.Location = New Point(362, 58)
        txtStudent1T4.Name = "txtStudent1T4"
        txtStudent1T4.Size = New Size(36, 27)
        txtStudent1T4.TabIndex = 10
        ' 
        ' txtStudent1T3
        ' 
        txtStudent1T3.Location = New Point(304, 58)
        txtStudent1T3.Name = "txtStudent1T3"
        txtStudent1T3.Size = New Size(36, 27)
        txtStudent1T3.TabIndex = 9
        ' 
        ' txtStudent6
        ' 
        txtStudent6.Location = New Point(25, 305)
        txtStudent6.Name = "txtStudent6"
        txtStudent6.Size = New Size(125, 27)
        txtStudent6.TabIndex = 36
        ' 
        ' txtStudent5
        ' 
        txtStudent5.Location = New Point(25, 255)
        txtStudent5.Name = "txtStudent5"
        txtStudent5.Size = New Size(125, 27)
        txtStudent5.TabIndex = 30
        ' 
        ' txtStudent4
        ' 
        txtStudent4.Location = New Point(25, 206)
        txtStudent4.Name = "txtStudent4"
        txtStudent4.Size = New Size(125, 27)
        txtStudent4.TabIndex = 24
        ' 
        ' txtStudent3
        ' 
        txtStudent3.Location = New Point(25, 162)
        txtStudent3.Name = "txtStudent3"
        txtStudent3.Size = New Size(125, 27)
        txtStudent3.TabIndex = 18
        ' 
        ' txtStudent1T1
        ' 
        txtStudent1T1.Location = New Point(184, 58)
        txtStudent1T1.Name = "txtStudent1T1"
        txtStudent1T1.Size = New Size(36, 27)
        txtStudent1T1.TabIndex = 7
        ' 
        ' txtStudent2
        ' 
        txtStudent2.Location = New Point(25, 110)
        txtStudent2.Name = "txtStudent2"
        txtStudent2.Size = New Size(125, 27)
        txtStudent2.TabIndex = 12
        ' 
        ' txtStudent1
        ' 
        txtStudent1.Location = New Point(25, 61)
        txtStudent1.Name = "txtStudent1"
        txtStudent1.Size = New Size(125, 27)
        txtStudent1.TabIndex = 6
        ' 
        ' lblStudent6avgOUTPUT
        ' 
        lblStudent6avgOUTPUT.AutoSize = True
        lblStudent6avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent6avgOUTPUT.Location = New Point(486, 305)
        lblStudent6avgOUTPUT.Name = "lblStudent6avgOUTPUT"
        lblStudent6avgOUTPUT.Size = New Size(55, 22)
        lblStudent6avgOUTPUT.TabIndex = 5
        lblStudent6avgOUTPUT.Text = "Label6"
        ' 
        ' lblStudent5avgOUTPUT
        ' 
        lblStudent5avgOUTPUT.AutoSize = True
        lblStudent5avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent5avgOUTPUT.Location = New Point(486, 255)
        lblStudent5avgOUTPUT.Name = "lblStudent5avgOUTPUT"
        lblStudent5avgOUTPUT.Size = New Size(55, 22)
        lblStudent5avgOUTPUT.TabIndex = 4
        lblStudent5avgOUTPUT.Text = "Label5"
        ' 
        ' lblStudent4avgOUTPUT
        ' 
        lblStudent4avgOUTPUT.AutoSize = True
        lblStudent4avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent4avgOUTPUT.Location = New Point(486, 206)
        lblStudent4avgOUTPUT.Name = "lblStudent4avgOUTPUT"
        lblStudent4avgOUTPUT.Size = New Size(55, 22)
        lblStudent4avgOUTPUT.TabIndex = 3
        lblStudent4avgOUTPUT.Text = "Label4"
        ' 
        ' lblStudent3avgOUTPUT
        ' 
        lblStudent3avgOUTPUT.AutoSize = True
        lblStudent3avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent3avgOUTPUT.Location = New Point(486, 162)
        lblStudent3avgOUTPUT.Name = "lblStudent3avgOUTPUT"
        lblStudent3avgOUTPUT.Size = New Size(55, 22)
        lblStudent3avgOUTPUT.TabIndex = 2
        lblStudent3avgOUTPUT.Text = "Label3"
        ' 
        ' lblStudent2avgOUTPUT
        ' 
        lblStudent2avgOUTPUT.AutoSize = True
        lblStudent2avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent2avgOUTPUT.Location = New Point(486, 110)
        lblStudent2avgOUTPUT.Name = "lblStudent2avgOUTPUT"
        lblStudent2avgOUTPUT.Size = New Size(55, 22)
        lblStudent2avgOUTPUT.TabIndex = 1
        lblStudent2avgOUTPUT.Text = "Label2"
        ' 
        ' lblStudent1avgOUTPUT
        ' 
        lblStudent1avgOUTPUT.AutoSize = True
        lblStudent1avgOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblStudent1avgOUTPUT.Location = New Point(486, 61)
        lblStudent1avgOUTPUT.Name = "lblStudent1avgOUTPUT"
        lblStudent1avgOUTPUT.Size = New Size(55, 22)
        lblStudent1avgOUTPUT.TabIndex = 0
        lblStudent1avgOUTPUT.Text = "Label1"
        ' 
        ' btnCalculateAverages
        ' 
        btnCalculateAverages.Location = New Point(510, 416)
        btnCalculateAverages.Name = "btnCalculateAverages"
        btnCalculateAverages.Size = New Size(137, 57)
        btnCalculateAverages.TabIndex = 42
        btnCalculateAverages.Text = "Calculate Average"
        btnCalculateAverages.UseVisualStyleBackColor = True
        ' 
        ' pdPrint
        ' 
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(697, 501)
        Controls.Add(btnCalculateAverages)
        Controls.Add(grpStudentData)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "Form1"
        Text = "Student Test Scores"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        grpStudentData.ResumeLayout(False)
        grpStudentData.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuFile As ToolStripMenuItem
    Friend WithEvents mnuReport As ToolStripMenuItem
    Friend WithEvents mnuHelp As ToolStripMenuItem
    Friend WithEvents grpStudentData As GroupBox
    Friend WithEvents txtStudent6 As TextBox
    Friend WithEvents txtStudent5 As TextBox
    Friend WithEvents txtStudent4 As TextBox
    Friend WithEvents txtStudent3 As TextBox
    Friend WithEvents txtStudent2 As TextBox
    Friend WithEvents txtStudent1 As TextBox
    Friend WithEvents lblStudent6avgOUTPUT As Label
    Friend WithEvents lblStudent5avgOUTPUT As Label
    Friend WithEvents lblStudent4avgOUTPUT As Label
    Friend WithEvents lblStudent3avgOUTPUT As Label
    Friend WithEvents lblStudent2avgOUTPUT As Label
    Friend WithEvents lblStudent1avgOUTPUT As Label
    Friend WithEvents btnCalculateAverages As Button
    Friend WithEvents txtStudent1T2 As TextBox
    Friend WithEvents txtStudent1T5 As TextBox
    Friend WithEvents txtStudent1T4 As TextBox
    Friend WithEvents txtStudent1T3 As TextBox
    Friend WithEvents txtStudent1T1 As TextBox
    Friend WithEvents txtStudent6T2 As TextBox
    Friend WithEvents txtStudent6T5 As TextBox
    Friend WithEvents txtStudent6T4 As TextBox
    Friend WithEvents txtStudent6T3 As TextBox
    Friend WithEvents txtStudent6T1 As TextBox
    Friend WithEvents txtStudent5T2 As TextBox
    Friend WithEvents txtStudent5T5 As TextBox
    Friend WithEvents txtStudent5T4 As TextBox
    Friend WithEvents txtStudent5T3 As TextBox
    Friend WithEvents txtStudent5T1 As TextBox
    Friend WithEvents txtStudent4T2 As TextBox
    Friend WithEvents txtStudent4T5 As TextBox
    Friend WithEvents txtStudent4T4 As TextBox
    Friend WithEvents txtStudent4T3 As TextBox
    Friend WithEvents txtStudent4T1 As TextBox
    Friend WithEvents txtStudent3T2 As TextBox
    Friend WithEvents txtStudent3T5 As TextBox
    Friend WithEvents txtStudent3T4 As TextBox
    Friend WithEvents txtStudent3T3 As TextBox
    Friend WithEvents txtStudent3T1 As TextBox
    Friend WithEvents txtStudent2T2 As TextBox
    Friend WithEvents txtStudent2T5 As TextBox
    Friend WithEvents txtStudent2T4 As TextBox
    Friend WithEvents txtStudent2T3 As TextBox
    Friend WithEvents txtStudent2T1 As TextBox
    Friend WithEvents lblAverage As Label
    Friend WithEvents lblTests As Label
    Friend WithEvents lblName As Label
    Friend WithEvents pdPrint As Printing.PrintDocument
    Friend WithEvents SaveToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents OpenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PrintToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem

End Class
