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
        PictureBox1 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox2 = New PictureBox()
        PictureBox4 = New PictureBox()
        lblCardReveal = New Label()
        PictureBox5 = New PictureBox()
        btnReset = New Button()
        btnExit = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Backface_Red
        PictureBox1.Location = New Point(12, 29)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(129, 184)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.Backface_Red
        PictureBox3.Location = New Point(337, 29)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(129, 184)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 1
        PictureBox3.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.Backface_Red
        PictureBox2.Location = New Point(173, 29)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(129, 184)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = My.Resources.Resources.Backface_Red
        PictureBox4.Location = New Point(502, 29)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(129, 184)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 3
        PictureBox4.TabStop = False
        ' 
        ' lblCardReveal
        ' 
        lblCardReveal.BorderStyle = BorderStyle.FixedSingle
        lblCardReveal.Location = New Point(240, 261)
        lblCardReveal.Name = "lblCardReveal"
        lblCardReveal.Size = New Size(299, 46)
        lblCardReveal.TabIndex = 4
        lblCardReveal.Text = "Click a card to reveal it!"
        lblCardReveal.TextAlign = ContentAlignment.TopCenter
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources.Backface_Red
        PictureBox5.Location = New Point(659, 29)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(129, 184)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 5
        PictureBox5.TabStop = False
        ' 
        ' btnReset
        ' 
        btnReset.Location = New Point(240, 331)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(110, 41)
        btnReset.TabIndex = 6
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(429, 331)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(110, 41)
        btnExit.TabIndex = 7
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnExit)
        Controls.Add(btnReset)
        Controls.Add(PictureBox5)
        Controls.Add(lblCardReveal)
        Controls.Add(PictureBox4)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox1)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents lblCardReveal As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents btnReset As Button
    Friend WithEvents btnExit As Button

End Class
