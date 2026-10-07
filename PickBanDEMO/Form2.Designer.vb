<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Abyss = New PictureBox()
        Summit = New PictureBox()
        Split = New PictureBox()
        Ascent = New PictureBox()
        Lotus = New PictureBox()
        Haven = New PictureBox()
        Sunset = New PictureBox()
        lblCurrentTeamPrompt = New Label()
        lblCurrentTeamOUTPUT = New Label()
        lblSelectedMapOUTPUT = New Label()
        btnExit = New Button()
        lblCurrentPhase = New Label()
        lblMap1 = New Label()
        lblMap2 = New Label()
        lblMap3 = New Label()
        lblMap4 = New Label()
        lblMap5 = New Label()
        lblMap6 = New Label()
        lblMap7 = New Label()
        CType(Abyss, ComponentModel.ISupportInitialize).BeginInit()
        CType(Summit, ComponentModel.ISupportInitialize).BeginInit()
        CType(Split, ComponentModel.ISupportInitialize).BeginInit()
        CType(Ascent, ComponentModel.ISupportInitialize).BeginInit()
        CType(Lotus, ComponentModel.ISupportInitialize).BeginInit()
        CType(Haven, ComponentModel.ISupportInitialize).BeginInit()
        CType(Sunset, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Abyss
        ' 
        Abyss.Image = My.Resources.Resources.abyss_valorant_map
        Abyss.Location = New Point(7, 33)
        Abyss.Name = "Abyss"
        Abyss.Size = New Size(278, 164)
        Abyss.SizeMode = PictureBoxSizeMode.Zoom
        Abyss.TabIndex = 0
        Abyss.TabStop = False
        ' 
        ' Summit
        ' 
        Summit.Image = My.Resources.Resources.valorant_summit_map
        Summit.Location = New Point(574, 33)
        Summit.Name = "Summit"
        Summit.Size = New Size(277, 164)
        Summit.SizeMode = PictureBoxSizeMode.StretchImage
        Summit.TabIndex = 1
        Summit.TabStop = False
        ' 
        ' Split
        ' 
        Split.Image = My.Resources.Resources.valorant_split_map
        Split.Location = New Point(291, 33)
        Split.Name = "Split"
        Split.Size = New Size(277, 164)
        Split.SizeMode = PictureBoxSizeMode.StretchImage
        Split.TabIndex = 2
        Split.TabStop = False
        ' 
        ' Ascent
        ' 
        Ascent.Image = My.Resources.Resources.valorant_ascent_map
        Ascent.Location = New Point(431, 236)
        Ascent.Name = "Ascent"
        Ascent.Size = New Size(277, 164)
        Ascent.SizeMode = PictureBoxSizeMode.StretchImage
        Ascent.TabIndex = 3
        Ascent.TabStop = False
        ' 
        ' Lotus
        ' 
        Lotus.Image = My.Resources.Resources.valorant_lotus_map
        Lotus.Location = New Point(148, 236)
        Lotus.Name = "Lotus"
        Lotus.Size = New Size(277, 164)
        Lotus.SizeMode = PictureBoxSizeMode.StretchImage
        Lotus.TabIndex = 4
        Lotus.TabStop = False
        ' 
        ' Haven
        ' 
        Haven.Image = My.Resources.Resources.valorant_haven_map
        Haven.Location = New Point(857, 33)
        Haven.Name = "Haven"
        Haven.Size = New Size(277, 164)
        Haven.SizeMode = PictureBoxSizeMode.StretchImage
        Haven.TabIndex = 5
        Haven.TabStop = False
        ' 
        ' Sunset
        ' 
        Sunset.Image = My.Resources.Resources.sunset_valorant_map
        Sunset.Location = New Point(714, 236)
        Sunset.Name = "Sunset"
        Sunset.Size = New Size(277, 164)
        Sunset.SizeMode = PictureBoxSizeMode.StretchImage
        Sunset.TabIndex = 6
        Sunset.TabStop = False
        ' 
        ' lblCurrentTeamPrompt
        ' 
        lblCurrentTeamPrompt.AutoSize = True
        lblCurrentTeamPrompt.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblCurrentTeamPrompt.Location = New Point(148, 462)
        lblCurrentTeamPrompt.Name = "lblCurrentTeamPrompt"
        lblCurrentTeamPrompt.Size = New Size(152, 24)
        lblCurrentTeamPrompt.TabIndex = 7
        lblCurrentTeamPrompt.Text = "Current Team: "
        ' 
        ' lblCurrentTeamOUTPUT
        ' 
        lblCurrentTeamOUTPUT.AutoSize = True
        lblCurrentTeamOUTPUT.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblCurrentTeamOUTPUT.Location = New Point(291, 462)
        lblCurrentTeamOUTPUT.Name = "lblCurrentTeamOUTPUT"
        lblCurrentTeamOUTPUT.Size = New Size(66, 24)
        lblCurrentTeamOUTPUT.TabIndex = 8
        lblCurrentTeamOUTPUT.Text = "TEAM"
        ' 
        ' lblSelectedMapOUTPUT
        ' 
        lblSelectedMapOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblSelectedMapOUTPUT.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblSelectedMapOUTPUT.Location = New Point(499, 441)
        lblSelectedMapOUTPUT.Name = "lblSelectedMapOUTPUT"
        lblSelectedMapOUTPUT.Size = New Size(135, 45)
        lblSelectedMapOUTPUT.TabIndex = 9
        lblSelectedMapOUTPUT.Text = "OUTPUT"
        lblSelectedMapOUTPUT.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(512, 518)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 10
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblCurrentPhase
        ' 
        lblCurrentPhase.AutoSize = True
        lblCurrentPhase.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblCurrentPhase.Location = New Point(291, 504)
        lblCurrentPhase.Name = "lblCurrentPhase"
        lblCurrentPhase.Size = New Size(67, 24)
        lblCurrentPhase.TabIndex = 11
        lblCurrentPhase.Text = "phase"
        ' 
        ' lblMap1
        ' 
        lblMap1.AutoSize = True
        lblMap1.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMap1.Location = New Point(117, 9)
        lblMap1.Name = "lblMap1"
        lblMap1.Size = New Size(68, 24)
        lblMap1.TabIndex = 12
        lblMap1.Text = "Abyss"
        ' 
        ' lblMap2
        ' 
        lblMap2.AutoSize = True
        lblMap2.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap2.Location = New Point(406, 9)
        lblMap2.Name = "lblMap2"
        lblMap2.Size = New Size(52, 24)
        lblMap2.TabIndex = 13
        lblMap2.Text = "Split"
        ' 
        ' lblMap3
        ' 
        lblMap3.AutoSize = True
        lblMap3.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap3.Location = New Point(682, 6)
        lblMap3.Name = "lblMap3"
        lblMap3.Size = New Size(81, 24)
        lblMap3.TabIndex = 14
        lblMap3.Text = "Summit"
        ' 
        ' lblMap4
        ' 
        lblMap4.AutoSize = True
        lblMap4.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap4.Location = New Point(976, 9)
        lblMap4.Name = "lblMap4"
        lblMap4.Size = New Size(69, 24)
        lblMap4.TabIndex = 15
        lblMap4.Text = "Haven"
        ' 
        ' lblMap5
        ' 
        lblMap5.AutoSize = True
        lblMap5.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap5.Location = New Point(258, 209)
        lblMap5.Name = "lblMap5"
        lblMap5.Size = New Size(64, 24)
        lblMap5.TabIndex = 16
        lblMap5.Text = "Lotus"
        ' 
        ' lblMap6
        ' 
        lblMap6.AutoSize = True
        lblMap6.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap6.Location = New Point(534, 209)
        lblMap6.Name = "lblMap6"
        lblMap6.Size = New Size(75, 24)
        lblMap6.TabIndex = 17
        lblMap6.Text = "Ascent"
        ' 
        ' lblMap7
        ' 
        lblMap7.AutoSize = True
        lblMap7.Font = New Font("Arial", 12F, FontStyle.Bold)
        lblMap7.Location = New Point(814, 209)
        lblMap7.Name = "lblMap7"
        lblMap7.Size = New Size(76, 24)
        lblMap7.TabIndex = 18
        lblMap7.Text = "Sunset"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1150, 579)
        Controls.Add(lblMap7)
        Controls.Add(lblMap6)
        Controls.Add(lblMap5)
        Controls.Add(lblMap4)
        Controls.Add(lblMap3)
        Controls.Add(lblMap2)
        Controls.Add(lblMap1)
        Controls.Add(lblCurrentPhase)
        Controls.Add(btnExit)
        Controls.Add(lblSelectedMapOUTPUT)
        Controls.Add(lblCurrentTeamOUTPUT)
        Controls.Add(lblCurrentTeamPrompt)
        Controls.Add(Sunset)
        Controls.Add(Haven)
        Controls.Add(Lotus)
        Controls.Add(Ascent)
        Controls.Add(Split)
        Controls.Add(Summit)
        Controls.Add(Abyss)
        Name = "Form2"
        Text = "Pick Ban Phase"
        CType(Abyss, ComponentModel.ISupportInitialize).EndInit()
        CType(Summit, ComponentModel.ISupportInitialize).EndInit()
        CType(Split, ComponentModel.ISupportInitialize).EndInit()
        CType(Ascent, ComponentModel.ISupportInitialize).EndInit()
        CType(Lotus, ComponentModel.ISupportInitialize).EndInit()
        CType(Haven, ComponentModel.ISupportInitialize).EndInit()
        CType(Sunset, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Abyss As PictureBox
    Friend WithEvents Summit As PictureBox
    Friend WithEvents Split As PictureBox
    Friend WithEvents Ascent As PictureBox
    Friend WithEvents Lotus As PictureBox
    Friend WithEvents Haven As PictureBox
    Friend WithEvents Sunset As PictureBox
    Friend WithEvents lblCurrentTeamPrompt As Label
    Friend WithEvents lblCurrentTeamOUTPUT As Label
    Friend WithEvents lblSelectedMapOUTPUT As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents lblCurrentPhase As Label
    Friend WithEvents lblMap1 As Label
    Friend WithEvents lblMap2 As Label
    Friend WithEvents lblMap3 As Label
    Friend WithEvents lblMap4 As Label
    Friend WithEvents lblMap5 As Label
    Friend WithEvents lblMap6 As Label
    Friend WithEvents lblMap7 As Label
End Class
