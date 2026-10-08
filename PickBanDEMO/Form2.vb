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

        boolCurrentTeam = False
        boolAttackOrDefend = False
        whoIsCurrentTeam()
        currentPhase()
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

    Private Sub PromptSidePick(pickingTeam As String, mapName As String, mapNum As Integer)
        Dim popup As New frmSidePick()
        popup.Text = pickingTeam & " - Pick Starting Side"
        popup.lblCurrentTeam.Text = pickingTeam
        popup.lblSelectedMapOUTPUT.Text = "Map: " & mapName

        If popup.ShowDialog() = DialogResult.OK Then
            Dim sideChoice As String = pickingTeam & ": " & popup.SelectedSide

            ' Save to the correct memory slot
            If mapNum = 1 Then Map1SideString = sideChoice
            If mapNum = 2 Then Map2SideString = sideChoice
            If mapNum = 3 Then Map3SideString = sideChoice

            MessageBox.Show(pickingTeam & " chose to start on " & popup.SelectedSide)
        End If
    End Sub


    Public Sub turnOrder(clickedBox As PictureBox)
        Select Case intCount
            Case 0 ' Home Ban
                MapGraphics.ClickedBanned(clickedBox)
                boolCurrentTeam = True ' Setup next turn (Away)
                boolAttackOrDefend = False

            Case 1 ' Away Ban
                MapGraphics.ClickedBanned(clickedBox)
                boolCurrentTeam = False ' Setup next turn (Home)
                boolAttackOrDefend = True

            Case 2 ' Home Picks Map 1
                MapGraphics.ClickedPicked(clickedBox)
                Map1Picker = currentTeam
                Map1Name = clickedBox.Name

                ' Prompt Away team for Side Pick 
                PromptSidePick(Form1.strAway, Map1Name, 1)

                boolCurrentTeam = True ' Setup next turn (Away)
                boolAttackOrDefend = True

            Case 3 ' Away Picks Map 2
                MapGraphics.ClickedPicked(clickedBox)
                Map2Picker = currentTeam
                Map2Name = clickedBox.Name

                ' Prompt Home team for Side Pick immediately!
                PromptSidePick(Form1.strHome, Map2Name, 2)

                boolCurrentTeam = False ' Setup next turn (Home)
                boolAttackOrDefend = False

            Case 4 ' Home Ban
                MapGraphics.ClickedBanned(clickedBox)
                boolCurrentTeam = True ' Setup next turn (Away)
                boolAttackOrDefend = False

            Case 5 ' Away Ban & Auto-Decider
                MapGraphics.ClickedBanned(clickedBox)

                ' Find the final unselected map
                Dim allMaps As PictureBox() = {Abyss, Split, Summit, Haven, Lotus, Ascent, Sunset}
                For Each mapBox In allMaps
                    If mapBox.Tag Is Nothing Then
                        MapGraphics.ClickedPicked(mapBox)
                        Map3Name = mapBox.Name
                        lblSelectedMapOUTPUT.Text = mapBox.Name

                        ' Prompt Home team for Side Pick on the Decider
                        PromptSidePick(Form1.strHome, Map3Name, 3)

                        ' Open the receipt and end the draft
                        lblCurrentPhase.Text = "DECIDER MAP"
                        lblCurrentTeamOUTPUT.Text = "FINAL MAP"
                        Dim finalReceipt As New receipt()
                        finalReceipt.Show()
                        Exit For
                    End If
                Next
                Exit Sub ' Stop running here, draft is over
        End Select

        'counter and update the UI labels for the next turn
        intCount += 1
        whoIsCurrentTeam()
        currentPhase()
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
        lblSelectedMapOUTPUT.Text = String.Empty
    End Sub

End Class