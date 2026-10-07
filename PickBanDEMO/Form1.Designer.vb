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
        lblTeamsPrompt = New Label()
        txtHome = New TextBox()
        txtAway = New TextBox()
        lblHomePrompt = New Label()
        Label2 = New Label()
        btnCtn = New Button()
        btnReset = New Button()
        btnExit = New Button()
        lblTeam1 = New Label()
        lblTeam2 = New Label()
        SuspendLayout()
        ' 
        ' lblTeamsPrompt
        ' 
        lblTeamsPrompt.AutoSize = True
        lblTeamsPrompt.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTeamsPrompt.Location = New Point(387, 83)
        lblTeamsPrompt.Name = "lblTeamsPrompt"
        lblTeamsPrompt.Size = New Size(276, 23)
        lblTeamsPrompt.TabIndex = 0
        lblTeamsPrompt.Text = "Please Enter the team names."
        ' 
        ' txtHome
        ' 
        txtHome.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtHome.Location = New Point(361, 258)
        txtHome.Name = "txtHome"
        txtHome.Size = New Size(125, 30)
        txtHome.TabIndex = 1
        ' 
        ' txtAway
        ' 
        txtAway.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAway.Location = New Point(562, 258)
        txtAway.Name = "txtAway"
        txtAway.Size = New Size(125, 30)
        txtAway.TabIndex = 2
        ' 
        ' lblHomePrompt
        ' 
        lblHomePrompt.AutoSize = True
        lblHomePrompt.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblHomePrompt.ForeColor = Color.Black
        lblHomePrompt.Location = New Point(385, 179)
        lblHomePrompt.Name = "lblHomePrompt"
        lblHomePrompt.Size = New Size(70, 24)
        lblHomePrompt.TabIndex = 3
        lblHomePrompt.Text = "HOME"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Arial", 12F, FontStyle.Bold)
        Label2.Location = New Point(591, 179)
        Label2.Name = "Label2"
        Label2.Size = New Size(64, 24)
        Label2.TabIndex = 4
        Label2.Text = "AWAY"
        ' 
        ' btnCtn
        ' 
        btnCtn.Font = New Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCtn.Location = New Point(392, 344)
        btnCtn.Name = "btnCtn"
        btnCtn.Size = New Size(94, 29)
        btnCtn.TabIndex = 5
        btnCtn.Text = "Continue"
        btnCtn.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.FlatStyle = FlatStyle.System
        btnReset.Font = New Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnReset.Location = New Point(562, 344)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(94, 29)
        btnReset.TabIndex = 6
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.Location = New Point(476, 405)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 7
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblTeam1
        ' 
        lblTeam1.AutoSize = True
        lblTeam1.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTeam1.Location = New Point(387, 203)
        lblTeam1.Name = "lblTeam1"
        lblTeam1.Size = New Size(50, 17)
        lblTeam1.TabIndex = 8
        lblTeam1.Text = "Team 1"
        ' 
        ' lblTeam2
        ' 
        lblTeam2.AutoSize = True
        lblTeam2.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTeam2.Location = New Point(591, 203)
        lblTeam2.Name = "lblTeam2"
        lblTeam2.Size = New Size(50, 17)
        lblTeam2.TabIndex = 9
        lblTeam2.Text = "Team 2"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1068, 546)
        Controls.Add(lblTeam2)
        Controls.Add(lblTeam1)
        Controls.Add(btnExit)
        Controls.Add(btnReset)
        Controls.Add(btnCtn)
        Controls.Add(Label2)
        Controls.Add(lblHomePrompt)
        Controls.Add(txtAway)
        Controls.Add(txtHome)
        Controls.Add(lblTeamsPrompt)
        Name = "Form1"
        Text = "Team Initalization"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTeamsPrompt As Label
    Friend WithEvents txtHome As TextBox
    Friend WithEvents txtAway As TextBox
    Friend WithEvents lblHomePrompt As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnCtn As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblTeam1 As Label
    Friend WithEvents lblTeam2 As Label

End Class
