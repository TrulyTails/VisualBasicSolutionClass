Imports System.Net.Security

Public Class Form1
    Dim intFoodCal As Integer
    Dim intFatGrams As Integer
    Dim isValidInput As Boolean

    Dim calFromFat As Decimal
    Dim percOfFat As Decimal

    Const CAL_IN_FAT As Decimal = 9




    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblFatPercOUTPUT.Text = String.Empty
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblCalPrompt.Click

    End Sub

    Private Sub lblFatPercOUTPUT_Click(sender As Object, e As EventArgs) Handles lblFatPercOUTPUT.Click

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtCal.Text = String.Empty
        txtFat.Text = String.Empty
        lblFatPercOUTPUT.Text = String.Empty
    End Sub

    Public Sub inputValidationAll(send As Object, e As EventArgs) Handles txtCal.TextChanged, txtFat.TextChanged

        isValidInput = False

        If Integer.TryParse(txtCal.Text, intFoodCal) And Integer.TryParse(txtFat.Text, intFatGrams) Then
            If intFoodCal > 0 AndAlso intFatGrams >= 0 Then
                isValidInput = True
            End If
        End If

    End Sub

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        If isValidInput Then

            calFromFat = intFatGrams * CAL_IN_FAT

            If calFromFat > intFoodCal Then
                MessageBox.Show("Calories from fat cannot be greater than total calories")
                Exit Sub
            End If

            percOfFat = calFromFat / intFoodCal

            lblFatPercOUTPUT.Text = percOfFat.ToString("P")

            If percOfFat < 0.3D Then
                MessageBox.Show("This food is low in fat!")
            End If
        Else
                MessageBox.Show("Invalid input detected")
        End If
    End Sub
End Class
