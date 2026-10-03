Public Class Form1

    Dim decTAX_RATE As Decimal
    Dim decTotalPrice As Decimal
    Dim decRetailPrice As Decimal

    Dim intSelection As Integer
    Dim intY As Integer

    ' PG 369-370
    ' 3
    Private Sub alg3()
        Dim strUserInput As String = InputBox("Enter number", "Provide a value")
        Dim intNumber As Integer
        Dim intResult As Integer
        intNumber = CInt(strUserInput)

        Do
            intNumber *= 10
            intResult = intNumber
        Loop While (intResult < 100)
    End Sub

    ' 4
    Private Sub alg4()

        Dim intX As Integer
        Dim intY As Integer
        Dim intZ As Integer

        Dim intI As Integer = 0
        Dim strInput As String

        Do While (intI < 2)
            ' first run i is 0
            If intI = 0 Then
                ' get an input
                strInput = InputBox("Enter the first number")
                ' if the input is valid then add one to i
                If Integer.TryParse(strInput, intX) Then
                    intI += 1
                Else MessageBox.Show("Invalid input")
                End If
                'Main if, i is no longer == 0 we get to the Y input
            Else
                ' prompt for 2nd number
                strInput = InputBox("Enter another number")
                ' valid input +1 to i again. should end the do while loop.
                If Integer.TryParse(strInput, intY) Then
                    intI += 1
                Else MessageBox.Show("Invalid input")

                End If
            End If
        Loop
        ' finish two input boxes for two different inputs X and Y...

        intZ = intX + intY
        intZ.ToString()
        MessageBox.Show(intZ)


    End Sub


    ' 7
    Private Sub alg7()
        Dim intX As Integer
        Dim strInput As String
        intX = 1

        Do
            strInput = InputBox("Enter a number")
            intX = CInt(strInput)
        Loop While (intX > 0)
    End Sub


    ' 8
    Private Sub alg8()
        Dim strInput As String = String.Empty
        Do Until strInput.ToUpper = "Y"
            strInput = InputBox("Are you sure you want to quit?")
        Loop
    End Sub

    ' 9
    Private Sub alg9()

        For i = 1 To 50
            ' lstOutput.Items.Add(intCount)
            '   intCount += 1
        Next i


    End Sub


    ' 10
    Private Sub alg10()

        '  For intX = 50 To 0 Step −1
        ' lstOutput.Items.Add(intX)
        ' Next

        Dim intX As Integer = 50
        Do While intX > 0
            '    lstOutput.Items.Add(intX)
            intX -= 1
        Loop

        '  intCount = 0
        '  Do While intCount < 50
        '    lstOutput.Items.Add(intCount)
        '    intCount += 1
        ' Loop
    End Sub


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblTotal.Text = String.Empty
        decTAX_RATE = 0.07D



    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnCalcSale_Click.Click
        alg4()

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblPrompt.Click

    End Sub

    Private Sub txtRetailPrice_TextChanged(sender As Object, e As EventArgs) Handles txtRetailPrice.TextChanged
    End Sub

    Private Sub lblStatus_Click(sender As Object, e As EventArgs) Handles lblStatus.Click

    End Sub
End Class
