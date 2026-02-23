Imports System.Drawing.Drawing2D
Imports System.Drawing
Module Graphics
    'Dim h As Single = AllShapes.Height : Dim w As Single = AllShapes.Width
    Public dh As Single = AllShapes.LeftBottomPoint.Y
    Public dw As Single = AllShapes.LeftBottomPoint.X


    Public Function PointFToPoint(Pf As PointF) As Point
        Dim p As New Point
        p.X = CInt(Pf.X) : p.Y = CInt(Pf.Y)
        Return p
    End Function

    Public Function GetSystemDPI() As Integer
        Return CInt(SystemInformation.PrimaryMonitorSize.Width /
               SystemInformation.VirtualScreen.Width * 96)
    End Function
End Module
