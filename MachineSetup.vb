Public Class MachineSetup
    Public Bukvodel As New Machine

    Private Sub MachineSetup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub InitialMachineSetup()
        Dim X As New Axe
        X.Drivertype = DriverType.Stepper
        X.Name = "X"
        X.EndStop = New Pin(3, 0)
        With X.Driver.Stepper
            .DirPin = New Pin(5, 0)
            .StepPin = New Pin(6, 0)
            .EnablePin = New Pin(7, 1)
            .StepsPerMM = 0.08
            .LinearAcceleration = 2500
        End With
        Dim Y As New Axe
        Y.Drivertype = DriverType.Stepper
        Y.Name = "Y"
        Y.EndStop = New Pin(3, 0)
        With Y.Driver.Stepper
            .DirPin = New Pin(5, 0)
            .StepPin = New Pin(6, 0)
            .EnablePin = New Pin(7, 1)
            .StepsPerMM = 0.08
            .LinearAcceleration = 2500
        End With
        Dim Z As New Axe
        Z.Drivertype = DriverType.Stepper
        Z.Name = "Z"
        Z.EndStop = New Pin(3, 0)
        With Z.Driver.Stepper
            .DirPin = New Pin(5, 0)
            .StepPin = New Pin(6, 0)
            .EnablePin = New Pin(7, 1)
            .StepsPerMM = 0.08
            .LinearAcceleration = 2500
        End With
        Dim A As New Axe
        A.Name = "A"
        A.Drivertype = DriverType.PinDriver
        With A.Driver.Pindriver
            .Pin = New Pin(12, True)

        End With

        Bukvodel.Axes.Add(X)
        Bukvodel.Axes.Add(Y)
        Bukvodel.Axes.Add(Z)
        Bukvodel.Axes.Add(A)
    End Sub
End Class
