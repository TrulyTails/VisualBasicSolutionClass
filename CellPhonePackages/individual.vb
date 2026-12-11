Public Class individual

    ' Call packages
    Const P_800 As Decimal = 45.0
    Const P_1500 As Decimal = 65.0
    Const P_UNLIMITED As Decimal = 99.0

    ' Email / texting
    Const EMAIL As Decimal = 25.0
    Const TEXTING As Decimal = 10.0

    'Phone models
    Const MODEL_100 As Decimal = 29.95
    Const MODEL_110 As Decimal = 49.95
    Const MODEL_200 As Decimal = 99.95

    'sales tax
    Const SALES_TAX As Decimal = 0.06D

    'vars inteded for all outputs
    Dim phoneSubTotal As Decimal
    Dim tax As Decimal
    Dim phoneTotal As Decimal
    Dim options As Decimal
    Dim packageCharge As Decimal
    Dim monthlyTotal As Decimal



    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Application.Exit()
    End Sub

    ' phone selection price

    Private Sub phoneModel_CheckedChanged(sender As Object, e As EventArgs) Handles rad100.CheckedChanged, rad110.CheckedChanged, rad200.CheckedChanged

        Select Case True
            Case rad100.Checked

                phoneSubTotal = MODEL_100

            Case rad110.Checked

                phoneSubTotal = MODEL_110

            Case rad200.Checked

                phoneSubTotal = MODEL_200

        End Select



        tax = phoneSubTotal * SALES_TAX

        phoneTotal = phoneSubTotal + tax

    End Sub


    Private Sub packages_CheckedChanged(sender As Object, e As EventArgs) Handles rad800.CheckedChanged, rad1800.CheckedChanged, radUnlimited.CheckedChanged
        Dim packageSelectedPrice As Decimal

        Select Case True
            Case rad800.Checked

                packageSelectedPrice = P_800

            Case rad1800.Checked

                packageSelectedPrice = P_1500

            Case radUnlimited.Checked

                packageSelectedPrice = P_UNLIMITED

        End Select

        packageCharge = packageSelectedPrice
    End Sub

    Private Sub optionsSelected(sender As Object, e As EventArgs) Handles chkEmail.CheckedChanged, chkText.CheckedChanged

        options = 0D

        If chkEmail.Checked Then
            options += EMAIL
        End If

        If chkText.Checked Then
            options += TEXTING
        End If

    End Sub

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click



        monthlyTotal = options + packageCharge


        ' update labels
        lblPhoneSubOUTPUT.Text = phoneSubTotal.ToString("C")
        lblTaxOUTPUT.Text = tax.ToString("C")
        lblPhoneTotalOUTPUT.Text = phoneTotal.ToString("C")
        lblOptionsOUTPUT.Text = options.ToString("C")
        lblPackageChargeOUTPUT.Text = packageCharge.ToString("C")
        lblTotalMonthOUTPUT.Text = monthlyTotal.ToString("C")


    End Sub

    Private Sub individual_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'label clear
        lblPhoneSubOUTPUT.Text = ""
        lblTaxOUTPUT.Text = ""
        lblPhoneTotalOUTPUT.Text = ""
        lblOptionsOUTPUT.Text = ""
        lblPackageChargeOUTPUT.Text = ""
        lblTotalMonthOUTPUT.Text = ""
    End Sub



    ' phone total = model + tax
    ' sub total = model
End Class