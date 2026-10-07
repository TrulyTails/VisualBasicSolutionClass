Public Class frmSidePick

    Public SelectedSide As String = ""


    Private Sub btnAttack_Click(sender As Object, e As EventArgs) Handles btnAttack.Click
        SelectedSide = "Attack"
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnDefend_Click(sender As Object, e As EventArgs) Handles btnDefend.Click
        SelectedSide = "Defend"
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub


End Class