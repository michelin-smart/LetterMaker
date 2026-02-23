Imports System.Drawing.Drawing2D

Public Class Form1
    Public ScreenWidth As Double
    Public ScreenHeight As Double
    Public dpc = GetSystemDPI() / 25.4 'DPI correction
    Public ScaleFactor As Double = 1
    Public ZoomPoint As New PointF
    Private center As New PointF
    Dim jr As New JsonReader


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load


        center.X = PictureBox1.ClientSize.Width / 2
        center.Y = PictureBox1.ClientSize.Height / 2
        ScreenWidth = PictureBox1.ClientSize.Width
        ScreenHeight = PictureBox1.ClientSize.Height
        'g.Graphics.InterpolationMode = InterpolationMode.Bicubic
        'g.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        jr.ReadJsonFromClipboard()
    End Sub

    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint
        MyBase.OnPaint(e)

        Dim matrix1 As New Matrix
        'Dim matrix2 As New Matrix
        Dim marker As New MarkerDRawer With {
        .SlotMarkerColor = Color.YellowGreen,
        .MarkerSize = 2,'/ ScaleFactor,
        .Font = New Font("Arial", 8 / ScaleFactor),
        .TextColor = Color.White,
        .BendMarkerColor = Color.Red,
        .LinesColor = Color.CadetBlue,
        .PenWidth = 2
        }
        marker.PenWidth /= ScaleFactor

        Dim gst As GraphicsState = e.Graphics.Save()

        Dim h As Single = AllShapes.Height : Dim w As Single = AllShapes.Width
        Dim dh As Single = AllShapes.LeftBottomPoint.Y : Dim dw As Single = AllShapes.LeftBottomPoint.X


        e.Graphics.ScaleTransform(1, -1)
        e.Graphics.TranslateTransform(0, -ScreenHeight)
        e.Graphics.TranslateTransform((ScreenWidth - w) / 2, (ScreenHeight - h) / 2)
        '---------------------------------------------------------------------
        e.Graphics.TranslateTransform(ZoomPoint.X, -ZoomPoint.Y)
        e.Graphics.ScaleTransform(ScaleFactor, ScaleFactor)

        'If marker.PenWidth < 0.3 Then marker.PenWidth = 0.3

        For Each s In AllShapes.Shapes
            marker.DrawShapes(True, e, s.Lines)
        Next

        marker.DrawBendMarkers(True, e, AllShapes.BendMarkers)

        marker.DrawSlotMarker(True, e, AllShapes.SlotMarkers)
        'e.Graphics.Dispose()

        'e.Graphics.ScaleTransform(ScaleFactor, ScaleFactor)

        marker.DrawTextMarkers(True, e, AllShapes.SlotMarkers)
        e.Graphics.Restore(gst)
        e.Graphics.ScaleTransform(1, -1)
        ' e.Graphics.TranslateTransform(0, -PictureBox1.ClientSize.Height)
    End Sub

    Private Sub PictureBox1_ClientSizeChanged(sender As Object, e As EventArgs) Handles PictureBox1.ClientSizeChanged
        ScreenWidth = PictureBox1.Width
        ScreenHeight = PictureBox1.Height
        Console.WriteLine("screenHeight " & ScreenHeight)
        PictureBox1.Invalidate()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub PictureBox1_MouseWheel(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseWheel
        'Dim dt As Double = 0.00001

        'ScaleFactor += e.Delta '* dt
        If e.Delta > 0 Then ScaleFactor *= 1.1 Else ScaleFactor /= 1.1

        If ScaleFactor > 10 Then ScaleFactor = 10
        PictureBox1.Invalidate()


    End Sub

    Private Sub PictureBox1_MouseUp(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseUp
        'center.X = e.X / 2
        'center.Y = e.Y / 2
        PictureBox1.Invalidate()
    End Sub

    Private Sub Form1_ChangeUICues(sender As Object, e As UICuesEventArgs) Handles Me.ChangeUICues

    End Sub

    Private Sub Form1_ClientSizeChanged(sender As Object, e As EventArgs) Handles Me.ClientSizeChanged
        ScreenWidth = PictureBox1.ClientSize.Width
        ScreenHeight = PictureBox1.ClientSize.Height
    End Sub


    Private Sub ToolStripDropDownButton1_Click(sender As Object, e As EventArgs) Handles ToolStripDropDownButton1.Click

    End Sub

    Private Sub PanoramaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PanoramaToolStripMenuItem.Click
        PictureBox1.Cursor = Cursors.Hand

    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        PictureBox1.Cursor = Cursors.Arrow
    End Sub

    Private Sub ScaleToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ScaleToolStripMenuItem.Click

    End Sub

    Private Sub PictureBox1_Move(sender As Object, e As EventArgs) Handles PictureBox1.Move

    End Sub

    Private Sub PictureBox1_MouseMove(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseMove
        TSX.Text = e.X / ScaleFactor : TSY.Text = (ScreenHeight - e.Y) / ScaleFactor
    End Sub

    Private Sub PictureBox1_MouseClick(sender As Object, e As MouseEventArgs) Handles PictureBox1.MouseClick
        ZoomPoint.X = e.X : ZoomPoint.Y = e.Y
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PictureBox1.Invalidate()
    End Sub

    Private Sub NumericUpDown1_TextChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.TextChanged
        CorrectPointByAngle(AllShapes, NumericUpDown1.Value, True)

        PictureBox1.Invalidate()
    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown2.ValueChanged
        'jr.ReadJsonFromClipboard()
        'PictureBox1.Invalidate()
    End Sub
End Class
