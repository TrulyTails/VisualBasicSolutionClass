Public Class Form1

    Dim milesDriven As Decimal
    Dim gallonsTotal As Decimal
    Dim mpg As Decimal




    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub



    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        mpg = milesDriven / gallonsTotal

        lblOutput.Text = mpg.ToString("F2")
    End Sub

    Private Sub txtGallonsTotal_TextChanged(sender As Object, e As EventArgs) Handles txtGallonsTotal.TextChanged
        gallonsTotal = txtGallonsTotal.Text
    End Sub

    Private Sub txtMilesDriven_TextChanged(sender As Object, e As EventArgs) Handles txtMilesDriven.TextChanged
        milesDriven = txtMilesDriven.Text
    End Sub
End Class
