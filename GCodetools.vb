Module GCodetools
    Public Class Command 'Команды 
        Private _feed As Double
        Private _movevalue As Double
        Private _axis As AxesNames
        Private _commandtype As MoveCommand
        Private _comment As String
        Private _answer As String
        Public Property Answer() As String
            Get
                Return _answer
            End Get
            Set(ByVal value As String)
                _answer = value
            End Set
        End Property
        Public Sub New()
            _axis = String.Empty
        End Sub
        Public Property Comment() As String
            Get
                Return _comment
            End Get
            Set(ByVal value As String)
                _comment = value
            End Set
        End Property
        Public Property CommandType() As MoveCommand
            Get
                Return _commandtype
            End Get
            Set(ByVal value As MoveCommand)
                _commandtype = value
            End Set
        End Property
        Public Property Axis() As String
            Get
                Return _axis
            End Get
            Set(ByVal value As String)
                _axis = value
            End Set
        End Property

        Public Property Feed() As String
            Get
                Return _feed
            End Get
            Set(ByVal value As String)
                _feed = value
            End Set
        End Property
        Public Property MoveValue() As Double
            Get
                Return _movevalue
            End Get
            Set(ByVal value As Double)
                _movevalue = value
            End Set
        End Property
        Public Overrides Function ToString() As String
            Return $"{_commandtype} {_axis}{_movevalue} F{_feed} ;{_comment}"
        End Function
        Public Enum MoveCommand
            G0
            G1
        End Enum
    End Class
    Public Class Macro
        Private _feed As String
        Private _name As String
        Private _commands As List(Of Command)
        Public Property Commands()
            Get
                Return _commands
            End Get
            Set(ByVal value)
                _commands = value
            End Set
        End Property
        Public Property Name() As String
            Get
                Return _name
            End Get
            Set(ByVal value As String)
                _name = value
            End Set
        End Property
        Public Property Feed() As String
            Get
                Return _feed
            End Get
            Set(ByVal value As String)
                _feed = value
            End Set
        End Property
    End Class
    Public CutMacro As New List(Of Command)
End Module
