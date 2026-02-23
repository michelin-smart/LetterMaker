Imports System.Drawing.Drawing2D

Public Class MarkerDRawer
    Private _markerSize As Integer = 10
    Private _linescolor As Color
    Private _slotmarkerColor As Color = Color.YellowGreen
    Private _bendmarkercolor As Color = Color.Red
    Private _textColor As Color = Color.Black
    Private _font As Font = New Font("Arial", 8)
    Private _penwidth As Single = 1

    Public Sub DrawTextMarkers(run As Boolean, e As PaintEventArgs, points As List(Of PointF))
        If Not run Then Exit Sub
        Dim text As String
        'Dim edX, edY As Single
        ' e.Graphics.TranslateTransform(dw, dh)
        e.Graphics.TranslateTransform(points(0).X, points(0).Y)
        ' e.Graphics.DrawString("RRRRRRRR", _font, New SolidBrush(_textColor), 0, 0) 
        Dim edX = 0 ' points(1).X - points(0).X - dw
        Dim edY = 0 'points(1).Y - points(0).Y - dh

        For p As Integer = 0 To points.Count - 2
            text = CStr(p)
            e.Graphics.TranslateTransform(edX, edY)
            e.Graphics.ScaleTransform(1, -1)
            e.Graphics.DrawString(text, _font, New SolidBrush(_textColor), 5, -5)
            edX = points(p + 1).X - points(p).X '- dw
            edY = points(p + 1).Y - points(p).Y ' - dh

            '
            'e.Graphics.RotateTransform(180)
            e.Graphics.ScaleTransform(1, -1)


            'e.Graphics.ScaleTransform(1, -1)

        Next

        ' 
    End Sub
    Public Sub DrawSlotMarker(run As Boolean, e As PaintEventArgs, points As List(Of PointF))
        If Not run Then Exit Sub
        Dim pen As New Pen(_slotmarkerColor, _penwidth)
        For Each p In points

            'e.Graphics.Transform = matrix
            p.X -= _markerSize / 2
            p.Y -= _markerSize / 2

            e.Graphics.DrawRectangle(pen, p.X, p.Y, _markerSize, _markerSize)

        Next

    End Sub
    Public Sub DrawBendMarkers(run As Boolean, e As PaintEventArgs, points As List(Of PointF))
        If Not run Then Exit Sub
        Dim pen As New Pen(_bendmarkercolor, _penwidth)
        Dim Mreduce As Double = 0.7 ' / Form1.ScaleFactor

        For Each p In points

            Dim rect As New Rectangle With {
        .Height = _markerSize * Mreduce,
        .Width = _markerSize * Mreduce,
        .X = p.X - _markerSize * Mreduce / 2,
        .Y = p.Y - _markerSize * Mreduce / 2}
            If Mreduce > 2 Then Mreduce = Mreduce
            e.Graphics.DrawEllipse(pen, rect)

        Next
        Console.WriteLine("pen " & _penwidth)
        pen.Dispose()
    End Sub
    Public Sub DrawShapes(run As Boolean, e As PaintEventArgs, points As List(Of PointF))
        If Not run Then Exit Sub

        Dim pen As New Pen(_linescolor, _penwidth)

        e.Graphics.DrawLines(pen, points.ToArray)

    End Sub
    ' Свойства для настройки
    Public Property PenWidth As Single
        Get
            Return _penwidth
        End Get
        Set(value As Single)
            _penwidth = value
        End Set
    End Property
    Public Property MarkerSize As Integer
        Get
            Return _markerSize
        End Get
        Set(value As Integer)
            _markerSize = value
        End Set
    End Property
    Public Property LinesColor As Color
        Get
            Return _linescolor
        End Get
        Set(value As Color)
            _linescolor = value
        End Set
    End Property
    Public Property BendMarkerColor As Color
        Get
            Return _bendmarkercolor
        End Get
        Set(value As Color)
            _bendmarkercolor = value
        End Set
    End Property
    Public Property SlotMarkerColor As Color
        Get
            Return _slotmarkerColor
        End Get
        Set(value As Color)
            _slotmarkerColor = value
        End Set
    End Property

    Public Property TextColor As Color
        Get
            Return _textColor
        End Get
        Set(value As Color)
            _textColor = value
        End Set
    End Property

    Public Property Font As Font
        Get
            Return _font
        End Get
        Set(value As Font)
            _font = value
        End Set
    End Property
End Class

