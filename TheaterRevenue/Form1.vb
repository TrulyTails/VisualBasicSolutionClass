Public Class Form1

    ' Price is Price Per Ticket
    ' Sold is tickets sold

    Dim AdltPrice As Decimal
    Dim AdltSold As Decimal
    Dim AdltGross As Decimal
    Dim AdltNet As Decimal

    Dim TotalGross As Decimal
    Dim TotalNet As Decimal

    Dim ChldPrice As Decimal
    Dim ChldSold As Decimal
    Dim ChldGross As Decimal
    Dim ChldNet As Decimal

    Const NET_PRECENTAGE As Decimal = 0.2D


    ' Known Bug: Calculation size can be too big causing the program to crash

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Gross outputs
        lblGrossAdultTicketSalesOUTPUT.Text = ""
        lblGrossChldTicketSalesOUTPUT.Text = ""
        lblTotalGrossRevOUTPUT.Text = ""

        'Net outputs
        lblNetAdltTicketSalesOUTPUT.Text = ""
        lblNetChildSalesOUTPUT.Text = ""
        lblTotalNetRevOUTPUT.Text = ""
    End Sub

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click

        ' Only run the calc if eacg field was parsed as a decimal value character
        If Decimal.TryParse(txtAdltPricePerTicket.Text, AdltPrice) AndAlso
           Decimal.TryParse(txtAdltTicketsSold.Text, AdltSold) AndAlso
           Decimal.TryParse(txtChldPricePerTicket.Text, ChldPrice) AndAlso
           Decimal.TryParse(txtChldTicketsSold.Text, ChldSold) Then

            ' Gross calculations
            AdltGross = AdltPrice * AdltSold
            ChldGross = ChldPrice * ChldSold
            TotalGross = ChldGross + AdltGross

            ' Net Calculations
            AdltNet = AdltGross * NET_PRECENTAGE
            ChldNet = ChldGross * NET_PRECENTAGE
            TotalNet = TotalGross * NET_PRECENTAGE


            ' Output updates
            lblGrossAdultTicketSalesOUTPUT.Text = AdltGross
            lblGrossChldTicketSalesOUTPUT.Text = ChldGross
            lblTotalGrossRevOUTPUT.Text = TotalGross

            lblNetAdltTicketSalesOUTPUT.Text = AdltNet
            lblNetChildSalesOUTPUT.Text = ChldNet
            lblTotalNetRevOUTPUT.Text = TotalNet
        Else MessageBox.Show("Invalude input to calculate detected.")
        End If


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ' Clear text boxes
        txtAdltPricePerTicket.Clear()
        txtAdltTicketsSold.Clear()
        txtChldPricePerTicket.Clear()
        txtChldTicketsSold.Clear()

        'Clear labels that handle output
        lblGrossAdultTicketSalesOUTPUT.Text = ""
        lblGrossChldTicketSalesOUTPUT.Text = ""
        lblNetAdltTicketSalesOUTPUT.Text = ""
        lblNetChildSalesOUTPUT.Text = ""
        lblTotalGrossRevOUTPUT.Text = ""
        lblTotalNetRevOUTPUT.Text = ""

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub txtAdltPricePerTicket_TextChanged(sender As Object, e As EventArgs) Handles txtAdltPricePerTicket.TextChanged
        Decimal.TryParse(txtAdltPricePerTicket.Text, AdltPrice)
    End Sub

    Private Sub txtAdltTicketsSold_TextChanged(sender As Object, e As EventArgs) Handles txtAdltTicketsSold.TextChanged
        Decimal.TryParse(txtAdltTicketsSold.Text, AdltSold)
    End Sub

    Private Sub txtChldPricePerTicket_TextChanged(sender As Object, e As EventArgs) Handles txtChldPricePerTicket.TextChanged
        Decimal.TryParse(txtChldPricePerTicket.Text, ChldPrice)

    End Sub

    Private Sub txtChldTicketsSold_TextChanged(sender As Object, e As EventArgs) Handles txtChldTicketsSold.TextChanged
        Decimal.TryParse(txtChldTicketsSold.Text, ChldSold)

    End Sub


End Class
