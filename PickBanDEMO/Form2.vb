Imports System.DirectoryServices.ActiveDirectory
Imports System.Media

Public Class Form2

    ' false is attack, true is defend
    Public boolAttackOrDefend As Boolean = False

    ' false is home, true is away
    Public boolCurrentTeam As Boolean = False

    Public currentTeam As String

    Public intCount As Integer = 0

    Dim originalImages As New Dictionary(Of PictureBox, Image)



    Public Shared Map1Picker As String = ""
    Public Shared Map1Name As String = ""
    Public Shared Map1SideString As String = ""

    Public Shared Map2Picker As String = ""
    Public Shared Map2Name As String = ""
    Public Shared Map2SideString As String = ""

    Public Shared Map3Name As String = ""
    Public Shared Map3SideString As String = ""

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblSelectedMapOUTPUT.Text = String.Empty

        ' Home/Team 1 always starts, loads starting team name
        whoIsCurrentTeam()
        currentPhase()

        Dim allMaps As PictureBox() = {Abyss, Split, Summit, Haven, Lotus, Ascent, Sunset}
        For Each pb In allMaps
            originalImages.Add(pb, pb.Image)
        Next

        UpdateTurnPrompt()
    End Sub

    Public Sub whoIsCurrentTeam()
        ' false is home true is away
        If boolCurrentTeam = False Then
            currentTeam = Form1.strHome
            lblCurrentTeamOUTPUT.Text = currentTeam
        Else
            currentTeam = Form1.strAway
            lblCurrentTeamOUTPUT.Text = currentTeam

        End If
    End Sub

    ' false is banning true is picking
    Public Sub currentPhase()
        If boolAttackOrDefend = False Then
            lblCurrentPhase.Text = "BANNING"
        Else
            lblCurrentPhase.Text = "PICKING"
        End If
    End Sub

    Public Sub turnOrder(clickedBox As PictureBox)
        Select Case intCount
            Case 0, 1, 6, 7
                MapGraphics.ClickedBanned(clickedBox)
            Case 2
                MapGraphics.ClickedPicked(clickedBox)
                Map1Picker = currentTeam ' Saves who picked it
                Map1Name = clickedBox.Name ' Saves the map name
            Case 4
                MapGraphics.ClickedPicked(clickedBox)
                Map2Picker = currentTeam
                Map2Name = clickedBox.Name
        End Select

        intCount += 1
        UpdateTurnPrompt()
    End Sub

    Public Sub PictureBox_Click(sender As Object, e As EventArgs) Handles Abyss.Click, Split.Click, Summit.Click, Haven.Click, Lotus.Click, Ascent.Click, Sunset.Click

        Dim clickedBox As PictureBox = CType(sender, PictureBox)


        If clickedBox.Tag IsNot Nothing Then
            Exit Sub
        End If

        clickedBox.Image = originalImages(clickedBox)

        lblSelectedMapOUTPUT.Text = clickedBox.Name
        turnOrder(clickedBox)

    End Sub



    Public Sub UpdateTurnPrompt()
        ' Set the variables for whoever's turn is CURRENTLY active
        Select Case intCount
            Case 0
                ' Home Ban
                boolCurrentTeam = False
                boolAttackOrDefend = False
            Case 1
                ' Away Ban
                boolCurrentTeam = True
                boolAttackOrDefend = False
            Case 2
                ' Home Picks Map(
                boolCurrentTeam = False
                boolAttackOrDefend = True
            Case 3
                ' Away Picks Side (Map clicks normally shouldn't happen here, but set UI anyway)
                boolCurrentTeam = True
                lblCurrentPhase.Text = "SIDE PICK" ' Temporary override until you build side picks
                whoIsCurrentTeam()
                Dim popup As New frmSidePick()
                popup.Text = currentTeam & " - Pick Starting Side"
                popup.lblCurrentTeam.Text = currentTeam
                popup.lblSelectedMapOUTPUT.Text = "Map: " & lblSelectedMapOUTPUT.Text
                If popup.ShowDialog() = DialogResult.OK Then
                    Map1SideString = currentTeam & ": " & popup.SelectedSide

                    MessageBox.Show(currentTeam & " chose to start on " & popup.SelectedSide)
                    intCount += 1
                    UpdateTurnPrompt()
                End If
                Exit Sub
            Case 4
                ' Away Picks Map
                boolCurrentTeam = True
                boolAttackOrDefend = True
            Case 5
                ' Home Picks Side
                boolCurrentTeam = False
                lblCurrentPhase.Text = "SIDE PICK"
                whoIsCurrentTeam()
                Dim popup As New frmSidePick()
                popup.Text = currentTeam & " - Pick Starting Side"
                popup.lblSelectedMapOUTPUT.Text = "Map: " & lblSelectedMapOUTPUT.Text
                popup.lblCurrentTeam.Text = currentTeam
                If popup.ShowDialog() = DialogResult.OK Then
                    ' FIX: Save their side choice to memory
                    Map2SideString = currentTeam & ": " & popup.SelectedSide

                    MessageBox.Show(currentTeam & " chose to start on " & popup.SelectedSide)
                    intCount += 1
                    UpdateTurnPrompt()
                End If
                Exit Sub
            Case 6
                ' Home Bans Map
                boolCurrentTeam = False
                boolAttackOrDefend = False
            Case 7
                ' Away Bans Map
                boolCurrentTeam = True
                boolAttackOrDefend = False
            Case 8
                Dim allMaps As PictureBox() = {Abyss, Split, Summit, Haven, Lotus, Ascent, Sunset}
                For Each mapBox In allMaps
                    If mapBox.Tag Is Nothing Then
                        ' 1. Auto-pick the last map
                        lblSelectedMapOUTPUT.Text = mapBox.Name
                        MapGraphics.ClickedPicked(mapBox)
                        Map3Name = mapBox.Name

                        ' 2. Setup the UI for the Home Team's side pick
                        boolCurrentTeam = False
                        lblCurrentPhase.Text = "SIDE PICK"
                        whoIsCurrentTeam()

                        ' 3. Show the Side Pick Popup
                        Dim popup As New frmSidePick()
                        popup.Text = currentTeam & " - Pick Starting Side"
                        popup.lblCurrentTeam.Text = currentTeam
                        popup.lblSelectedMapOUTPUT.Text = "Map: " & Map3Name

                        If popup.ShowDialog() = DialogResult.OK Then
                            ' 4. Save the choice to memory
                            Map3SideString = currentTeam & ": " & popup.SelectedSide

                            MessageBox.Show(currentTeam & " chose to start on " & popup.SelectedSide)

                            ' 5. NOW open the final receipt
                            Dim finalReceipt As New receipt()
                            finalReceipt.Show()
                        End If

                        Exit For
                    End If
                Next
                Exit Sub
        End Select

        ' Update the actual labels
        whoIsCurrentTeam()
        currentPhase()
    End Sub



    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub


    Private Sub PictureBox_MouseEnter(sender As Object, e As EventArgs) Handles Abyss.MouseEnter, Split.MouseEnter, Summit.MouseEnter, Haven.MouseEnter, Lotus.MouseEnter, Ascent.MouseEnter, Sunset.MouseEnter
        Dim hoveredBox As PictureBox = CType(sender, PictureBox)

        ' If it's already been selected, ignore the hover
        If hoveredBox.Tag IsNot Nothing Then Exit Sub

        ' Update the label
        lblSelectedMapOUTPUT.Text = hoveredBox.Name

        ' Check phase and draw the corresponding preview
        If boolAttackOrDefend = False Then ' BANNING
            MapGraphics.HoverBanned(hoveredBox, originalImages(hoveredBox))
        Else ' PICKING
            MapGraphics.HoverPicked(hoveredBox, originalImages(hoveredBox))
        End If
    End Sub

    Private Sub PictureBox_MouseLeave(sender As Object, e As EventArgs) Handles Abyss.MouseLeave, Split.MouseLeave, Summit.MouseLeave, Haven.MouseLeave, Lotus.MouseLeave, Ascent.MouseLeave, Sunset.MouseLeave
        Dim hoveredBox As PictureBox = CType(sender, PictureBox)

        ' If it's already been selected, ignore
        If hoveredBox.Tag IsNot Nothing Then Exit Sub

        ' Restore the clean, original image
        hoveredBox.Image = originalImages(hoveredBox)
        lblSelectedMapOUTPUT.Text = String.Empty ' Or change it to "Waiting..."
    End Sub

End Class