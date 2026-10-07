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
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1150, 579)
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
End Class
