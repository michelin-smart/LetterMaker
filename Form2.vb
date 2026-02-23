Public Class Form2
    Public slotmarker As New SlotMarker
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim comlist As New List(Of Command)
        Dim c As New Command
        c.Axis = "x"
        c.CommandType = Command.MoveCommand.G1
        comlist.Add(c)

    End Sub
End Class