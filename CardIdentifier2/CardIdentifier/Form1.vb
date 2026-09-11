Public Class Form1
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        PictureBox1.Image = My.Resources._2_Diamonds
        lblCardReveal.Text = "2 of Diamonds!"

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        PictureBox2.Image = My.Resources.Jack_Clubs
        lblCardReveal.Text = "Jack of Clubs!"
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        PictureBox3.Image = My.Resources.Queen_Diamonds
        lblCardReveal.Text = "Queen of Diamonds!"
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        PictureBox4.Image = My.Resources._7_Clubs
        lblCardReveal.Text = "7 of Clubs!"
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        PictureBox5.Image = My.Resources.Ace_Spades
        lblCardReveal.Text = "Ace of Spades!"
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        PictureBox1.Image = My.Resources.Backface_Red
        PictureBox2.Image = My.Resources.Backface_Red
        PictureBox3.Image = My.Resources.Backface_Red
        PictureBox4.Image = My.Resources.Backface_Red
        PictureBox5.Image = My.Resources.Backface_Red
    End Sub
End Class
