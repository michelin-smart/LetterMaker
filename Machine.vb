Imports System.ComponentModel
<Serializable>
Public Class Machine

    Private _axes As New List(Of Axe)
    Public Property MachineID As String
    Public Property SerialNo As String
    Public Property Axes() As List(Of Axe)
        Get
            Return _axes
        End Get
        Set(ByVal value As List(Of Axe))
            _axes = value
        End Set
    End Property
End Class
Public Class Stepper
    ' Private _axis As Axes
    Private _dirpin As Pin
    Private _steppin As Pin
    Private _enablepin As Pin
    Private _stepspermm As Double
    Private _linearaccel As Integer
    'Private _endstop As Boolean
    'Public Property EndStop() As Boolean
    '    Get
    '        Return _endstop
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _endstop = value
    '    End Set
    'End Property
    Public Property LinearAcceleration() As Integer
        Get
            Return _linearaccel
        End Get
        Set(ByVal value As Integer)
            _linearaccel = value
        End Set
    End Property
    Public Property StepsPerMM() As Double
        Get
            Return _stepspermm
        End Get
        Set(ByVal value As Double)
            _stepspermm = value
        End Set
    End Property
    Public Property EnablePin() As Pin
        Get
            Return _enablepin
        End Get
        Set(ByVal value As Pin)
            _enablepin = value
        End Set
    End Property
    Public Property StepPin() As Pin
        Get
            Return _steppin
        End Get
        Set(ByVal value As Pin)
            _steppin = value
        End Set
    End Property
    Public Property DirPin() As Pin
        Get
            Return _dirpin
        End Get
        Set(ByVal value As Pin)
            _dirpin = value
        End Set
    End Property
    'Public Property Axis() As Axes
    '    Get
    '        Return _axis
    '    End Get
    '    Set(ByVal value As Axes)
    '        _axis = value
    '    End Set
    'End Property

End Class
Public Structure Pin
    Public Number As Byte
    Public Inverted As Boolean
    Public Sub New(number As Short, inverted As Boolean)
        Me.Number = number
        Me.Inverted = inverted
    End Sub
End Structure
Public Enum AxesNames
    X
    Y
    Z
    A
    B
End Enum
Public Class Axe
    Private _Name As AxesNames
    Private _endstop As Pin
    Private _drivertype As DriverType
    Private _driver As Driver
    Public Property Drivertype() As DriverType
        Get
            Return _drivertype
        End Get
        Set(ByVal value As DriverType)
            If _drivertype = DriverType.Stepper Then
                ' _driver = Driver.Stepper
                OnPropertyChanged(NameOf(value))
            End If
            '_drivertype = value
        End Set
    End Property
    Public Property Driver() As Driver
        Get
            Return _driver
        End Get
        Set(ByVal value As Driver)
            _driver = value
        End Set
    End Property
    Public Property EndStop() As Pin
        Get
            Return _endstop
        End Get
        Set(ByVal value As Pin)
            _endstop = value
        End Set
    End Property
    Public Property Name() As AxesNames
        Get
            Return _Name
        End Get
        Set(ByVal value As AxesNames)
            _Name = value
        End Set
    End Property
    Public Event PropertyChanged(sender As Object, e As PropertyChangedEventArgs)
    Protected Sub OnPropertyChanged(propertyName As String)
        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))

    End Sub
End Class
Public Class PinDriver

    Public Property Name As String
    Private _pin As Pin
    Public Property Pin() As Pin
        Get
            Return _pin
        End Get
        Set(ByVal value As Pin)
            _pin = value
        End Set
    End Property
    'Public Sub High()
    '    _pin.
    'End Sub
End Class
Public Class Driver
    Public Property Stepper As Stepper
    Public Property Pindriver As PinDriver
End Class
Public Enum DriverType
    Stepper
    PinDriver
End Enum
