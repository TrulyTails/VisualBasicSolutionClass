Imports System.Net.Security
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Const DAY_COST As Integer = 350

    Dim intDays As Integer
    Dim decMedication As Decimal
    Dim decSurgical As Decimal
    Dim decLabFees As Decimal
    Dim decRehab As Decimal

    Dim decTotalMisc As Decimal
    Dim decTotal As Decimal
    Dim decDayTotalCost As Decimal

    Dim isValid As Boolean
    Private Sub lblExit_Click(sender As Object, e As EventArgs) Handles lblExit.Click
        Application.Exit()
    End Sub



    Private Sub textBoxInputs() Handles txtDays.TextChanged, txtLabFees.TextChanged, txtMedication.TextChanged, txtRehab.TextChanged, txtSurgical.TextChanged

        If validation() = False Then
            lblError.Visible = True
        Else
            lblError.Visible = False
            lblError.Text = String.Empty
        End If



    End Sub



    Function DayTotal(ByVal intDayCount) As Integer
        decDayTotalCost = DAY_COST * intDayCount
        Return decDayTotalCost
    End Function

    Function MiscChargers(ByVal decMedication As Decimal, ByVal decSurgical As Decimal, ByVal decLabFees As Decimal, ByVal decRehab As Decimal) As Decimal
        decTotalMisc = decMedication + decSurgical + decLabFees + decRehab
        Return decTotalMisc
    End Function

    Function totalCharges() As Integer
        decTotal = decTotalMisc + decDayTotalCost
        Return decTotal
    End Function


    ' return false if the numbers are less than 0 or if tryparse decimal fails
    Function validation() As Boolean

        If Not Integer.TryParse(txtDays.Text, intDays) Or intDays < 0 Then
            lblError.Text = "Invalid Day amount."
            Return False
        End If

        If Not Decimal.TryParse(txtMedication.Text, decMedication) Then
            lblError.Text = "Invalid Medication amount."
            Return False
        End If

        If Not Decimal.TryParse(txtSurgical.Text, decSurgical) Then

            lblError.Text = "Invalid Surgical cost amount."
            Return False
        End If

        If Not Decimal.TryParse(txtLabFees.Text, decLabFees) Then
            lblError.Text = "Invalid Lab Fee amount."
            Return False
        End If

        If Not Decimal.TryParse(txtRehab.Text, decRehab) Then

            lblError.Text = "Invalid Rehab amount."
            Return False
        End If

        lblError.Text = String.Empty
        Return True
    End Function

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblError.Text = String.Empty
        lblTotalOUTPUT.Text = String.Empty
    End Sub

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click


        If validation() = True Then
            DayTotal(intDays)
            MiscChargers(decLabFees, decMedication, decRehab, decSurgical)

            lblTotalOUTPUT.Text = Format(totalCharges(), "C")

        Else
            MessageBox.Show("Invalid input type")
        End If
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtDays.Clear()
        txtLabFees.Clear()
        txtMedication.Clear()
        txtRehab.Clear()
        txtSurgical.Clear()
    End Sub
End Class
