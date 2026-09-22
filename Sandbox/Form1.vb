Public Class Form1

    Dim decTAX_RATE As Decimal
    Dim decTotalPrice As Decimal
    Dim decRetailPrice As Decimal




    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblTotal.Text = String.Empty
        decTAX_RATE = 0.07D


    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnCalcSale_Click.Click

        decRetailPrice = txtRetailPrice.Text

        decTotalPrice = decRetailPrice + (decRetailPrice * decTAX_RATE)

        lblTotal.Text = decTotalPrice

        Me.AcceptButton = btnCalcSale_Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblPrompt.Click

    End Sub

    Private Sub txtRetailPrice_TextChanged(sender As Object, e As EventArgs) Handles txtRetailPrice.TextChanged
    End Sub
End Class
