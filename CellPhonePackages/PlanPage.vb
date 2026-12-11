Imports System.Windows

Public Class PlanPage
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnIndividual_Click(sender As Object, e As EventArgs) Handles btnIndividual.Click
        Dim nextForm As New individual()
        nextForm.Show()
        Me.Hide()
    End Sub

    Private Sub btnFamily_Click(sender As Object, e As EventArgs) Handles btnFamily.Click
        Dim nextForm As New Family()
        nextForm.Show()
        Me.Hide()
    End Sub
End Class
