Public Class Letter


    Friend Class Line
        Private stp, ep As PointF

        Public Property StartPoint As PointF
            Get
                Return stp
            End Get
            Set(value As PointF)
                stp = value
            End Set
        End Property
        Public Property EndPoint As PointF
            Get
                Return ep
            End Get
            Set(value As PointF)
                ep = value
            End Set
        End Property
        Private Function GetLength(p1 As PointF, p2 As PointF) As Double
            Return Math.Sqrt((p2.X - p1.X) ^ 2 + (p2.Y - p1.Y) ^ 2)
        End Function
        Private Function GetSafeAngle(p1 As PointF, p2 As PointF) As Double
            Const PI As Double = 3.14159265358979

            Try
                Dim dx As Double = p2.X - p1.X
                Dim dy As Double = p2.Y - p1.Y

                If dx = 0 Then
                    If dy > 0 Then Return 90
                    If dy < 0 Then Return -90
                    Return 0
                End If

                Dim angleRad As Double = Math.Atan(dy / dx)

                If dx < 0 Then
                    angleRad += PI
                ElseIf dy < 0 Then
                    angleRad += 2 * PI
                End If

                Return angleRad * 180 / PI
            Catch ex As Exception
                MsgBox("Ошибка при вычислении угла: " & ex.Message)
                Return 0
            End Try
        End Function
        Public ReadOnly Property Length As Double

            Get
                Return GetLength(StartPoint, EndPoint)

            End Get


        End Property
        Public ReadOnly Property AbsAngle As Double
            Get
                Return GetSafeAngle(StartPoint, EndPoint)
            End Get

        End Property



    End Class
    Public Class Curve
        Private stp, ep, stcp, ecp As PointF
        Public pointsw As New List(Of PointF)
        Public Property ApproxPoints As List(Of PointF)
            Get
                Return pointsw
            End Get
            Set(value As List(Of PointF))
                pointsw = value
            End Set
        End Property
        Public Property StartPoint As PointF
            Get
                Return stp
            End Get
            Set(value As PointF)
                stp = value
            End Set
        End Property
        Public Property EndPoint As PointF
            Get
                Return ep
            End Get
            Set(value As PointF)
                ep = value
            End Set
        End Property
        Public Property StartControlPoint As PointF
            Get
                Return stcp
            End Get
            Set(value As PointF)
                stcp = value
            End Set
        End Property
        Public Property EndControlPoint As PointF
            Get
                Return ecp
            End Get
            Set(value As PointF)
                ecp = value
            End Set
        End Property
        Public Sub Approx(_tolerance As Double)
            Bezier.AdaptiveBezierApproximation(StartPoint, EndPoint, StartControlPoint, EndControlPoint, _tolerance, pointsw)
        End Sub
    End Class
End Class

