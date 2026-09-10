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
        Label3 = New Label()
        ListBox1 = New ListBox()
        Button1 = New Button()
        Label4 = New Label()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label5 = New Label()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Arial Narrow", 20.0F)
        Label3.Location = New Point(258, 363)
        Label3.Name = "Label3"
        Label3.Size = New Size(246, 40)
        Label3.TabIndex = 2
        Label3.Text = "Output Total Price"
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.Items.AddRange(New Object() {"Carpet", "Tiles", "Vinyl"})
        ListBox1.Location = New Point(98, 120)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(65, 100)
        ListBox1.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(302, 277)
        Button1.Name = "Button1"
        Button1.Size = New Size(125, 29)
        Button1.TabIndex = 4
        Button1.Text = "Calculation"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(76, 223)
        Label4.Name = "Label4"
        Label4.Size = New Size(111, 24)
        Label4.TabIndex = 5
        Label4.Text = "Price per sq/ft"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(302, 120)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 30)
        TextBox1.TabIndex = 7
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(302, 190)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(125, 30)
        TextBox2.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(302, 93)
        Label1.Name = "Label1"
        Label1.Size = New Size(60, 24)
        Label1.TabIndex = 9
        Label1.Text = "Length"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(302, 163)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 24)
        Label2.TabIndex = 10
        Label2.Text = "Width"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(339, 327)
        Label5.Name = "Label5"
        Label5.Size = New Size(44, 24)
        Label5.TabIndex = 11
        Label5.Text = "Area"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 24.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(732, 557)
        Controls.Add(Label5)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(Label4)
        Controls.Add(Button1)
        Controls.Add(ListBox1)
        Controls.Add(Label3)
        Font = New Font("Arial Narrow", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Margin = New Padding(4)
        Name = "Form1"
        Text = "CarpetCorp App"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label3 As Label
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label

End Class
