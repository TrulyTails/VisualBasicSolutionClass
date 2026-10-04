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
        lstbWorkshop = New ListBox()
        lstbLocation = New ListBox()
        lstbItemized = New ListBox()
        btnAddWork = New Button()
        btnCalc = New Button()
        btnReset = New Button()
        btnExit = New Button()
        lblPrompt = New Label()
        lblOUTPUT = New Label()
        SuspendLayout()
        ' 
        ' lstbWorkshop
        ' 
        lstbWorkshop.FormattingEnabled = True
        lstbWorkshop.Items.AddRange(New Object() {"Handling Stress", "Time Management", "Supervision Skills", "Negotiation", "How to Interview"})
        lstbWorkshop.Location = New Point(77, 71)
        lstbWorkshop.Margin = New Padding(3, 2, 3, 2)
        lstbWorkshop.Name = "lstbWorkshop"
        lstbWorkshop.Size = New Size(132, 94)
        lstbWorkshop.TabIndex = 0
        ' 
        ' lstbLocation
        ' 
        lstbLocation.FormattingEnabled = True
        lstbLocation.Items.AddRange(New Object() {"Austin", "Chicago", "Dallas", "Orlando", "Phoenix", "Raleigh"})
        lstbLocation.Location = New Point(284, 71)
        lstbLocation.Margin = New Padding(3, 2, 3, 2)
        lstbLocation.Name = "lstbLocation"
        lstbLocation.Size = New Size(132, 94)
        lstbLocation.TabIndex = 1
        ' 
        ' lstbItemized
        ' 
        lstbItemized.FormattingEnabled = True
        lstbItemized.Location = New Point(464, 71)
        lstbItemized.Margin = New Padding(3, 2, 3, 2)
        lstbItemized.Name = "lstbItemized"
        lstbItemized.Size = New Size(173, 94)
        lstbItemized.TabIndex = 2
        ' 
        ' btnAddWork
        ' 
        btnAddWork.Location = New Point(224, 242)
        btnAddWork.Margin = New Padding(3, 2, 3, 2)
        btnAddWork.Name = "btnAddWork"
        btnAddWork.Size = New Size(104, 34)
        btnAddWork.TabIndex = 3
        btnAddWork.Text = "Add Workshop"
        btnAddWork.UseVisualStyleBackColor = True
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(94, 242)
        btnCalc.Margin = New Padding(3, 2, 3, 2)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(104, 34)
        btnCalc.TabIndex = 4
        btnCalc.Text = "Calculate Total"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(353, 242)
        btnReset.Margin = New Padding(3, 2, 3, 2)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(104, 34)
        btnReset.TabIndex = 5
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(488, 242)
        btnExit.Margin = New Padding(3, 2, 3, 2)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(102, 34)
        btnExit.TabIndex = 6
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblPrompt
        ' 
        lblPrompt.AutoSize = True
        lblPrompt.Location = New Point(214, 186)
        lblPrompt.Name = "lblPrompt"
        lblPrompt.Size = New Size(63, 15)
        lblPrompt.TabIndex = 7
        lblPrompt.Text = "Total Cost:"
        ' 
        ' lblOUTPUT
        ' 
        lblOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblOUTPUT.Location = New Point(301, 181)
        lblOUTPUT.Name = "lblOUTPUT"
        lblOUTPUT.Size = New Size(104, 26)
        lblOUTPUT.TabIndex = 8
        lblOUTPUT.Text = "OUTPUT"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 338)
        Controls.Add(lblOUTPUT)
        Controls.Add(lblPrompt)
        Controls.Add(btnExit)
        Controls.Add(btnReset)
        Controls.Add(btnCalc)
        Controls.Add(btnAddWork)
        Controls.Add(lstbItemized)
        Controls.Add(lstbLocation)
        Controls.Add(lstbWorkshop)
        Margin = New Padding(3, 2, 3, 2)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lstbWorkshop As ListBox
    Friend WithEvents lstbLocation As ListBox
    Friend WithEvents lstbItemized As ListBox
    Friend WithEvents btnAddWork As Button
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblPrompt As Label
    Friend WithEvents lblOUTPUT As Label

End Class
