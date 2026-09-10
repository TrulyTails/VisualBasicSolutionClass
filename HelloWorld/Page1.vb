Public Class Page1
    Private Sub MyFirstApp_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnDisplayMessage_Click(sender As Object, e As EventArgs) Handles btnDisplayMessage.Click
        lblMessage.Text = "Hello World"
    End Sub
End Class
