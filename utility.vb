Module utility
    'Dim path As New Path
    'Dim reader As New JsonReader
    'Dim segm As Segment


    Public Class WorkPoint
        Private _position As Double
        Private _angle As Double
        Private _action As ActionType
        Dim _point As PointF
        ''' <summary>
        ''' Position relative zero
        ''' </summary>
        ''' <returns></returns>
        Public Property Position
            Get
                Return _position
            End Get
            Set(value)
                _position = value 'Math.Round(value, 3)
            End Set
        End Property
        Public Property Action As ActionType
            Get
                Return _action
            End Get
            Set(value As ActionType)
                _action = value
            End Set
        End Property
        Public Property Angle
            Get
                Return _angle
            End Get
            Set(value)
                _angle = value ' Math.Round(value, 3)
            End Set
        End Property
        Public Property Point As PointF
            Get
                Return _point
            End Get
            Set(value As PointF)
                _point = value
            End Set
        End Property

        Public Sub New()

        End Sub
        Public Sub New(point As PointF, action As ActionType, angle As Double)
            Me.Point = point
            Me.Action = action
            Me.Angle = angle
        End Sub
        Public Overrides Function ToString() As String
            Return $"Position : {Point.X}, Action :{Action}, Angle :{Angle}"
        End Function
    End Class
    Public Class Shape
        Private _length As Double
        Private _workpoint As List(Of WorkPoint)
        Private _lines As New List(Of PointF)
        Private _isclosed As Boolean
        Private _minbendlength As Double
        Public ReadOnly Property minBendLength() As Double
            Get
                Return _minbendlength
            End Get

        End Property
        Public Property isClosed() As Boolean
            Get
                Return _isclosed
            End Get
            Set(ByVal value As Boolean)
                _isclosed = value
            End Set
        End Property
        Public ReadOnly Property Lines As List(Of PointF)
            Get
                _lines.Clear()
                For Each w In _workpoint
                    _lines.Add(w.Point)
                Next
                Return _lines
            End Get

        End Property
        Public Property WorkPoints As List(Of WorkPoint)
            Get
                Return _workpoint
            End Get
            Set(value As List(Of WorkPoint))
                _workpoint = value
            End Set
        End Property
        Public Sub InsertPoint(stp As PointF, ep As PointF)

        End Sub
        Public ReadOnly Property Length As Double
            Get
                Return WorkPoints.LastOrDefault.Position
            End Get
        End Property
        Public Sub New()
            _workpoint = New List(Of WorkPoint)
        End Sub
        Public Sub AddWorkPoint(w As WorkPoint)
            WorkPoints.Add(w)
        End Sub

    End Class
    Public Class ShapesCollection

        Private _shapes As New List(Of Shape)
        Private _xarray As New List(Of Single)
        Private _yarray As New List(Of Single)
        Private _slotmarkers As New List(Of PointF)
        Private _bendmarkers As New List(Of PointF)

        Public Sub New()
            _shapes = New List(Of Shape)
            'GetCoordMinMax()
        End Sub

        Public ReadOnly Property SlotMarkers
            Get
                _slotmarkers.Clear()
                For Each s In _shapes
                    For n As Integer = 0 To s.WorkPoints.Count - 1
                        If s.WorkPoints(n).Action = ActionType.Slot Then
                            _slotmarkers.Add(s.WorkPoints(n).Point)
                        End If
                    Next
                Next
                Return _slotmarkers
            End Get
        End Property
        Public ReadOnly Property BendMarkers
            Get
                _bendmarkers.Clear()
                For Each s In _shapes
                    For n As Integer = 0 To s.WorkPoints.Count - 1
                        If s.WorkPoints(n).Action = ActionType.Bend Then
                            _bendmarkers.Add(s.WorkPoints(n).Point)
                        End If
                    Next
                Next
                Return _bendmarkers
            End Get
        End Property
        Public Property Shapes As List(Of Shape)
            Get
                Return _shapes
            End Get
            Set(value As List(Of Shape))
                _shapes = value
            End Set
        End Property
        Public ReadOnly Property Width
            Get
                Return TopRightPoint.X - LeftBottomPoint.X
            End Get
        End Property
        Public ReadOnly Property Height
            Get
                Return TopRightPoint.Y - LeftBottomPoint.Y
            End Get

        End Property
        Public ReadOnly Property LeftBottomPoint As PointF
            Get
                GetCoordMinMax()
                Dim p As New PointF(_xarray.Min, _yarray.Min)
                Return p
            End Get
        End Property
        Public ReadOnly Property TopRightPoint As PointF
            Get
                GetCoordMinMax()
                Dim p As New PointF(_xarray.Max, _yarray.Max)
                Return p
            End Get
        End Property

        Private Sub GetCoordMinMax()
            _xarray.Clear()
            _yarray.Clear()
            For Each s As Shape In Shapes
                For n As Integer = 0 To s.WorkPoints.Count - 1
                    _xarray.Add(s.WorkPoints(n).Point.X)
                    _yarray.Add(s.WorkPoints(n).Point.Y)
                Next
            Next
        End Sub

    End Class


    Public Enum ActionType
        StartCut
        EndCut
        Slot
        WideSlot
        Bend
        BendStart
        BendEnd
        Deleted
    End Enum


    Public Function CalculateAngle(A As PointF, B As PointF, C As PointF) As Double
        ' Создаем векторы
        Dim vector1 As New PointF(B.X - A.X, B.Y - A.Y)
        Dim vector2 As New PointF(C.X - B.X, C.Y - B.Y)

        ' Вычисляем углы для каждого вектора
        Dim angle1 As Double = Math.Atan2(vector1.Y, vector1.X)
        Dim angle2 As Double = Math.Atan2(vector2.Y, vector2.X)

        ' Вычисляем разницу углов
        Dim angleDiff As Double = angle2 - angle1
        Dim sgn = Math.Sign(angleDiff)
        Console.WriteLine("diff " & angleDiff)
        ' Приводим к диапазону [0, 360]
        angleDiff = (angleDiff + 2 * Math.PI) Mod (2 * Math.PI)

        ' Возвращаем минимальный угол в градусах


        ' Console.WriteLine("result " & result)
        Return sgn * Math.Min(angleDiff, 2 * Math.PI - angleDiff) * 180 / Math.PI




    End Function







End Module
