Imports Newtonsoft.Json.Linq
Module JSONParser

    Public AllShapes As New ShapesCollection

    Public Class JsonReader

        Public Sub ReadJsonFromClipboard()
            Try
                ' Проверяем, есть ли данные в буфере обмена
                If Clipboard.ContainsText Then
                    Dim jsonText As String = Clipboard.GetText()

                    ' Парсим JSON
                    Dim jsonObject As JObject = JObject.Parse(jsonText)

                    ' Пример обработки данных
                    ProcessJson2ver(jsonObject)

                Else
                    MessageBox.Show("В буфере обмена нет текстовых данных")
                    Exit Sub
                End If

            Catch ex As Exception
                MessageBox.Show("Ошибка при чтении JSON: " & ex.Message)
                Exit Sub
            End Try
        End Sub

        'Private Sub ProcessJson(jsonObject As JObject)
        '    Dim totalLength As Double = 0
        '    Dim pathID As Integer = 1
        '    Dim ptPrev As PointF
        '    Try
        '        ' Пример доступа к данным
        '        If jsonObject.ContainsKey("shapes") Then
        '            Dim Jpaths As JArray = jsonObject("shapes")
        '            ReDim DrawPoints(1)
        '            For Each path In Jpaths
        '                Dim segments As JArray = path("segments")
        '                Dim ShapeID As Integer = 0
        '                For Each segment In segments

        '                    Dim segmentType As String = segment("type").ToString()
        '                    Dim x As Double = segment("x").ToObject(Of Double)()
        '                    Dim y As Double = segment("y").ToObject(Of Double)()
        '                    ' Console.WriteLine(segmentType)

        '                    Select Case segmentType

        '                        Case "move"
        '                            Dim stp As New WorkPoint(0, ActionType.Slot, 0)
        '                            Dim pt As New PointF(x, y)
        '                            ptPrev = pt
        '                            ScreenPoints.Add(pt)

        '                            Letter.Add(stp)
        '                            Console.WriteLine(stp.ToString)
        '                        Case "line"
        '                            Dim pt As New PointF(x, y)
        '                            totalLength += Distance(ptPrev, pt) + My.Settings.DeltaDistance

        '                            ptPrev = pt
        '                            ScreenPoints.Add(pt)

        '                            'MsgBox(totalLength)
        '                            Dim stp As New WorkPoint(totalLength, ActionType.Slot, 0)
        '                            Letter.Add(stp)
        '                            Console.WriteLine(stp.ToString)
        '                        Case "curve"
        '                            Dim pt As New PointF(x, y)
        '                            Dim cp1x, cp1y, cp2x, cp2y As Double
        '                            cp1x = segment("control1")("x").ToObject(Of Double)()
        '                            cp1y = segment("control1")("y").ToObject(Of Double)()
        '                            cp2x = segment("control2")("x").ToObject(Of Double)()
        '                            cp2y = segment("control2")("y").ToObject(Of Double)()
        '                            Dim p0 As PointF = ptPrev
        '                            Dim p3 = pt 'As New PointF(x, y)
        '                            Dim p1 As New PointF(cp1x, cp1y)
        '                            Dim p2 As New PointF(cp2x, cp2y)
        '                            ptPrev = pt
        '                            tempPoints.Clear()
        '                            AdaptiveBezierApproximation(p0, p1, p2, p3, 0.1F, tempPoints)

        '                            Dim temparr() As PointF = tempPoints.Distinct.ToArray()
        '                            ScreenPoints.AddRange(temparr)
        '                            'MsgBox(temparr.Length)

        '                            'For k As Integer = 0 To temparr.Length - 1

        '                            '    Console.WriteLine(temparr(k).ToString)
        '                            'Next
        '                            Console.WriteLine("Total:" & temparr.Length)
        '                            For n As Integer = 0 To temparr.Length - 2 'Step 2
        '                                Dim BendAngle As Double
        '                                totalLength += Distance(temparr(n), temparr(n + 1))
        '                                If n = 0 Then BendAngle = Math.Round(CalculateAngle(ptPrev, temparr(n), temparr(n + 1)), 2)
        '                                If n > 0 And n < temparr.Length - 2 Then
        '                                    BendAngle = Math.Round(CalculateAngle(temparr(n - 1), temparr(n), temparr(n + 1)), 2)

        '                                End If
        '                                Dim stp As New WorkPoint(totalLength, ActionType.Bend, BendAngle)
        '                                Letter.Add(stp)
        '                                Console.WriteLine(stp.ToString)

        '                            Next
        '                            ' Console.WriteLine(bendlength)



        '                    End Select


        '                    ShapeID += 1

        '                Next
        '                ReDim Preserve DrawPoints(pathID)
        '                ReDim Preserve Letters(pathID)
        '                Letters(pathID) = New List(Of WorkPoint)
        '                Letters(pathID).AddRange(Letter)
        '                DrawPoints(pathID) = New List(Of PointF)()
        '                DrawPoints(pathID).AddRange(ScreenPoints)
        '                ScreenPoints.Clear()
        '                Letter.Clear()
        '                totalLength = 0
        '                ' 
        '                pathID += 1
        '            Next
        '        End If

        '    Catch ex As Exception
        '        MessageBox.Show("Ошибка при обработке JSON: " & ex.Message)
        '    End Try
        '    Console.WriteLine(Letters(2))
        'End Sub

        Private Sub ProcessJson2ver(jsonObject As JObject)


            Try
                ' Пример доступа к данным
                If jsonObject.ContainsKey("shapes") Then
                    Dim Jpaths As JArray = jsonObject("shapes")

                    For Each path In Jpaths
                        Dim s As New Shape
                        s.WorkPoints = New List(Of WorkPoint)
                        Dim ptprev As New PointF()
                        Dim segments As JArray = path("segments")

                        For Each segment In segments

                            Dim segmentType As String = segment("type").ToString()
                            Dim x As Double = segment("x").ToObject(Of Double)()
                            Dim y As Double = segment("y").ToObject(Of Double)()

                            Dim wp As New WorkPoint With {.Point = New PointF(x, y)}

                            Select Case segmentType
                                Case "move"
                                    wp.Action = ActionType.Slot
                                    s.AddWorkPoint(wp)
                                    ptprev = wp.Point
                                    Console.WriteLine(" start " & wp.Point.ToString)
                                Case "line"
                                    wp.Action = ActionType.Slot
                                    s.AddWorkPoint(wp)
                                    ptprev = wp.Point
                                    Console.WriteLine("line " & wp.Point.ToString)
                                Case "curve"
                                    wp.Action = ActionType.Bend
                                    Dim cp1x, cp1y, cp2x, cp2y As Double
                                    cp1x = segment("control1")("x").ToObject(Of Double)()
                                    cp1y = segment("control1")("y").ToObject(Of Double)()
                                    cp2x = segment("control2")("x").ToObject(Of Double)()
                                    cp2y = segment("control2")("y").ToObject(Of Double)()

                                    Dim p0 As PointF = ptprev
                                    Dim p1 As New PointF(cp1x, cp1y)
                                    Dim p2 As New PointF(cp2x, cp2y)
                                    Dim p3 = wp.Point


                                    Dim tempPoints As New List(Of PointF)
                                    AdaptiveBezierApproximation(p0, p1, p2, p3, Var.CurveTolerance, tempPoints)

                                    Dim temparr As New List(Of PointF)
                                    temparr.AddRange(tempPoints.Distinct)

                                    For n As Integer = 1 To temparr.Count - 1
                                        Dim wp1 As New WorkPoint
                                        wp1.Action = ActionType.Bend
                                        wp1.Point = temparr(n)
                                        s.AddWorkPoint(wp1)
                                        Console.WriteLine("bend " & wp1.Point.ToString)
                                    Next
                            End Select
                            ptprev = wp.Point
                        Next
                        AllShapes.Shapes.Add(s)

                    Next

                End If

                CorrectPointByAngle(AllShapes, 18, False)
            Catch ex As Exception
                MessageBox.Show("Ошибка при обработке JSON: " & ex.Message)
            End Try

        End Sub

    End Class

End Module
