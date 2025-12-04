Public Class Clock
    Private settingTime As Boolean = False
    Private _now As Date = Now()
    Private timeDifference As TimeSpan = _now.Subtract(_now)
    Private dateStr As String = Format(_now.Subtract(timeDifference), "hhmm tt")
    Private timePanels(3) As TimePanel
    Private currentClock As TimePanel
    Private nextMaxDigit As Integer = 9
    Dim buttons(9) As Button

    Private Sub MyForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        buttons(0) = Button0
        buttons(1) = Button1
        buttons(2) = Button2
        buttons(3) = Button3
        buttons(4) = Button4
        buttons(5) = Button5
        buttons(6) = Button6
        buttons(7) = Button7
        buttons(8) = Button8
        buttons(9) = Button9

        timePanels(0) = ClockPanel
        timePanels(1) = AlarmPanel1.TimePanel1
        timePanels(2) = AlarmPanel2.TimePanel1
        timePanels(3) = AlarmPanel3.TimePanel1

        currentClock = ClockPanel
        ClockPanel.SetTime(Format(_now, "hhmm tt"))
        Me.Size = New Size(350, 370)
        AlarmPanel2.Button1.Image = My.Resources.dancing_rat1
        AlarmPanel3.Button1.Image = My.Resources.rat1
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer.Tick
        _now = New DateTime(Now.Year, Now.Month, Now.Day, Now.Hour, Now.Minute, 0)
        Dim timeTrack As String = Format(_now.Subtract(timeDifference), "hhmm tt")
        If Not (dateStr = timeTrack) Then

            If timeTrack.Substring(0, 4) = "1200" Then
                ClockPanel.ToggleIndicator()
            End If

            dateStr = timeTrack
            If Not settingTime Then
                ClockPanel.SetTime(dateStr)
            End If

            For i As Integer = 1 To 3
                If timePanels(i).GetTime() = dateStr Then
                    Dim alarm As AlarmPanel = timePanels(i).Parent

                    If alarm.OnCheckbox.Checked Then
                        TabControl1.SelectedIndex = i
                        alarm.Button1.Enabled = True
                        alarm.playSong()
                    End If

                End If
            Next
        End If
    End Sub

    Private Sub Button_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button2.Click, Button0.Click, Button7.Click, Button8.Click, Button9.Click, Button6.Click, Button5.Click, Button4.Click, Button3.Click
        Dim button As Button = sender
        Dim value As Integer = Convert.ToInt32(button.Text)
        nextMaxDigit = currentClock.SetDigits(value)

        For i As Integer = 0 To 9
            If i <= nextMaxDigit Then
                buttons(i).Enabled = True
            Else
                buttons(i).Enabled = False
            End If
        Next

        If nextMaxDigit = -1 Then
            ButtonOK.Enabled = True
        End If
    End Sub

    Private Sub ClockPanel_SetClicked(sender As Object, e As EventArgs) Handles ClockPanel.SetClicked, AlarmPanel1.AlarmSetClicked, AlarmPanel2.AlarmSetClicked, AlarmPanel3.AlarmSetClicked
        currentClock = sender
        Me.Size = New Size(570, 370)
        settingTime = True
        Keypad.Visible = True
        currentClock.TensHour.SetColour(Color.Red)
        For Each panel As TimePanel In timePanels
            panel.ToggleButtons()
        Next
        For i As Integer = 0 To 1
            buttons(i).Enabled = True
        Next

    End Sub

    Private Sub ButtonCancel_Click(sender As Object, e As EventArgs) Handles ButtonCancel.Click
        Me.Size = New Size(350, 370)
        settingTime = False
        Keypad.Visible = False
        ButtonOK.Enabled = False
        For Each panel As TimePanel In timePanels
            panel.ToggleButtons()
        Next
        currentClock.CancelSetDigits()
    End Sub

    Private Sub ButtonOK_Click(sender As Object, e As EventArgs) Handles ButtonOK.Click
        Me.Size = New Size(350, 370)
        settingTime = False
        Keypad.Visible = False
        ButtonOK.Enabled = False
        currentClock.UpdateSavedTime()
        For Each panel As TimePanel In timePanels
            panel.ToggleButtons()
        Next

        timeDifference = _now.Subtract(DateTime.ParseExact(ClockPanel.GetTime, "hhmm tt", System.Globalization.CultureInfo.InvariantCulture))
    End Sub




    'Following is to sync checkboxes
    Private Sub AlarmPanel1_CheckboxClicked(sender As Object, e As EventArgs) Handles AlarmPanel1.CheckboxClicked
        CheckBox1.Checked = Not CheckBox1.Checked
    End Sub

    Private Sub AlarmPanel2_CheckboxClicked(sender As Object, e As EventArgs) Handles AlarmPanel2.CheckboxClicked
        CheckBox2.Checked = Not CheckBox2.Checked
    End Sub

    Private Sub AlarmPanel3_CheckboxClicked(sender As Object, e As EventArgs) Handles AlarmPanel3.CheckboxClicked
        CheckBox3.Checked = Not CheckBox3.Checked
    End Sub

    Private Sub CheckBox1_Click(sender As Object, e As EventArgs) Handles CheckBox1.Click
        AlarmPanel1.CheckboxToggle()
    End Sub

    Private Sub CheckBox2_Click(sender As Object, e As EventArgs) Handles CheckBox2.Click
        AlarmPanel2.CheckboxToggle()
    End Sub

    Private Sub CheckBox3_Click(sender As Object, e As EventArgs) Handles CheckBox3.Click
        AlarmPanel3.CheckboxToggle()
    End Sub

    Private Sub ClockPanel_ClockReset(sender As Object, e As EventArgs) Handles ClockPanel.ClockReset
        timeDifference = _now.Subtract(_now)
    End Sub
End Class
