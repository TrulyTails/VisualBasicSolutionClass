Imports System.IO

Public Class Form1

    Private Structure StudentRecord
        Public strName As String
        Public dblScores() As Double
        Public dblAverage As Double
    End Structure

    Private Const FILE_NAME As String = "StudentScores.txt"
    Private students(5) As StudentRecord
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblStudent1avgOUTPUT.Text = String.Empty
        lblStudent2avgOUTPUT.Text = String.Empty
        lblStudent3avgOUTPUT.Text = String.Empty
        lblStudent4avgOUTPUT.Text = String.Empty
        lblStudent5avgOUTPUT.Text = String.Empty
        lblStudent6avgOUTPUT.Text = String.Empty

        For i As Integer = 0 To 5
            ReDim students(i).dblScores(4)
        Next
    End Sub

    ' getting averages
    Private Function ProcessStudent(ByVal index As Integer, ByVal nameBox As TextBox,
                                    ByVal t1 As TextBox, ByVal t2 As TextBox, ByVal t3 As TextBox,
                                    ByVal t4 As TextBox, ByVal t5 As TextBox, ByVal avgLabel As Label) As Boolean
        Dim scoreBoxes() As TextBox = {t1, t2, t3, t4, t5}
        Dim total As Double = 0.0

        students(index).strName = nameBox.Text.Trim()

        For i As Integer = 0 To 4
            Dim score As Double
            If Not Double.TryParse(scoreBoxes(i).Text.Trim(), score) OrElse score < 0 OrElse score > 100 Then
                MessageBox.Show("Enter a valid score from 0 to 100 for Student " & (index + 1) & ", Test " & (i + 1) & ".",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                scoreBoxes(i).Focus()
                scoreBoxes(i).SelectAll()
                Return False
            End If

            students(index).dblScores(i) = score
            total += score
        Next

        students(index).dblAverage = total / 5.0
        avgLabel.Text = students(index).dblAverage.ToString("n1")
        Return True
    End Function

    Private Function CalculateAllAverages() As Boolean
        If Not ProcessStudent(0, txtStudent1, txtStudent1T1, txtStudent1T2, txtStudent1T3, txtStudent1T4, txtStudent1T5, lblStudent1avgOUTPUT) Then Return False
        If Not ProcessStudent(1, txtStudent2, txtStudent2T1, txtStudent2T2, txtStudent2T3, txtStudent2T4, txtStudent2T5, lblStudent2avgOUTPUT) Then Return False
        If Not ProcessStudent(2, txtStudent3, txtStudent3T1, txtStudent3T2, txtStudent3T3, txtStudent3T4, txtStudent3T5, lblStudent3avgOUTPUT) Then Return False
        If Not ProcessStudent(3, txtStudent4, txtStudent4T1, txtStudent4T2, txtStudent4T3, txtStudent4T4, txtStudent4T5, lblStudent4avgOUTPUT) Then Return False
        If Not ProcessStudent(4, txtStudent5, txtStudent5T1, txtStudent5T2, txtStudent5T3, txtStudent5T4, txtStudent5T5, lblStudent5avgOUTPUT) Then Return False
        If Not ProcessStudent(5, txtStudent6, txtStudent6T1, txtStudent6T2, txtStudent6T3, txtStudent6T4, txtStudent6T5, lblStudent6avgOUTPUT) Then Return False
        Return True
    End Function

    Private Sub DisplayStudent(ByVal index As Integer, ByVal nameBox As TextBox,
                               ByVal t1 As TextBox, ByVal t2 As TextBox, ByVal t3 As TextBox,
                               ByVal t4 As TextBox, ByVal t5 As TextBox, ByVal avgLabel As Label)
        nameBox.Text = students(index).strName
        t1.Text = students(index).dblScores(0).ToString()
        t2.Text = students(index).dblScores(1).ToString()
        t3.Text = students(index).dblScores(2).ToString()
        t4.Text = students(index).dblScores(3).ToString()
        t5.Text = students(index).dblScores(4).ToString()
        avgLabel.Text = students(index).dblAverage.ToString("n1")
    End Sub

    Private Sub DisplayAllStudents()
        DisplayStudent(0, txtStudent1, txtStudent1T1, txtStudent1T2, txtStudent1T3, txtStudent1T4, txtStudent1T5, lblStudent1avgOUTPUT)
        DisplayStudent(1, txtStudent2, txtStudent2T1, txtStudent2T2, txtStudent2T3, txtStudent2T4, txtStudent2T5, lblStudent2avgOUTPUT)
        DisplayStudent(2, txtStudent3, txtStudent3T1, txtStudent3T2, txtStudent3T3, txtStudent3T4, txtStudent3T5, lblStudent3avgOUTPUT)
        DisplayStudent(3, txtStudent4, txtStudent4T1, txtStudent4T2, txtStudent4T3, txtStudent4T4, txtStudent4T5, lblStudent4avgOUTPUT)
        DisplayStudent(4, txtStudent5, txtStudent5T1, txtStudent5T2, txtStudent5T3, txtStudent5T4, txtStudent5T5, lblStudent5avgOUTPUT)
        DisplayStudent(5, txtStudent6, txtStudent6T1, txtStudent6T2, txtStudent6T3, txtStudent6T4, txtStudent6T5, lblStudent6avgOUTPUT)
    End Sub

    ' file saving
    Private Sub SaveStudentData()
        If Not CalculateAllAverages() Then Return

        Using writer As StreamWriter = File.CreateText(FILE_NAME)
            For i As Integer = 0 To 5
                writer.WriteLine(students(i).strName)
                For t As Integer = 0 To 4
                    writer.WriteLine(students(i).dblScores(t))
                Next
                writer.WriteLine(students(i).dblAverage)
            Next
        End Using

        MessageBox.Show("Student data saved.", "Saved")
    End Sub

    Private Sub LoadStudentData()
        If Not File.Exists(FILE_NAME) Then
            MessageBox.Show(FILE_NAME & " does not exist.", "File Not Found")
            Return
        End If

        Using reader As StreamReader = File.OpenText(FILE_NAME)
            For i As Integer = 0 To 5
                students(i).strName = reader.ReadLine()
                For t As Integer = 0 To 4
                    Double.TryParse(reader.ReadLine(), students(i).dblScores(t))
                Next
                Double.TryParse(reader.ReadLine(), students(i).dblAverage)
            Next
        End Using

        DisplayAllStudents()
    End Sub

    ' print stuff
    Private Sub pdPrint_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles pdPrint.PrintPage
        Using titleFont As New Font("Arial", 14, FontStyle.Bold),
              bodyFont As New Font("Courier New", 10, FontStyle.Regular)

            Dim yPos As Single = 50
            e.Graphics.DrawString("Student Grade Report", titleFont, Brushes.Black, 50, yPos)
            yPos += 40

            For i As Integer = 0 To 5
                Dim line As String = students(i).strName.PadRight(20) &
                                     students(i).dblScores(0).ToString().PadLeft(6) &
                                     students(i).dblScores(1).ToString().PadLeft(6) &
                                     students(i).dblScores(2).ToString().PadLeft(6) &
                                     students(i).dblScores(3).ToString().PadLeft(6) &
                                     students(i).dblScores(4).ToString().PadLeft(6) &
                                     "   Avg: " & students(i).dblAverage.ToString("n1")
                e.Graphics.DrawString(line, bodyFont, Brushes.Black, 50, yPos)
                yPos += 25
            Next
        End Using
    End Sub

    Private Sub btnCalculateAverages_Click(sender As Object, e As EventArgs) Handles btnCalculateAverages.Click
        CalculateAllAverages()
    End Sub

    Private Sub SaveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem.Click
        SaveStudentData()
    End Sub

    Private Sub OpenToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles OpenToolStripMenuItem.Click
        LoadStudentData()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub PrintToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PrintToolStripMenuItem.Click
        If CalculateAllAverages() Then
            pdPrint.Print()
        End If
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.Click
        MessageBox.Show("Student Test Scores Application", "About", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class