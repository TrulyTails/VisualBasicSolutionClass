Imports System.Runtime.InteropServices.JavaScript.JSType
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Dim w1 As Decimal
    Dim w2 As Decimal
    Dim w3 As Decimal
    Dim w4 As Decimal
    Dim w5 As Decimal
    Dim sum As Decimal
    Dim avg As Decimal

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblOutput.Text = ""
    End Sub

    Private Sub ValidateAllInputs(sender As Object, e As EventArgs) Handles txtW1.TextChanged, txtW2.TextChanged, txtW3.TextChanged, txtW4.TextChanged, txtW5.TextChanged

        Dim w1Valid As Boolean = (txtW1.Text = "") OrElse Decimal.TryParse(txtW1.Text, w1)
        Dim w2Valid As Boolean = (txtW2.Text = "") OrElse Decimal.TryParse(txtW2.Text, w2)
        Dim w3Valid As Boolean = (txtW3.Text = "") OrElse Decimal.TryParse(txtW3.Text, w3)
        Dim w4Valid As Boolean = (txtW4.Text = "") OrElse Decimal.TryParse(txtW4.Text, w4)
        Dim w5Valid As Boolean = (txtW5.Text = "") OrElse Decimal.TryParse(txtW5.Text, w5)

        lblErr.Visible = Not (w1Valid And w2Valid And w3Valid And w4Valid And w5Valid)
    End Sub




    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click

        If txtW1.Text = "" Or txtW2.Text = "" Or txtW3.Text = "" Or txtW4.Text = "" Or txtW5.Text = "" Then
            MessageBox.Show("Blank Field Detected")
        End If

        If Decimal.TryParse(txtW1.Text, w1) AndAlso
           Decimal.TryParse(txtW2.Text, w2) AndAlso
           Decimal.TryParse(txtW3.Text, w3) AndAlso
           Decimal.TryParse(txtW4.Text, w4) AndAlso
           Decimal.TryParse(txtW5.Text, w5) Then

            sum = w1 + w2 + w3 + w4 + w5
            avg = sum / 5
            lblOutput.Text = avg.ToString

        Else MessageBox.Show("Please clear any non numerical characters")

        End If


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtW1.Clear()
        txtW2.Clear()
        txtW3.Clear()
        txtW4.Clear()
        txtW5.Clear()
        lblOutput.Text = ""
        txtW1.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub


End Class
