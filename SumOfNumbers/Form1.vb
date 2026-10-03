Public Class Form1

    Dim strInputMaxValue As String
    Dim intInputMaxValue As Integer
    Dim intOutput As Integer


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        strInputMaxValue = InputBox("Enter a positive integer to be used as the maximum value", "Enter a number")
        Dim intCount As Integer

        If Integer.TryParse(strInputMaxValue, intInputMaxValue) Then

            For intCount = 1 To intInputMaxValue
                intOutput += intCount
            Next
            MessageBox.Show("The sum of 1 through " & intInputMaxValue & " is " & intOutput)

            ' TODO: Add loop here
        Else MessageBox.Show("Invalid input")

        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
