Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_first.Click
        lblMainText.Text = "Left"
    End Sub

    Private Sub lblMainText_Click(sender As Object, e As EventArgs) Handles lblMainText.Click

    End Sub

    Private Sub btn_second_Click(sender As Object, e As EventArgs) Handles btn_second.Click
        lblMainText.Text = "Middle"

    End Sub

    Private Sub btn_third_Click(sender As Object, e As EventArgs) Handles btn_third.Click
        lblMainText.Text = "Right"

    End Sub

    Private Sub btnExt_Click(sender As Object, e As EventArgs) Handles btnExt.Click
        Me.Close()

    End Sub
End Class
