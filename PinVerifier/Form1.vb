

Public Class Form1

    Dim intMinSubscript() As Integer = {7, 5, 0, 0, 6, 3, 4}
    Dim intMaxSubscript() As Integer = {9, 7, 4, 9, 9, 6, 8}

    Dim intCount As Integer


    Private Sub txtBoxTextChanged(sender As Object, e As EventArgs) Handles txtDigi1.TextChanged, txtDigi2.TextChanged, txtDigi3.TextChanged, txtDigi4.TextChanged, txtDigi5.TextChanged, txtDigi6.TextChanged, txtDigi7.TextChanged
        ' this was really fun to add and makes the app flow more cleanly. I'm sure it can be condense more

        If txtDigi1.Text.Length = 1 Then
            txtDigi2.Focus()
        End If

        If txtDigi2.Text.Length = 1 Then
            txtDigi3.Focus()
        End If

        If txtDigi3.Text.Length = 1 Then
            txtDigi4.Focus()
        End If

        If txtDigi4.Text.Length = 1 Then
            txtDigi5.Focus()
        End If

        If txtDigi5.Text.Length = 1 Then
            txtDigi6.Focus()
        End If

        If txtDigi6.Text.Length = 1 Then
            txtDigi7.Focus()
        End If

        If txtDigi7.Text.Length = 1 Then
            btnVerify.Focus()
        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtDigi1.Text = ""
        txtDigi2.Text = ""
        txtDigi3.Text = ""
        txtDigi4.Text = ""
        txtDigi5.Text = ""
        txtDigi6.Text = ""
        txtDigi7.Text = ""
        txtDigi1.Focus()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        Dim currentDigit As Integer
        Dim txtBoxesArray() As TextBox = {txtDigi1, txtDigi2, txtDigi3, txtDigi4, txtDigi5, txtDigi6, txtDigi7}
        Dim i As Integer
        Dim isValid = True

        For i = 0 To 6



            ' if the current text box is a valid number, number becomes currentDigit
            If Integer.TryParse(txtBoxesArray(i).Text, currentDigit) Then
                ' if current digit i is inbetween intMin i to IntMax i
                If currentDigit >= intMinSubscript(i) AndAlso currentDigit <= intMaxSubscript(i) Then
                Else
                    isValid = False
                    Exit For
                End If
            Else
                isValid = False
                Exit For
            End If
        Next

        If isValid Then
            MessageBox.Show("PIN is valid")
        Else
            MessageBox.Show("PIN is not valid")
        End If





    End Sub
End Class
