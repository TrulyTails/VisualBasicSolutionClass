<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class receipt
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
        lblHomeMap1Team = New Label()
        lblHomeMap1 = New Label()
        lblAwayMap1Side = New Label()
        lblAwayMap2Team = New Label()
        lblAwayMap2 = New Label()
        lblHomeMap2Side = New Label()
        lblHomeMap3Side = New Label()
        lblAwayMap3Team = New Label()
        lblAwayMap3 = New Label()
        btnCopy = New Button()
        SuspendLayout()
        ' 
        ' lblHomeMap1Team
        ' 
        lblHomeMap1Team.AutoSize = True
        lblHomeMap1Team.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHomeMap1Team.Location = New Point(324, 68)
        lblHomeMap1Team.Name = "lblHomeMap1Team"
        lblHomeMap1Team.Size = New Size(178, 23)
        lblHomeMap1Team.TabIndex = 0
        lblHomeMap1Team.Text = "lblHomeMap1Team"
        ' 
        ' lblHomeMap1
        ' 
        lblHomeMap1.AutoSize = True
        lblHomeMap1.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHomeMap1.Location = New Point(352, 91)
        lblHomeMap1.Name = "lblHomeMap1"
        lblHomeMap1.Size = New Size(130, 23)
        lblHomeMap1.TabIndex = 1
        lblHomeMap1.Text = "lblHomeMap1"
        ' 
        ' lblAwayMap1Side
        ' 
        lblAwayMap1Side.AutoSize = True
        lblAwayMap1Side.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAwayMap1Side.Location = New Point(352, 114)
        lblAwayMap1Side.Name = "lblAwayMap1Side"
        lblAwayMap1Side.Size = New Size(167, 23)
        lblAwayMap1Side.TabIndex = 2
        lblAwayMap1Side.Text = "lblAwayMap1Side"
        ' 
        ' lblAwayMap2Team
        ' 
        lblAwayMap2Team.AutoSize = True
        lblAwayMap2Team.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAwayMap2Team.Location = New Point(324, 196)
        lblAwayMap2Team.Name = "lblAwayMap2Team"
        lblAwayMap2Team.Size = New Size(176, 23)
        lblAwayMap2Team.TabIndex = 3
        lblAwayMap2Team.Text = "lblAwayMap2Team"
        ' 
        ' lblAwayMap2
        ' 
        lblAwayMap2.AutoSize = True
        lblAwayMap2.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAwayMap2.Location = New Point(352, 219)
        lblAwayMap2.Name = "lblAwayMap2"
        lblAwayMap2.Size = New Size(128, 23)
        lblAwayMap2.TabIndex = 4
        lblAwayMap2.Text = "lblAwayMap2"
        ' 
        ' lblHomeMap2Side
        ' 
        lblHomeMap2Side.AutoSize = True
        lblHomeMap2Side.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHomeMap2Side.Location = New Point(352, 242)
        lblHomeMap2Side.Name = "lblHomeMap2Side"
        lblHomeMap2Side.Size = New Size(169, 23)
        lblHomeMap2Side.TabIndex = 5
        lblHomeMap2Side.Text = "lblHomeMap2Side"
        ' 
        ' lblHomeMap3Side
        ' 
        lblHomeMap3Side.AutoSize = True
        lblHomeMap3Side.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblHomeMap3Side.Location = New Point(352, 384)
        lblHomeMap3Side.Name = "lblHomeMap3Side"
        lblHomeMap3Side.Size = New Size(169, 23)
        lblHomeMap3Side.TabIndex = 6
        lblHomeMap3Side.Text = "lblHomeMap3Side"
        ' 
        ' lblAwayMap3Team
        ' 
        lblAwayMap3Team.AutoSize = True
        lblAwayMap3Team.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAwayMap3Team.Location = New Point(324, 338)
        lblAwayMap3Team.Name = "lblAwayMap3Team"
        lblAwayMap3Team.Size = New Size(176, 23)
        lblAwayMap3Team.TabIndex = 7
        lblAwayMap3Team.Text = "lblAwayMap3Team"
        ' 
        ' lblAwayMap3
        ' 
        lblAwayMap3.AutoSize = True
        lblAwayMap3.Font = New Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAwayMap3.Location = New Point(352, 361)
        lblAwayMap3.Name = "lblAwayMap3"
        lblAwayMap3.Size = New Size(128, 23)
        lblAwayMap3.TabIndex = 8
        lblAwayMap3.Text = "lblAwayMap3"
        ' 
        ' btnCopy
        ' 
        btnCopy.Location = New Point(630, 420)
        btnCopy.Name = "btnCopy"
        btnCopy.Size = New Size(94, 29)
        btnCopy.TabIndex = 9
        btnCopy.Text = "Copy"
        btnCopy.UseVisualStyleBackColor = True
        ' 
        ' receipt
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(775, 474)
        Controls.Add(btnCopy)
        Controls.Add(lblAwayMap3)
        Controls.Add(lblAwayMap3Team)
        Controls.Add(lblHomeMap3Side)
        Controls.Add(lblHomeMap2Side)
        Controls.Add(lblAwayMap2)
        Controls.Add(lblAwayMap2Team)
        Controls.Add(lblAwayMap1Side)
        Controls.Add(lblHomeMap1)
        Controls.Add(lblHomeMap1Team)
        Name = "receipt"
        Text = "receipt"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblHomeMap1Team As Label
    Friend WithEvents lblHomeMap1 As Label
    Friend WithEvents lblAwayMap1Side As Label
    Friend WithEvents lblAwayMap2Team As Label
    Friend WithEvents lblAwayMap2 As Label
    Friend WithEvents lblHomeMap2Side As Label
    Friend WithEvents lblHomeMap3Side As Label
    Friend WithEvents lblAwayMap3Team As Label
    Friend WithEvents lblAwayMap3 As Label
    Friend WithEvents btnCopy As Button
End Class
