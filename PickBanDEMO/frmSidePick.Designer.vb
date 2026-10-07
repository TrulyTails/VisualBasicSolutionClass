<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSidePick
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnAttack = New Button()
        btnDefend = New Button()
        Label1 = New Label()
        lblCurrentTeam = New Label()
        lblSelectedMapOUTPUT = New Label()
        SuspendLayout()
        ' 
        ' btnAttack
        ' 
        btnAttack.Font = New Font("Calibri", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnAttack.Location = New Point(59, 165)
        btnAttack.Name = "btnAttack"
        btnAttack.Size = New Size(94, 29)
        btnAttack.TabIndex = 0
        btnAttack.Text = "Attack"
        btnAttack.UseVisualStyleBackColor = True
        ' 
        ' btnDefend
        ' 
        btnDefend.Font = New Font("Calibri", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDefend.Location = New Point(225, 165)
        btnDefend.Name = "btnDefend"
        btnDefend.Size = New Size(94, 29)
        btnDefend.TabIndex = 1
        btnDefend.Text = "Defend"
        btnDefend.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Arial", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(108, 79)
        Label1.Name = "Label1"
        Label1.Size = New Size(175, 23)
        Label1.TabIndex = 2
        Label1.Text = "Attack Or Defend?"
        ' 
        ' lblCurrentTeam
        ' 
        lblCurrentTeam.AutoSize = True
        lblCurrentTeam.Font = New Font("Arial", 12.0F)
        lblCurrentTeam.Location = New Point(157, 33)
        lblCurrentTeam.Name = "lblCurrentTeam"
        lblCurrentTeam.Size = New Size(69, 23)
        lblCurrentTeam.TabIndex = 3
        lblCurrentTeam.Text = "Label2"
        ' 
        ' lblSelectedMapOUTPUT
        ' 
        lblSelectedMapOUTPUT.AutoSize = True
        lblSelectedMapOUTPUT.Font = New Font("Arial", 12.0F)
        lblSelectedMapOUTPUT.Location = New Point(129, 123)
        lblSelectedMapOUTPUT.Name = "lblSelectedMapOUTPUT"
        lblSelectedMapOUTPUT.Size = New Size(64, 23)
        lblSelectedMapOUTPUT.TabIndex = 4
        lblSelectedMapOUTPUT.Text = "output"
        ' 
        ' frmSidePick
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(411, 274)
        ControlBox = False
        Controls.Add(lblSelectedMapOUTPUT)
        Controls.Add(lblCurrentTeam)
        Controls.Add(Label1)
        Controls.Add(btnDefend)
        Controls.Add(btnAttack)
        Name = "frmSidePick"
        Text = "Form3"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAttack As Button
    Friend WithEvents btnDefend As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCurrentTeam As Label
    Friend WithEvents lblSelectedMapOUTPUT As Label
End Class
