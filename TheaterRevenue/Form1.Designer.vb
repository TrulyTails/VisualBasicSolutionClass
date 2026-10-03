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
        boxAdultSales = New GroupBox()
        lblAdltTicketsSold = New Label()
        lblAdltPricePerTicket = New Label()
        txtAdltTicketsSold = New TextBox()
        txtAdltPricePerTicket = New TextBox()
        boxChldTicketSales = New GroupBox()
        lblChldTicketSold = New Label()
        lblChldTicketSales = New Label()
        txtChldTicketsSold = New TextBox()
        txtChldPricePerTicket = New TextBox()
        boxGrossTicketRevenu = New GroupBox()
        lblTotalGrossRevOUTPUT = New Label()
        lblGrossChldTicketSalesOUTPUT = New Label()
        lblGrossAdultTicketSalesOUTPUT = New Label()
        lblTotalGrossRev = New Label()
        lblGrossChldTicketSales = New Label()
        lblGrossAdultTicketSales = New Label()
        boxNetRev = New GroupBox()
        lblTotalNetRevOUTPUT = New Label()
        lblNetChildSalesOUTPUT = New Label()
        lblNetAdltTicketSalesOUTPUT = New Label()
        lblTotalNetRev = New Label()
        lblNetChildSales = New Label()
        lblNetAdltTicketSales = New Label()
        btnCalc = New Button()
        btnClear = New Button()
        btnExit = New Button()
        boxAdultSales.SuspendLayout()
        boxChldTicketSales.SuspendLayout()
        boxGrossTicketRevenu.SuspendLayout()
        boxNetRev.SuspendLayout()
        SuspendLayout()
        ' 
        ' boxAdultSales
        ' 
        boxAdultSales.Controls.Add(lblAdltTicketsSold)
        boxAdultSales.Controls.Add(lblAdltPricePerTicket)
        boxAdultSales.Controls.Add(txtAdltTicketsSold)
        boxAdultSales.Controls.Add(txtAdltPricePerTicket)
        boxAdultSales.Location = New Point(45, 12)
        boxAdultSales.Name = "boxAdultSales"
        boxAdultSales.Size = New Size(314, 174)
        boxAdultSales.TabIndex = 0
        boxAdultSales.TabStop = False
        boxAdultSales.Text = "Adult Ticket Sales"
        ' 
        ' lblAdltTicketsSold
        ' 
        lblAdltTicketsSold.AutoSize = True
        lblAdltTicketsSold.Location = New Point(57, 117)
        lblAdltTicketsSold.Name = "lblAdltTicketsSold"
        lblAdltTicketsSold.Size = New Size(88, 20)
        lblAdltTicketsSold.TabIndex = 3
        lblAdltTicketsSold.Text = "Tickets Sold"
        ' 
        ' lblAdltPricePerTicket
        ' 
        lblAdltPricePerTicket.AutoSize = True
        lblAdltPricePerTicket.Location = New Point(21, 49)
        lblAdltPricePerTicket.Name = "lblAdltPricePerTicket"
        lblAdltPricePerTicket.Size = New Size(128, 20)
        lblAdltPricePerTicket.TabIndex = 2
        lblAdltPricePerTicket.Text = "Price Per Ticket   $"
        ' 
        ' txtAdltTicketsSold
        ' 
        txtAdltTicketsSold.Location = New Point(151, 117)
        txtAdltTicketsSold.Name = "txtAdltTicketsSold"
        txtAdltTicketsSold.Size = New Size(114, 27)
        txtAdltTicketsSold.TabIndex = 1
        ' 
        ' txtAdltPricePerTicket
        ' 
        txtAdltPricePerTicket.Location = New Point(151, 46)
        txtAdltPricePerTicket.Name = "txtAdltPricePerTicket"
        txtAdltPricePerTicket.Size = New Size(114, 27)
        txtAdltPricePerTicket.TabIndex = 0
        ' 
        ' boxChldTicketSales
        ' 
        boxChldTicketSales.Controls.Add(lblChldTicketSold)
        boxChldTicketSales.Controls.Add(lblChldTicketSales)
        boxChldTicketSales.Controls.Add(txtChldTicketsSold)
        boxChldTicketSales.Controls.Add(txtChldPricePerTicket)
        boxChldTicketSales.Location = New Point(431, 12)
        boxChldTicketSales.Name = "boxChldTicketSales"
        boxChldTicketSales.Size = New Size(314, 174)
        boxChldTicketSales.TabIndex = 1
        boxChldTicketSales.TabStop = False
        boxChldTicketSales.Text = "Child Ticket Sales"
        ' 
        ' lblChldTicketSold
        ' 
        lblChldTicketSold.AutoSize = True
        lblChldTicketSold.Location = New Point(44, 117)
        lblChldTicketSold.Name = "lblChldTicketSold"
        lblChldTicketSold.Size = New Size(88, 20)
        lblChldTicketSold.TabIndex = 3
        lblChldTicketSold.Text = "Tickets Sold"
        ' 
        ' lblChldTicketSales
        ' 
        lblChldTicketSales.AutoSize = True
        lblChldTicketSales.Location = New Point(14, 49)
        lblChldTicketSales.Name = "lblChldTicketSales"
        lblChldTicketSales.Size = New Size(124, 20)
        lblChldTicketSales.TabIndex = 2
        lblChldTicketSales.Text = "Price Per Ticket  $"
        ' 
        ' txtChldTicketsSold
        ' 
        txtChldTicketsSold.Location = New Point(138, 117)
        txtChldTicketsSold.Name = "txtChldTicketsSold"
        txtChldTicketsSold.Size = New Size(114, 27)
        txtChldTicketsSold.TabIndex = 1
        ' 
        ' txtChldPricePerTicket
        ' 
        txtChldPricePerTicket.Location = New Point(140, 46)
        txtChldPricePerTicket.Name = "txtChldPricePerTicket"
        txtChldPricePerTicket.Size = New Size(114, 27)
        txtChldPricePerTicket.TabIndex = 0
        ' 
        ' boxGrossTicketRevenu
        ' 
        boxGrossTicketRevenu.Controls.Add(lblTotalGrossRevOUTPUT)
        boxGrossTicketRevenu.Controls.Add(lblGrossChldTicketSalesOUTPUT)
        boxGrossTicketRevenu.Controls.Add(lblGrossAdultTicketSalesOUTPUT)
        boxGrossTicketRevenu.Controls.Add(lblTotalGrossRev)
        boxGrossTicketRevenu.Controls.Add(lblGrossChldTicketSales)
        boxGrossTicketRevenu.Controls.Add(lblGrossAdultTicketSales)
        boxGrossTicketRevenu.Location = New Point(45, 215)
        boxGrossTicketRevenu.Name = "boxGrossTicketRevenu"
        boxGrossTicketRevenu.Size = New Size(314, 174)
        boxGrossTicketRevenu.TabIndex = 2
        boxGrossTicketRevenu.TabStop = False
        boxGrossTicketRevenu.Text = "Gross Ticket Revenue"
        ' 
        ' lblTotalGrossRevOUTPUT
        ' 
        lblTotalGrossRevOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTotalGrossRevOUTPUT.Location = New Point(151, 123)
        lblTotalGrossRevOUTPUT.Name = "lblTotalGrossRevOUTPUT"
        lblTotalGrossRevOUTPUT.Size = New Size(114, 30)
        lblTotalGrossRevOUTPUT.TabIndex = 5
        lblTotalGrossRevOUTPUT.Text = "OUTPUT"
        ' 
        ' lblGrossChldTicketSalesOUTPUT
        ' 
        lblGrossChldTicketSalesOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblGrossChldTicketSalesOUTPUT.Location = New Point(151, 78)
        lblGrossChldTicketSalesOUTPUT.Name = "lblGrossChldTicketSalesOUTPUT"
        lblGrossChldTicketSalesOUTPUT.Size = New Size(114, 30)
        lblGrossChldTicketSalesOUTPUT.TabIndex = 4
        lblGrossChldTicketSalesOUTPUT.Text = "OUTPUT"
        ' 
        ' lblGrossAdultTicketSalesOUTPUT
        ' 
        lblGrossAdultTicketSalesOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblGrossAdultTicketSalesOUTPUT.Location = New Point(151, 34)
        lblGrossAdultTicketSalesOUTPUT.Name = "lblGrossAdultTicketSalesOUTPUT"
        lblGrossAdultTicketSalesOUTPUT.Size = New Size(114, 30)
        lblGrossAdultTicketSalesOUTPUT.TabIndex = 3
        lblGrossAdultTicketSalesOUTPUT.Text = "OUTPUT"
        ' 
        ' lblTotalGrossRev
        ' 
        lblTotalGrossRev.AutoSize = True
        lblTotalGrossRev.Location = New Point(3, 125)
        lblTotalGrossRev.Name = "lblTotalGrossRev"
        lblTotalGrossRev.Size = New Size(142, 20)
        lblTotalGrossRev.TabIndex = 2
        lblTotalGrossRev.Text = "Total Gross Revenue"
        ' 
        ' lblGrossChldTicketSales
        ' 
        lblGrossChldTicketSales.AutoSize = True
        lblGrossChldTicketSales.Location = New Point(21, 78)
        lblGrossChldTicketSales.Name = "lblGrossChldTicketSales"
        lblGrossChldTicketSales.Size = New Size(124, 20)
        lblGrossChldTicketSales.TabIndex = 1
        lblGrossChldTicketSales.Text = "Child Ticket Sales"
        ' 
        ' lblGrossAdultTicketSales
        ' 
        lblGrossAdultTicketSales.AutoSize = True
        lblGrossAdultTicketSales.Location = New Point(19, 34)
        lblGrossAdultTicketSales.Name = "lblGrossAdultTicketSales"
        lblGrossAdultTicketSales.Size = New Size(126, 20)
        lblGrossAdultTicketSales.TabIndex = 0
        lblGrossAdultTicketSales.Text = "Adult Ticket Sales"
        ' 
        ' boxNetRev
        ' 
        boxNetRev.Controls.Add(lblTotalNetRevOUTPUT)
        boxNetRev.Controls.Add(lblNetChildSalesOUTPUT)
        boxNetRev.Controls.Add(lblNetAdltTicketSalesOUTPUT)
        boxNetRev.Controls.Add(lblTotalNetRev)
        boxNetRev.Controls.Add(lblNetChildSales)
        boxNetRev.Controls.Add(lblNetAdltTicketSales)
        boxNetRev.Location = New Point(431, 215)
        boxNetRev.Name = "boxNetRev"
        boxNetRev.Size = New Size(314, 174)
        boxNetRev.TabIndex = 3
        boxNetRev.TabStop = False
        boxNetRev.Text = "Net Ticket Revenue"
        ' 
        ' lblTotalNetRevOUTPUT
        ' 
        lblTotalNetRevOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblTotalNetRevOUTPUT.Location = New Point(140, 124)
        lblTotalNetRevOUTPUT.Name = "lblTotalNetRevOUTPUT"
        lblTotalNetRevOUTPUT.Size = New Size(114, 30)
        lblTotalNetRevOUTPUT.TabIndex = 6
        lblTotalNetRevOUTPUT.Text = "OUTPUT"
        ' 
        ' lblNetChildSalesOUTPUT
        ' 
        lblNetChildSalesOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblNetChildSalesOUTPUT.Location = New Point(140, 81)
        lblNetChildSalesOUTPUT.Name = "lblNetChildSalesOUTPUT"
        lblNetChildSalesOUTPUT.Size = New Size(114, 30)
        lblNetChildSalesOUTPUT.TabIndex = 5
        lblNetChildSalesOUTPUT.Text = "OUTPUT"
        ' 
        ' lblNetAdltTicketSalesOUTPUT
        ' 
        lblNetAdltTicketSalesOUTPUT.BorderStyle = BorderStyle.Fixed3D
        lblNetAdltTicketSalesOUTPUT.Location = New Point(140, 38)
        lblNetAdltTicketSalesOUTPUT.Name = "lblNetAdltTicketSalesOUTPUT"
        lblNetAdltTicketSalesOUTPUT.Size = New Size(114, 30)
        lblNetAdltTicketSalesOUTPUT.TabIndex = 4
        lblNetAdltTicketSalesOUTPUT.Text = "OUTPUT"
        ' 
        ' lblTotalNetRev
        ' 
        lblTotalNetRev.AutoSize = True
        lblTotalNetRev.Location = New Point(6, 124)
        lblTotalNetRev.Name = "lblTotalNetRev"
        lblTotalNetRev.Size = New Size(134, 20)
        lblTotalNetRev.TabIndex = 2
        lblTotalNetRev.Text = "Total Net Revenue "
        ' 
        ' lblNetChildSales
        ' 
        lblNetChildSales.AutoSize = True
        lblNetChildSales.Location = New Point(8, 81)
        lblNetChildSales.Name = "lblNetChildSales"
        lblNetChildSales.Size = New Size(124, 20)
        lblNetChildSales.TabIndex = 1
        lblNetChildSales.Text = "Child Ticket Sales"
        ' 
        ' lblNetAdltTicketSales
        ' 
        lblNetAdltTicketSales.AutoSize = True
        lblNetAdltTicketSales.Location = New Point(8, 38)
        lblNetAdltTicketSales.Name = "lblNetAdltTicketSales"
        lblNetAdltTicketSales.Size = New Size(126, 20)
        lblNetAdltTicketSales.TabIndex = 0
        lblNetAdltTicketSales.Text = "Adult Ticket Sales"
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(126, 412)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(132, 47)
        btnCalc.TabIndex = 4
        btnCalc.Text = "Calculate"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(327, 412)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(132, 47)
        btnClear.TabIndex = 5
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(507, 412)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(131, 47)
        btnExit.TabIndex = 6
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(856, 517)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalc)
        Controls.Add(boxAdultSales)
        Controls.Add(boxGrossTicketRevenu)
        Controls.Add(boxChldTicketSales)
        Controls.Add(boxNetRev)
        Name = "Form1"
        Text = "Form1"
        boxAdultSales.ResumeLayout(False)
        boxAdultSales.PerformLayout()
        boxChldTicketSales.ResumeLayout(False)
        boxChldTicketSales.PerformLayout()
        boxGrossTicketRevenu.ResumeLayout(False)
        boxGrossTicketRevenu.PerformLayout()
        boxNetRev.ResumeLayout(False)
        boxNetRev.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents boxAdultSales As GroupBox
    Friend WithEvents boxChldTicketSales As GroupBox
    Friend WithEvents boxGrossTicketRevenu As GroupBox
    Friend WithEvents boxNetRev As GroupBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtAdltTicketsSold As TextBox
    Friend WithEvents txtAdltPricePerTicket As TextBox
    Friend WithEvents txtChldTicketsSold As TextBox
    Friend WithEvents txtChldPricePerTicket As TextBox
    Friend WithEvents lblTotalGrossRevOUTPUT As Label
    Friend WithEvents lblGrossChldTicketSalesOUTPUT As Label
    Friend WithEvents lblGrossAdultTicketSalesOUTPUT As Label
    Friend WithEvents lblTotalGrossRev As Label
    Friend WithEvents lblGrossChldTicketSales As Label
    Friend WithEvents lblGrossAdultTicketSales As Label
    Friend WithEvents lblTotalNetRevOUTPUT As Label
    Friend WithEvents lblNetChildSalesOUTPUT As Label
    Friend WithEvents lblNetAdltTicketSalesOUTPUT As Label
    Friend WithEvents lblTotalNetRev As Label
    Friend WithEvents lblNetChildSales As Label
    Friend WithEvents lblNetAdltTicketSales As Label
    Friend WithEvents lblAdltTicketsSold As Label
    Friend WithEvents lblAdltPricePerTicket As Label
    Friend WithEvents lblChldTicketSold As Label
    Friend WithEvents lblChldTicketSales As Label

End Class
