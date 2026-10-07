Imports System.DirectoryServices.ActiveDirectory
Imports System.Media

Public Class Form2

    ' false is attack, true is defend
    Public boolAttackOrDefend As Boolean = False

    ' false is home, true is away
    Public boolCurrentTeam As Boolean = False

    Public currentTeam As String

    Public intCount As Integer = 0

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblSelectedMapOUTPUT.Text = String.Empty

        ' Home/Team 1 always starts, loads starting team name
        whoIsCurrentTeam()
        currentPhase()
    End Sub

    Public Sub whoIsCurrentTeam()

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
        ' 1. Apply the visual change to the clicked box based on the CURRENT turn
        Select Case intCount
            Case 0, 1, 6, 7
                ' Ban Turns
                ClickedBanned(clickedBox)
            Case 2, 4
                ' Pick Turns
                ClickedPicked(clickedBox)
        End Select

        ' 2. Advance the turn counter
        intCount += 1

        ' 3. Update the UI so it immediately prompts the NEXT turn
        UpdateTurnPrompt()
    End Sub

    Public Sub PictureBox_Click(sender As Object, e As EventArgs) Handles Abyss.Click, Split.Click, Summit.Click, Haven.Click, Lotus.Click, Ascent.Click, Sunset.Click

        Dim clickedBox As PictureBox = CType(sender, PictureBox)


        If clickedBox.Tag IsNot Nothing Then
            SystemSounds.Beep.Play()
            Exit Sub
        End If

        lblSelectedMapOUTPUT.Text = clickedBox.Name
        turnOrder(clickedBox)




    End Sub


    ' Add this new subroutine to handle all your UI label updates based on intCount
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
                    MessageBox.Show(currentTeam & " chose to start on " & popup.SelectedSide)

                    intCount += 1
                    UpdateTurnPrompt()
                End If
                Exit Sub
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
                ' The final unselected map is automatically picked as the Decider
                ' 1. Put all your map PictureBoxes into a quick list
                Dim allMaps As PictureBox() = {Abyss, Split, Summit, Haven, Lotus, Ascent, Sunset}

                ' 2. Loop through them to find the one that hasn't been clicked (Tag is still empty)
                For Each mapBox In allMaps
                    If mapBox.Tag Is Nothing Then

                        ' 3. Update the label and apply the Green Checkmark
                        lblSelectedMapOUTPUT.Text = mapBox.Name
                        ClickedPicked(mapBox)

                        ' 4. Update the UI to show the draft is over
                        lblCurrentPhase.Text = "DECIDER MAP"
                        lblCurrentTeamOUTPUT.Text = "FINAL MAP"

                        ' 5. Break out of the loop and the subroutine
                        Exit For
                    End If
                Next
                Exit Sub ' Stop running here so it doesn't try to overwrite the labels at the bottom
        End Select

        ' Update the actual labels
        whoIsCurrentTeam()
        currentPhase()
    End Sub



    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub



    Public Sub ClickedBanned(clickedBox)
        ' 1. Safely store the original image in the Tag property before modifying it
        If clickedBox.Tag Is Nothing AndAlso clickedBox.Image IsNot Nothing Then
            clickedBox.Tag = clickedBox.Image
        End If

        ' 2. Apply the grey overlay and the red X
        If clickedBox.Tag IsNot Nothing Then
            ' Always start with a fresh copy of the original image from Tag
            Dim originalImg As Image = CType(clickedBox.Tag, Image)
            Dim bmp As New Bitmap(originalImg)

            Using g As Graphics = Graphics.FromImage(bmp)
                ' Make lines smooth
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                ' Draw the semi-transparent overlay (Switched to Black per your code update)
                Using brush As New SolidBrush(Color.FromArgb(128, Color.Black))
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
                End Using

                ' Draw a thicker Red X (Width bumped to 15 pixels)
                Dim penThickness As Integer = 15
                Using redPen As New Pen(Color.Red, penThickness)
                    ' Line 1: Top-Left to Bottom-Right
                    g.DrawLine(redPen, 0, 0, bmp.Width, bmp.Height)
                    ' Line 2: Top-Right to Bottom-Left
                    g.DrawLine(redPen, bmp.Width, 0, 0, bmp.Height)
                End Using
            End Using

            ' Dispose of the old modified image to save memory before assigning the new one
            If clickedBox.Image IsNot originalImg AndAlso clickedBox.Image IsNot Nothing Then
                clickedBox.Image.Dispose()
            End If

            clickedBox.Image = bmp
        End If


    End Sub


    Public Sub ClickedPicked(clickedBox)
        ' 1. Safely store the original image in the Tag property before modifying it
        If clickedBox.Tag Is Nothing AndAlso clickedBox.Image IsNot Nothing Then
            clickedBox.Tag = clickedBox.Image
        End If

        ' 2. Apply the dark overlay and the sharp green check mark
        If clickedBox.Tag IsNot Nothing Then
            ' Always start with a fresh copy of the original image from Tag
            Dim originalImg As Image = CType(clickedBox.Tag, Image)
            Dim bmp As New Bitmap(originalImg)

            Using g As Graphics = Graphics.FromImage(bmp)
                ' Make lines crisp and clean
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                ' Draw the semi-transparent black overlay
                Using brush As New SolidBrush(Color.FromArgb(128, Color.Gray))
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
                End Using

                ' Draw a thick Green Check Mark (Width matched at 15 pixels)
                Dim penThickness As Integer = 15
                Using greenPen As New Pen(Color.LimeGreen, penThickness)
                    ' Force a perfectly sharp corner joint
                    greenPen.LineJoin = Drawing2D.LineJoin.Miter
                    greenPen.StartCap = Drawing2D.LineCap.Flat
                    greenPen.EndCap = Drawing2D.LineCap.Flat

                    ' Sharp angled coordinates based on image scale
                    ' Point 1: Left start point (25% across, 55% down)
                    Dim p1 As New Point(CInt(bmp.Width * 0.25), CInt(bmp.Height * 0.55))
                    ' Point 2: Bottom vertex point (dropped down to 85% for a sharper angle)
                    Dim p2 As New Point(CInt(bmp.Width * 0.45), CInt(bmp.Height * 0.85))
                    ' Point 3: Right top point (extended up to 15% from the top)
                    Dim p3 As New Point(CInt(bmp.Width * 0.8), CInt(bmp.Height * 0.15))

                    ' Draw the check mark lines
                    g.DrawLine(greenPen, p1, p2)
                    g.DrawLine(greenPen, p2, p3)
                End Using
            End Using

            ' Dispose of the old modified image to save memory before assigning the new one
            If clickedBox.Image IsNot originalImg AndAlso clickedBox.Image IsNot Nothing Then
                clickedBox.Image.Dispose()
            End If

            clickedBox.Image = bmp
        End If

    End Sub

End Class