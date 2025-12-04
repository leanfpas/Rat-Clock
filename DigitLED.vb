Public Class DigitLED
    Inherits Label

    Private digit As Integer
    Private _maxDigit As Integer

    Public Sub New()
        Me.Font = New Font("Segoe UI", 26)

        digit = 0
        _maxDigit = 9

        Me.Text = digit.ToString()
    End Sub

    Public Property MaxDigit As Integer
        Get
            Return _maxDigit
        End Get
        Set(value As Integer)
            _maxDigit = value
        End Set
    End Property

    Public Sub SetColour(colour As Color)
        Me.ForeColor = colour
    End Sub

    Public Sub SetDigit(value As Integer)
        If value >= 0 AndAlso value <= _maxDigit Then
            digit = value
            Me.Text = digit.ToString()
        End If
    End Sub

    Public Function GetDigit() As String
        Return digit.ToString()
    End Function
End Class
