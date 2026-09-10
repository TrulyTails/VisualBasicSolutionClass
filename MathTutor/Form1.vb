Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblMathProblem.Click

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnAnswer.Click
        lblMathProblem.Text = "18 + 64 = 82"
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
