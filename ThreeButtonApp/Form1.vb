Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btn_first.Click
        lblMainText.Text = "First Button Words"
    End Sub

    Private Sub lblMainText_Click(sender As Object, e As EventArgs) Handles lblMainText.Click

    End Sub

    Private Sub btn_second_Click(sender As Object, e As EventArgs) Handles btn_second.Click
        lblMainText.Text = "Second Button Words"

    End Sub

    Private Sub btn_third_Click(sender As Object, e As EventArgs) Handles btn_third.Click
        lblMainText.Text = "Third Button Words"

    End Sub

    Private Sub btnExt_Click(sender As Object, e As EventArgs) Handles btnExt.Click
        Me.Close()

    End Sub
End Class
