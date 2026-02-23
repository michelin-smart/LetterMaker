'Imports Aspose.Drawing
Imports Newtonsoft.Json.Linq

Module ImportConvert
    Public WorkShapes As New ShapesCollection
    Public Sub CorrectPointByAngle(ByRef collection As ShapesCollection, minAngle As Double, remove As Boolean)
        Dim prev, curr, nexxt As WorkPoint

        Dim tempAngle As Double
        For Each shape In collection.Shapes
            shape.WorkPoints(0).Angle = 0
            shape.WorkPoints(0).Action = ActionType.Slot
            shape.WorkPoints(shape.WorkPoints.Count - 1).Action = ActionType.Slot
            For i As Integer = 1 To shape.WorkPoints.Count - 2

                prev = shape.WorkPoints(i - 1)
                curr = shape.WorkPoints(i)
                nexxt = shape.WorkPoints(i + 1)

                tempAngle = CalculateAngle(prev.Point, curr.Point, nexxt.Point)
                curr.Angle = tempAngle
                Console.WriteLine("angle " & tempAngle)
                If Math.Abs(tempAngle) < minAngle Then
                    curr.Action = ActionType.Bend
                Else curr.Action = ActionType.Slot
                End If
                If Math.Abs(tempAngle) < 2 Then
                    ' MsgBox("zero" & i)
                    curr.Action = ActionType.Deleted
                    '    'shape.RemoveWorkPoint(curr)

                End If
            Next

        Next
    End Sub
    Public Sub RemoveZeroAnglePoint()

    End Sub
    Public Sub ProcessShapes()

    End Sub
End Module
