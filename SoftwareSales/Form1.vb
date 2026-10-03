Public Class Form1


    Dim subCost As Integer
    Dim featureCost As Integer

    Dim total As Integer

    ' cost consts
    Const YEARLY As Integer = 5000
    Const ONE_TIME As Integer = 20000
    ' feature consts
    Const TECH_SUPPORT As Integer = 3500
    Const TRAINING As Integer = 2000
    Const CLOUD As Integer = 300





    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSoftwareCostOUTPUT.Text = String.Empty
        lblCostFeaturesOUTPUT.Text = String.Empty
        lblTotalOUTPUT.Text = String.Empty

    End Sub

    Private Sub cbTechSupport_CheckedChanged(sender As Object, e As EventArgs) Handles cbTechSupport.CheckedChanged
        If cbTechSupport.Checked Then
            featureCost += TECH_SUPPORT
        End If
    End Sub

    Private Sub cbTraining_CheckedChanged(sender As Object, e As EventArgs) Handles cbTraining.CheckedChanged
        If cbTraining.Checked Then
            featureCost += TRAINING
        End If
    End Sub

    Private Sub cbCloud_CheckedChanged(sender As Object, e As EventArgs) Handles cbCloud.CheckedChanged
        If cbCloud.Checked Then
            featureCost += CLOUD
        End If
    End Sub



    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        ' yearly or one time- Radio buttons
        If rbtnYearly.Checked Then
            subCost = YEARLY
        Else
            subCost = ONE_TIME
        End If

        ' Features- Check Boxes


        lblCostFeaturesOUTPUT.Text = featureCost.ToString("C")
        lblSoftwareCostOUTPUT.Text = subCost.ToString("C")

        total = featureCost + subCost
        lblTotalOUTPUT.Text = total.ToString("C")


    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        cbCloud.Checked = False
        cbTechSupport.Checked = False
        cbTraining.Checked = False

        rbtnOneTime.Checked = False
        rbtnYearly.Checked = False

        lblSoftwareCostOUTPUT.Text = String.Empty
        lblCostFeaturesOUTPUT.Text = String.Empty
        lblTotalOUTPUT.Text = String.Empty
    End Sub
End Class
