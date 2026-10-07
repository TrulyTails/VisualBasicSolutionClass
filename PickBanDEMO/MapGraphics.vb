Imports System.Drawing
Imports System.Windows.Forms

Public Class MapGraphics

    Public Shared Sub ClickedBanned(clickedBox As PictureBox)
        'store the original image in the Tag 
        If clickedBox.Tag Is Nothing AndAlso clickedBox.Image IsNot Nothing Then
            clickedBox.Tag = clickedBox.Image
        End If


        If clickedBox.Tag IsNot Nothing Then
            Dim originalImg As Image = CType(clickedBox.Tag, Image)
            Dim bmp As New Bitmap(originalImg)

            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                Using brush As New SolidBrush(Color.FromArgb(128, Color.Black))
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
                End Using

                Dim penThickness As Integer = 15
                Using redPen As New Pen(Color.Red, penThickness)
                    g.DrawLine(redPen, 0, 0, bmp.Width, bmp.Height)
                    g.DrawLine(redPen, bmp.Width, 0, 0, bmp.Height)
                End Using
            End Using

            If clickedBox.Image IsNot originalImg AndAlso clickedBox.Image IsNot Nothing Then
                clickedBox.Image.Dispose()
            End If

            clickedBox.Image = bmp
        End If
    End Sub

    Public Shared Sub ClickedPicked(clickedBox As PictureBox)
        ' store the original image in the Tag 
        If clickedBox.Tag Is Nothing AndAlso clickedBox.Image IsNot Nothing Then
            clickedBox.Tag = clickedBox.Image
        End If

        If clickedBox.Tag IsNot Nothing Then
            Dim originalImg As Image = CType(clickedBox.Tag, Image)
            Dim bmp As New Bitmap(originalImg)

            Using g As Graphics = Graphics.FromImage(bmp)
                g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                Using brush As New SolidBrush(Color.FromArgb(128, Color.Gray))
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
                End Using

                Dim penThickness As Integer = 15
                Using greenPen As New Pen(Color.LimeGreen, penThickness)
                    greenPen.LineJoin = Drawing2D.LineJoin.Miter
                    greenPen.StartCap = Drawing2D.LineCap.Flat
                    greenPen.EndCap = Drawing2D.LineCap.Flat

                    Dim p1 As New Point(CInt(bmp.Width * 0.25), CInt(bmp.Height * 0.55))
                    Dim p2 As New Point(CInt(bmp.Width * 0.45), CInt(bmp.Height * 0.85))
                    Dim p3 As New Point(CInt(bmp.Width * 0.8), CInt(bmp.Height * 0.15))

                    g.DrawLine(greenPen, p1, p2)
                    g.DrawLine(greenPen, p2, p3)
                End Using
            End Using

            If clickedBox.Image IsNot originalImg AndAlso clickedBox.Image IsNot Nothing Then
                clickedBox.Image.Dispose()
            End If

            clickedBox.Image = bmp
        End If
    End Sub

    Public Shared Sub HoverBanned(hoveredBox As PictureBox, originalImg As Image)
        Dim bmp As New Bitmap(originalImg)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Lighter black overlay for hover preview (Opacity 60 instead of 128)
            Using brush As New SolidBrush(Color.FromArgb(60, Color.Black))
                g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
            End Using

            ' Slightly transparent red X (Opacity 150 instead of 255)
            Dim penThickness As Integer = 15
            Using redPen As New Pen(Color.FromArgb(150, Color.Red), penThickness)
                g.DrawLine(redPen, 0, 0, bmp.Width, bmp.Height)
                g.DrawLine(redPen, bmp.Width, 0, 0, bmp.Height)
            End Using
        End Using

        If hoveredBox.Image IsNot originalImg AndAlso hoveredBox.Image IsNot Nothing Then
            hoveredBox.Image.Dispose()
        End If
        hoveredBox.Image = bmp
    End Sub

    Public Shared Sub HoverPicked(hoveredBox As PictureBox, originalImg As Image)
        Dim bmp As New Bitmap(originalImg)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Lighter gray overlay for hover preview (Opacity 60 instead of 128)
            Using brush As New SolidBrush(Color.FromArgb(60, Color.Gray))
                g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height)
            End Using

            ' Slightly transparent green check (Opacity 150 instead of 255)
            Dim penThickness As Integer = 15
            Using greenPen As New Pen(Color.FromArgb(150, Color.LimeGreen), penThickness)
                greenPen.LineJoin = Drawing2D.LineJoin.Miter
                greenPen.StartCap = Drawing2D.LineCap.Flat
                greenPen.EndCap = Drawing2D.LineCap.Flat

                Dim p1 As New Point(CInt(bmp.Width * 0.25), CInt(bmp.Height * 0.55))
                Dim p2 As New Point(CInt(bmp.Width * 0.45), CInt(bmp.Height * 0.85))
                Dim p3 As New Point(CInt(bmp.Width * 0.8), CInt(bmp.Height * 0.15))

                g.DrawLine(greenPen, p1, p2)
                g.DrawLine(greenPen, p2, p3)
            End Using
        End Using

        If hoveredBox.Image IsNot originalImg AndAlso hoveredBox.Image IsNot Nothing Then
            hoveredBox.Image.Dispose()
        End If
        hoveredBox.Image = bmp
    End Sub

End Class