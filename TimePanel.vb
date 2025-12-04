Imports System.Drawing.Text

Public Class TimePanel

    Public Event SetClicked(sender As Object, e As EventArgs)
    Public Event ClockReset(sender As Object, e As EventArgs)
    Dim digits(3) As DigitLED
    Private savedTime As String = "0000"
    Private savedIndicator As String = "AM"
    Private digitCount As Integer = 0

    Private Sub MyControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        digits(0) = TensHour
        digits(1) = OnesHour
        digits(2) = TensMinute
        digits(3) = OnesMinute
    End Sub

    Private _isAlarm As Boolean = True
    Public Property IsAlarm As Boolean
        Get
            Return _isAlarm
        End Get
        Set(value As Boolean)
            _isAlarm = value
        End Set

    End Property
    Public Sub SetTime(time As String)
        For i As Integer = 0 To 3
            digits(i).SetDigit(Convert.ToInt32(time(i).ToString()))
        Next
        UpdateSavedTime()
    End Sub

    Public Sub UpdateSavedTime()
        savedTime = ""
        For Each digit As DigitLED In digits
            savedTime = savedTime & digit.GetDigit
        Next
    End Sub

    Private Sub UpdateIndicator()
        If AMindicator.Checked = True Then
            savedIndicator = "AM"
        Else
            savedIndicator = "PM"
        End If
    End Sub

    Public Function GetTime() As String
        Return savedTime & " " & savedIndicator
    End Function

    Public Function SetDigits(value As Integer) As Integer
        digits(digitCount).SetDigit(value)
        digits(digitCount).SetColour(Color.Black)
        If digitCount = 3 Then
            digitCount = 0
            Return -1

        Else
            digitCount = digitCount + 1
            digits(digitCount).SetColour(Color.Red)
            If (digitCount = 1 And value = 1) Then
                Return 2
            End If
            Return digits(digitCount).MaxDigit
        End If
    End Function

    Public Sub CancelSetDigits()
        digits(digitCount).SetColour(Color.Black)
        digitCount = 0
        SetTime(GetTime)
    End Sub

    Public Sub ToggleButtons()
        SetButton.Enabled = Not SetButton.Enabled
        ResetButton.Enabled = Not ResetButton.Enabled
    End Sub

    Private Sub SetButton_Click(sender As Object, e As EventArgs) Handles SetButton.Click
        For Each digit As DigitLED In digits
            digit.SetDigit(0)
        Next
        AMindicator.Checked = True
        RaiseEvent SetClicked(Me, e)
    End Sub

    Private Sub ResetButton_Click(sender As Object, e As EventArgs) Handles ResetButton.Click
        If _isAlarm Then
            AMindicator.Checked = True
            For Each digit As DigitLED In digits
                digit.SetDigit(0)
            Next
        Else
            Dim _now As String = Format(Now(), "hhmm tt")
            SetTime(_now)
            If _now.Substring(5, 2) = "AM" Then
                AMindicator.Checked = True
            Else
                PMindicator.Checked = True
            End If
            RaiseEvent ClockReset(Me, e)
        End If
        UpdateSavedTime()
    End Sub

    Public Sub ToggleIndicator()
        If AMindicator.Checked = True Then
            PMindicator.Checked = True
        Else
            AMindicator.Checked = True
        End If
        UpdateIndicator()
    End Sub

    Private Sub indicator_Click(sender As Object, e As EventArgs) Handles AMindicator.Click, PMindicator.Click
        UpdateIndicator()
    End Sub

End Class
