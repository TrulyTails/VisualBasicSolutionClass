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
        lblCalPrompt = New Label()
        lblFatGramPrompt = New Label()
        lblPrecentPrompt = New Label()
        lblFatPercOUTPUT = New Label()
        txtCal = New TextBox()
        txtFat = New TextBox()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        SuspendLayout()
        ' 
        ' lblCalPrompt
        ' 
        lblCalPrompt.AutoSize = True
        lblCalPrompt.Location = New Point(31, 92)
        lblCalPrompt.Name = "lblCalPrompt"
        lblCalPrompt.Size = New Size(276, 20)
        lblCalPrompt.TabIndex = 0
        lblCalPrompt.Text = "Enter the number of calories in the food:"
        ' 
        ' lblFatGramPrompt
        ' 
        lblFatGramPrompt.AutoSize = True
        lblFatGramPrompt.Location = New Point(19, 156)
        lblFatGramPrompt.Name = "lblFatGramPrompt"
        lblFatGramPrompt.Size = New Size(288, 20)
        lblFatGramPrompt.TabIndex = 1
        lblFatGramPrompt.Text = "Enter the number of fat grams in the food:"
        ' 
        ' lblPrecentPrompt
        ' 
        lblPrecentPrompt.AutoSize = True
        lblPrecentPrompt.Location = New Point(22, 215)
        lblPrecentPrompt.Name = "lblPrecentPrompt"
        lblPrecentPrompt.Size = New Size(285, 20)
        lblPrecentPrompt.TabIndex = 2
        lblPrecentPrompt.Text = "Precentage of calories that come from fat"
        ' 
        ' lblFatPercOUTPUT
        ' 
        lblFatPercOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblFatPercOUTPUT.Location = New Point(340, 210)
        lblFatPercOUTPUT.Name = "lblFatPercOUTPUT"
        lblFatPercOUTPUT.Size = New Size(94, 26)
        lblFatPercOUTPUT.TabIndex = 3
        lblFatPercOUTPUT.Text = "OUTPUT"
        ' 
        ' txtCal
        ' 
        txtCal.Location = New Point(322, 89)
        txtCal.Name = "txtCal"
        txtCal.Size = New Size(125, 27)
        txtCal.TabIndex = 4
        ' 
        ' txtFat
        ' 
        txtFat.Location = New Point(322, 153)
        txtFat.Name = "txtFat"
        txtFat.Size = New Size(125, 27)
        txtFat.TabIndex = 5
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(178, 292)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(94, 29)
        btnCalc.TabIndex = 6
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(336, 291)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 7
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(476, 291)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 8
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(705, 436)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(txtFat)
        Controls.Add(txtCal)
        Controls.Add(lblFatPercOUTPUT)
        Controls.Add(lblPrecentPrompt)
        Controls.Add(lblFatGramPrompt)
        Controls.Add(lblCalPrompt)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblCalPrompt As Label
    Friend WithEvents lblFatGramPrompt As Label
    Friend WithEvents lblPrecentPrompt As Label
    Friend WithEvents lblFatPercOUTPUT As Label
    Friend WithEvents txtCal As TextBox
    Friend WithEvents txtFat As TextBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

End Class
