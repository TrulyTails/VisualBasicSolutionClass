<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PlanPage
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
        grpPlans = New GroupBox()
        LablblFamilyPromptel2 = New Label()
        lblIndividualPrompt = New Label()
        btnFamily = New Button()
        btnIndividual = New Button()
        btnExit = New Button()
        grpPlans.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpPlans
        ' 
        grpPlans.Controls.Add(LablblFamilyPromptel2)
        grpPlans.Controls.Add(lblIndividualPrompt)
        grpPlans.Controls.Add(btnFamily)
        grpPlans.Controls.Add(btnIndividual)
        grpPlans.Location = New Point(93, 12)
        grpPlans.Name = "grpPlans"
        grpPlans.Size = New Size(488, 292)
        grpPlans.TabIndex = 0
        grpPlans.TabStop = False
        grpPlans.Text = "Select a Plan"
        ' 
        ' LablblFamilyPromptel2
        ' 
        LablblFamilyPromptel2.Location = New Point(41, 195)
        LablblFamilyPromptel2.Name = "LablblFamilyPromptel2"
        LablblFamilyPromptel2.Size = New Size(255, 74)
        LablblFamilyPromptel2.TabIndex = 3
        LablblFamilyPromptel2.Text = "The Family plan allows you to purchase multiple cell phones of the same model, with each phone sharing one monthly package."
        ' 
        ' lblIndividualPrompt
        ' 
        lblIndividualPrompt.Location = New Point(41, 68)
        lblIndividualPrompt.Name = "lblIndividualPrompt"
        lblIndividualPrompt.Size = New Size(255, 74)
        lblIndividualPrompt.TabIndex = 2
        lblIndividualPrompt.Text = "The Individual plan provides one cell phone and a variety of monthly packages."
        ' 
        ' btnFamily
        ' 
        btnFamily.Location = New Point(342, 195)
        btnFamily.Name = "btnFamily"
        btnFamily.Size = New Size(102, 46)
        btnFamily.TabIndex = 1
        btnFamily.Text = "Family"
        btnFamily.UseVisualStyleBackColor = True
        ' 
        ' btnIndividual
        ' 
        btnIndividual.Location = New Point(342, 68)
        btnIndividual.Name = "btnIndividual"
        btnIndividual.Size = New Size(102, 46)
        btnIndividual.TabIndex = 0
        btnIndividual.Text = "Individual"
        btnIndividual.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(435, 330)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(102, 46)
        btnExit.TabIndex = 1
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' PlanPage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(692, 421)
        Controls.Add(grpPlans)
        Controls.Add(btnExit)
        Name = "PlanPage"
        Text = "Plan Page"
        grpPlans.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpPlans As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnFamily As Button
    Friend WithEvents btnIndividual As Button
    Friend WithEvents LablblFamilyPromptel2 As Label
    Friend WithEvents lblIndividualPrompt As Label

End Class
