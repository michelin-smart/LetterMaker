Public MustInherit Class MarkerBase
    Private _point As PointF
    Private _penwidth As Single
    Private _size As Single
    Private _color As Color
    Private _highlight As Boolean
    Public Sub New()
        _penwidth = 1
        _size = 6
        _highlight = False
        _point = New PointF
    End Sub
    Public Property HighLight() As Boolean
        Get
            Return _highlight
        End Get
        Set(ByVal value As Boolean)
            _highlight = value
        End Set
    End Property
    Public Property Color() As Color
        Get
            Return _color
        End Get
        Set(ByVal value As Color)
            _color = value
        End Set
    End Property
    Public Property Size() As Single
        Get
            Return _size
        End Get
        Set(ByVal value As Single)
            _size = value
        End Set
    End Property
    Public Property PenWidth() As Single
        Get
            Return _penwidth
        End Get
        Set(ByVal value As Single)
            _penwidth = value
        End Set
    End Property
    Public Property Point() As PointF
        Get
            Return _point
        End Get
        Set(ByVal value As PointF)
            _point = value
        End Set
    End Property
End Class
Public Class SlotMarker
    Inherits MarkerBase
    Public Sub Draw(e As PaintEventArgs)
        Dim centerXY As Single = Size / 2
        Dim rect As New Rectangle(Point.X - centerXY, Point.Y - centerXY, Size, Size)
        If HighLight Then
            e.Graphics.FillRectangle(New SolidBrush(Color), rect)
        Else
            e.Graphics.DrawRectangle(New Pen(Color, PenWidth), rect)
        End If
        'e.Graphics.
    End Sub
    Public Sub New()

    End Sub
End Class
Public Class BendMarker
    Inherits MarkerBase
    Public Sub Draw(e As PaintEventArgs)
        Dim centerXY As Single = Size / 2
        Dim rect As New Rectangle(Point.X - centerXY, Point.Y - centerXY, Size, Size)
        If HighLight Then
            e.Graphics.FillEllipse(New SolidBrush(Color), rect)
        Else
            e.Graphics.DrawEllipse(New Pen(Color, PenWidth), rect)
        End If
    End Sub
End Class
Public Class CutMarker
        Inherits MarkerBase
        Public Sub Draw(e As PaintEventArgs)
            Dim centerXY As Single = Size / 2
            Dim rect As New Rectangle(Point.X - centerXY, Point.Y - centerXY, Size, Size)
            If HighLight Then
                e.Graphics.FillPie(New SolidBrush(Color), rect, 20, 340)
            Else
                e.Graphics.DrawPie(New Pen(Color, PenWidth), rect, 20, 340)
            End If
        End Sub

End Class
