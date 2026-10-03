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
        btnCalcSale_Click = New Button()
        txtRetailPrice = New TextBox()
        lblTotal = New Label()
        lblPrompt = New Label()
        lblSalesTax = New Label()
        lblStatus = New Label()
        SuspendLayout()
        ' 
        ' btnCalcSale_Click
        ' 
        btnCalcSale_Click.Location = New Point(327, 265)
        btnCalcSale_Click.Name = "btnCalcSale_Click"
        btnCalcSale_Click.Size = New Size(169, 49)
        btnCalcSale_Click.TabIndex = 0
        btnCalcSale_Click.Text = "Calculate"
        btnCalcSale_Click.UseVisualStyleBackColor = True
        ' 
        ' txtRetailPrice
        ' 
        txtRetailPrice.Location = New Point(348, 116)
        txtRetailPrice.Name = "txtRetailPrice"
        txtRetailPrice.Size = New Size(125, 27)
        txtRetailPrice.TabIndex = 1
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(383, 190)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(53, 20)
        lblTotal.TabIndex = 2
        lblTotal.Text = "Label1"
        ' 
        ' lblPrompt
        ' 
        lblPrompt.AutoSize = True
        lblPrompt.Location = New Point(310, 74)
        lblPrompt.Name = "lblPrompt"
        lblPrompt.Size = New Size(215, 20)
        lblPrompt.TabIndex = 3
        lblPrompt.Text = "Enter the products price below."
        ' 
        ' lblSalesTax
        ' 
        lblSalesTax.AutoSize = True
        lblSalesTax.Location = New Point(217, 190)
        lblSalesTax.Name = "lblSalesTax"
        lblSalesTax.Size = New Size(95, 20)
        lblSalesTax.TabIndex = 4
        lblSalesTax.Text = "Sales Tax: 7%"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Location = New Point(589, 201)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(53, 20)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Label1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblStatus)
        Controls.Add(lblSalesTax)
        Controls.Add(lblPrompt)
        Controls.Add(lblTotal)
        Controls.Add(txtRetailPrice)
        Controls.Add(btnCalcSale_Click)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnCalcSale_Click As Button
    Friend WithEvents txtRetailPrice As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblPrompt As Label
    Friend WithEvents lblSalesTax As Label
    Friend WithEvents lblStatus As Label

End Class
