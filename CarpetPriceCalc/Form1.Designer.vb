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
        grpCarpetData = New GroupBox()
        grpRoomSize = New GroupBox()
        lblColor = New Label()
        lblStyle = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        TextBox5 = New TextBox()
        lblPrice = New Label()
        lblPer = New Label()
        lblWidth = New Label()
        lblLength = New Label()
        lblArea = New Label()
        lblAreaOUTPUT = New Label()
        lblTotal = New Label()
        lblTotalOUTPUT = New Label()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        grpCarpetData.SuspendLayout()
        grpRoomSize.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpCarpetData
        ' 
        grpCarpetData.Controls.Add(lblPer)
        grpCarpetData.Controls.Add(lblPrice)
        grpCarpetData.Controls.Add(TextBox3)
        grpCarpetData.Controls.Add(TextBox2)
        grpCarpetData.Controls.Add(TextBox1)
        grpCarpetData.Controls.Add(lblStyle)
        grpCarpetData.Controls.Add(lblColor)
        grpCarpetData.Location = New Point(36, 49)
        grpCarpetData.Name = "grpCarpetData"
        grpCarpetData.Size = New Size(347, 202)
        grpCarpetData.TabIndex = 0
        grpCarpetData.TabStop = False
        grpCarpetData.Text = "Carpet Data"
        ' 
        ' grpRoomSize
        ' 
        grpRoomSize.Controls.Add(lblAreaOUTPUT)
        grpRoomSize.Controls.Add(lblArea)
        grpRoomSize.Controls.Add(lblLength)
        grpRoomSize.Controls.Add(lblWidth)
        grpRoomSize.Controls.Add(TextBox5)
        grpRoomSize.Controls.Add(TextBox4)
        grpRoomSize.Location = New Point(417, 49)
        grpRoomSize.Name = "grpRoomSize"
        grpRoomSize.Size = New Size(336, 202)
        grpRoomSize.TabIndex = 1
        grpRoomSize.TabStop = False
        grpRoomSize.Text = "Room Size"
        ' 
        ' lblColor
        ' 
        lblColor.AutoSize = True
        lblColor.Location = New Point(39, 45)
        lblColor.Name = "lblColor"
        lblColor.Size = New Size(48, 20)
        lblColor.TabIndex = 0
        lblColor.Text = "Color:"
        ' 
        ' lblStyle
        ' 
        lblStyle.AutoSize = True
        lblStyle.Location = New Point(39, 74)
        lblStyle.Name = "lblStyle"
        lblStyle.Size = New Size(41, 20)
        lblStyle.TabIndex = 1
        lblStyle.Text = "Style"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(190, 38)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 27)
        TextBox1.TabIndex = 2
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(190, 71)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(125, 27)
        TextBox2.TabIndex = 3
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(190, 104)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(125, 27)
        TextBox3.TabIndex = 4
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(194, 38)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(125, 27)
        TextBox4.TabIndex = 0
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(194, 71)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(125, 27)
        TextBox5.TabIndex = 1
        ' 
        ' lblPrice
        ' 
        lblPrice.AutoSize = True
        lblPrice.Location = New Point(39, 104)
        lblPrice.Name = "lblPrice"
        lblPrice.Size = New Size(41, 20)
        lblPrice.TabIndex = 5
        lblPrice.Text = "Price"
        ' 
        ' lblPer
        ' 
        lblPer.AutoSize = True
        lblPer.Location = New Point(39, 165)
        lblPer.Name = "lblPer"
        lblPer.Size = New Size(123, 20)
        lblPer.TabIndex = 6
        lblPer.Text = "(Per Square Foot)"
        ' 
        ' lblWidth
        ' 
        lblWidth.AutoSize = True
        lblWidth.Location = New Point(43, 45)
        lblWidth.Name = "lblWidth"
        lblWidth.Size = New Size(52, 20)
        lblWidth.TabIndex = 3
        lblWidth.Text = "Width:"
        ' 
        ' lblLength
        ' 
        lblLength.AutoSize = True
        lblLength.Location = New Point(43, 74)
        lblLength.Name = "lblLength"
        lblLength.Size = New Size(57, 20)
        lblLength.TabIndex = 4
        lblLength.Text = "Length:"
        ' 
        ' lblArea
        ' 
        lblArea.AutoSize = True
        lblArea.Location = New Point(43, 122)
        lblArea.Name = "lblArea"
        lblArea.Size = New Size(43, 20)
        lblArea.TabIndex = 5
        lblArea.Text = "Area:"
        ' 
        ' lblAreaOUTPUT
        ' 
        lblAreaOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblAreaOUTPUT.Location = New Point(194, 121)
        lblAreaOUTPUT.Name = "lblAreaOUTPUT"
        lblAreaOUTPUT.Size = New Size(125, 27)
        lblAreaOUTPUT.TabIndex = 6
        lblAreaOUTPUT.Text = "AREAOUTPUT"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(290, 288)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(82, 20)
        lblTotal.TabIndex = 2
        lblTotal.Text = "Total Cost: "
        ' 
        ' lblTotalOUTPUT
        ' 
        lblTotalOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTotalOUTPUT.Location = New Point(378, 283)
        lblTotalOUTPUT.Name = "lblTotalOUTPUT"
        lblTotalOUTPUT.Size = New Size(125, 25)
        lblTotalOUTPUT.TabIndex = 3
        lblTotalOUTPUT.Text = "TOTAL OUTPUT"
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(167, 361)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(125, 40)
        btnCalc.TabIndex = 4
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(332, 361)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(125, 40)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(486, 361)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(125, 40)
        btnExit.TabIndex = 6
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(785, 450)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(lblTotalOUTPUT)
        Controls.Add(lblTotal)
        Controls.Add(grpRoomSize)
        Controls.Add(grpCarpetData)
        Name = "Form1"
        Text = "Carpet calc"
        grpCarpetData.ResumeLayout(False)
        grpCarpetData.PerformLayout()
        grpRoomSize.ResumeLayout(False)
        grpRoomSize.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpCarpetData As GroupBox
    Friend WithEvents grpRoomSize As GroupBox
    Friend WithEvents lblPer As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents lblStyle As Label
    Friend WithEvents lblColor As Label
    Friend WithEvents lblAreaOUTPUT As Label
    Friend WithEvents lblArea As Label
    Friend WithEvents lblLength As Label
    Friend WithEvents lblWidth As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblTotalOUTPUT As Label
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

End Class
