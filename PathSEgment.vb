Module PathSEgment
    Public Class Segment
        Public Property ControlPoint1 As ControlPoint
        Public Property ControlPoint2 As ControlPoint
        Public Property Id As Integer
        Public Property X As Double
        Public Property Y As Double
        Public Property Type As SegmentType

        Public Sub New(id As Integer, x As Double, y As Double, SegmentType As SegmentType,
                        Optional cp1X As Double = 0, Optional cp1Y As Double = 0,
                       Optional cp2X As Double = 0, Optional cp2Y As Double = 0)
            Me.Id = id
            Me.X = x
            Me.Y = y
            Me.Type = SegmentType
            'Me.P2X = cp1X
        End Sub

        Public Overrides Function ToString() As String
            Return $"Сегмент {Id}: ({X},{Y}), тип: {Type}"
        End Function
    End Class
    Public Class Path
        Private _segments As New List(Of Segment)
        Public Property StartX As Double
        Public Property StartY As Double
        Public Property Segments As List(Of Segment)
            Get
                Return _segments
            End Get
            Set(value As List(Of Segment))
                _segments = value
            End Set
        End Property

        Public Sub AddSegment(segment As Segment)
            _segments.Add(segment)
        End Sub

        Public Sub RemoveSegment(id As Integer)
            _segments = _segments.Where(Function(s) s.Id <> id).ToList()
        End Sub

        Public Function GetSegmentById(id As Integer) As Segment
            Return _segments.FirstOrDefault(Function(s) s.Id = id)
        End Function

        Public Sub ClearSegments()
            _segments.Clear()
        End Sub

        Public Function GetTotalLength() As Double
            Dim totalLength As Double = 0

            For i As Integer = 1 To _segments.Count - 1
                Dim prevSegment = _segments(i - 1)
                Dim currentSegment = _segments(i)
                totalLength += Math.Sqrt((currentSegment.X - prevSegment.X) ^ 2 +
                                    (currentSegment.Y - prevSegment.Y) ^ 2)
            Next

            Return totalLength
        End Function
    End Class
    Public Class ControlPoint
        Public Property X As Double
        Public Property Y As Double
    End Class
    Public Enum SegmentType
        Line = 0
        Curve = 1
        Move = 2
    End Enum

End Module
