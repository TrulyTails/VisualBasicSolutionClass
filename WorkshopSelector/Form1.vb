Public Class Form1
    ' workshop prices
    Const INT_STRESS_COST As Integer = 595        '3
    Const INT_TIME_COST As Integer = 695          '3
    Const INT_SUPERVISION_COST As Integer = 995   '3
    Const INT_NEGOTIATION_COST As Integer = 1295  '5
    Const INT_INTERVIEW_COST As Integer = 395     '5

    ' workshop days
    Const INT_STRESS_DAYS As Integer = 3
    Const INT_TIME_DAYS As Integer = 3
    Const INT_SUPERVISION_DAYS As Integer = 3
    Const INT_NEGOTIATION_DAYS As Integer = 5
    Const INT_INTERVIEW_DAYS As Integer = 1

    'location cost
    Const AUSTIN As Integer = 95
    Const CHICAGO As Integer = 125
    Const DALLAS As Integer = 110
    Const ORLANDO As Integer = 100
    Const PHOENIX As Integer = 92
    Const RALEIGH As Integer = 90

    Dim decTotal As Decimal


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblOUTPUT.Text = String.Empty

    End Sub



    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click

        If lstbLocation.SelectedIndex <> -1 And lstbWorkshop.SelectedIndex <> -1 Then

            lblOUTPUT.Text = decTotal.ToString("C")
        Else
            MessageBox.Show("Be sure to select both a workshop and location..")
        End If

    End Sub



    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstbWorkshop.SelectedIndexChanged

    End Sub





    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnAddWork_Click(sender As Object, e As EventArgs) Handles btnAddWork.Click
        Dim intCost As Integer = 0
        Dim intDays As Integer = 0
        Dim intRate As Integer = 0

        If lstbLocation.SelectedIndex <> -1 And lstbWorkshop.SelectedIndex <> -1 Then

            'days duration
            Select Case lstbWorkshop.SelectedIndex
                Case 0 'Stress
                    intCost = INT_STRESS_COST
                    intDays = INT_STRESS_DAYS

                Case 1 'Time
                    intCost = INT_TIME_COST
                    intDays = INT_TIME_DAYS

                Case 2 'Supervision
                    intCost = INT_SUPERVISION_COST
                    intDays = INT_SUPERVISION_DAYS

                Case 3 'Negotiation
                    intCost = INT_NEGOTIATION_COST
                    intDays = INT_NEGOTIATION_DAYS

                Case 4 'Interview
                    intCost = INT_INTERVIEW_COST
                    intDays = INT_INTERVIEW_DAYS

            End Select


            ' COST from location
            Select Case lstbLocation.SelectedIndex
                Case 0 'Aust
                    intRate = AUSTIN
                Case 1 'Chic
                    intRate = CHICAGO
                Case 2 'Dal
                    intRate = DALLAS
                Case 3 'Orl
                    intRate = ORLANDO
                Case 4 'Ph
                    intRate = PHOENIX
                Case 5 'Ral
                    intRate = RALEIGH

            End Select

            decTotal = 0
            lstbItemized.Items.Clear()

            'loop through x amount of days to output the cost of each day in box3 (lstbItemized)
            Dim decLodgingTotal = 0
            lstbItemized.Items.Add("Workshop Cost: " & intCost.ToString("C"))
            For IntDayCounter As Integer = 1 To intDays
                lstbItemized.Items.Add("Lodging Day " & IntDayCounter.ToString() & " Cost: " & intRate.ToString("C"))
                decLodgingTotal += intRate

            Next




            ' bring the total lodging rate together
            Dim decLodgingCost As Decimal = intCost + (intDays * intRate)

            decTotal += decLodgingCost

        Else
            MessageBox.Show("Be sure to select both a workshop and location..")
        End If


    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        decTotal = 0
        lstbItemized.Items.Clear()
        lblOUTPUT.Text = String.Empty
        lstbLocation.SelectedIndex = -1
        lstbWorkshop.SelectedIndex = -1
    End Sub
End Class
