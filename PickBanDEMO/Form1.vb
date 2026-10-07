Public Class Form1
    Public strHome As String
    Public strAway As String

    Public Sub txtHome_TextChanged(sender As Object, e As EventArgs) Handles txtHome.TextChanged

    End Sub

    Public Sub txtAway_TextChanged(sender As Object, e As EventArgs) Handles txtAway.TextChanged

    End Sub



    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtHome.Text = String.Empty
        txtAway.Text = String.Empty
    End Sub



    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Public Sub btnCtn_Click(sender As Object, e As EventArgs) Handles btnCtn.Click

        If txtAway.Text <> "" Or txtHome.Text <> "" Then
            strHome = txtHome.Text
            strAway = txtAway.Text

            Dim nextForm As New Form2()
            nextForm.Show()
            Me.Hide()

        Else MessageBox.Show("Enter two team names!")
        End If
    End Sub
End Class
