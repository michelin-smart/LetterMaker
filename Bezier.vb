Module Bezier
    Function CalculateDeviation(ByVal P0 As PointF,
                           ByVal P1 As PointF,
                           ByVal P2 As PointF,
                           ByVal P3 As PointF) As Double

        ' Вычисляем среднюю точку кривой (t = 0.5)
        Dim midPoint As PointF = BezierPoint(P0, P1, P2, P3, 0.5)

        ' Вычисляем точку на прямой между P0 и P3
        Dim linePoint As PointF = New PointF(
            (P0.X + P3.X) / 2,
            (P0.Y + P3.Y) / 2
        )

        ' Вычисляем вектор отклонения
        Dim dx As Double = midPoint.X - linePoint.X
        Dim dy As Double = midPoint.Y - linePoint.Y

        ' Вычисляем длину вектора отклонения
        Dim deviation As Double = Math.Sqrt(dx * dx + dy * dy)

        ' Учитываем влияние контрольных точек
        Dim controlDeviation As Double =
            Distance(P1, LineProjection(P1, P0, P3)) +
            Distance(P2, LineProjection(P2, P0, P3))

        Return deviation + controlDeviation / 4
    End Function

    Function BezierPoint(ByVal P0 As PointF,
                        ByVal P1 As PointF,
                        ByVal P2 As PointF,
                        ByVal P3 As PointF,
                        ByVal t As Double) As PointF
        Dim u = 1 - t
        Dim tt = t * t
        Dim uu = u * u
        Dim uuu = uu * u
        Dim ttt = tt * t

        Dim pX = uuu * P0.X + 3 * uu * t * P1.X + 3 * u * tt * P2.X + ttt * P3.X
        Dim pY = uuu * P0.Y + 3 * uu * t * P1.Y + 3 * u * tt * P2.Y + ttt * P3.Y

        Return New PointF(pX, pY)
    End Function

    Function Distance(ByVal p1 As PointF, ByVal p2 As PointF) As Double
        Dim dx = p2.X - p1.X
        Dim dy = p2.Y - p1.Y
        Return Math.Sqrt(dx * dx + dy * dy)
    End Function

    Function LineProjection(ByVal point As PointF,
                           ByVal lineStart As PointF,
                           ByVal lineEnd As PointF) As PointF
        Dim dx = lineEnd.X - lineStart.X
        Dim dy = lineEnd.Y - lineStart.Y
        Dim t = ((point.X - lineStart.X) * dx + (point.Y - lineStart.Y) * dy) /
                (dx * dx + dy * dy)

        Return New PointF(
            lineStart.X + t * dx,
            lineStart.Y + t * dy
        )
    End Function
    Function AdaptiveBezierApproximation(ByVal P0 As PointF,
                                     ByVal P1 As PointF,
                                     ByVal P2 As PointF,
                                     ByVal P3 As PointF,
                                     ByVal tolerance As Double,
                                     ByRef points As List(Of PointF)) As Boolean

        ' Добавляем начальную точку
        points.Add(P0)

        ' Вычисляем отклонение
        Dim deviation As Double = CalculateDeviation(P0, P1, P2, P3)

        ' Если отклонение меньше порога
        If deviation < tolerance Then
            ' Добавляем конечную точку
            points.Add(P3)
            Return True
        End If

        ' Разбиваем кривую
        Dim m1 = BezierMidPoint(P0, P1)
        Dim m2 = BezierMidPoint(P1, P2)
        Dim m3 = BezierMidPoint(P2, P3)
        Dim m4 = BezierMidPoint(m1, m2)
        Dim m5 = BezierMidPoint(m2, m3)
        Dim m6 = BezierMidPoint(m4, m5)

        ' Рекурсивно обрабатываем части
        Return AdaptiveBezierApproximation(P0, m1, m4, m6, tolerance, points) AndAlso
               AdaptiveBezierApproximation(m6, m5, m3, P3, tolerance, points)
    End Function

    Function BezierMidPoint(ByVal p1 As PointF, ByVal p2 As PointF) As PointF
        Return New PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2)
    End Function
End Module
