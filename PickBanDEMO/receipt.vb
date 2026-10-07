Public Class receipt

    Private Sub receipt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load Map 1 Data
        lblHomeMap1Team.Text = Form2.Map1Picker & ":"
        lblHomeMap1.Text = "Map 1: " & Form2.Map1Name
        lblAwayMap1Side.Text = Form2.Map1SideString

        ' Load Map 2 Data
        lblAwayMap2Team.Text = Form2.Map2Picker & ":"
        lblAwayMap2.Text = "Map 2: " & Form2.Map2Name
        lblHomeMap2Side.Text = Form2.Map2SideString

        ' Load Map 3 (Decider) Data
        lblAwayMap3Team.Text = "Decider:"
        lblAwayMap3.Text = "Map 3: " & Form2.Map3Name

        ' Usually, the decider map doesn't have a side pick until later, so we can leave it as TBD or blank
        lblHomeMap3Side.Text = Form2.Map3SideString
    End Sub

    ' Creates the exact Java output you wanted and copies it to the clipboard
    Private Sub btnCopy_Click(sender As Object, e As EventArgs) Handles btnCopy.Click
        Dim strOutput As String = "=====================================================" & vbCrLf &
                                  "                Match settings" & vbCrLf &
                                  lblHomeMap1Team.Text & vbCrLf &
                                  lblHomeMap1.Text & vbCrLf &
                                  lblAwayMap1Side.Text & vbCrLf & vbCrLf &
                                  lblAwayMap2Team.Text & vbCrLf &
                                  lblAwayMap2.Text & vbCrLf &
                                  lblHomeMap2Side.Text & vbCrLf & vbCrLf &
                                  lblAwayMap3Team.Text & vbCrLf &
                                  lblAwayMap3.Text & vbCrLf &
                                  lblHomeMap3Side.Text

        ' Send it to the Windows Clipboard
        Clipboard.SetText(strOutput)

        MessageBox.Show("Match settings copied to clipboard! You can now paste them into Discord/Notepad.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class