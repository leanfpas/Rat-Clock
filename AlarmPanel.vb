Public Class AlarmPanel
    Public Event CheckboxClicked(sender As Object, e As EventArgs)
    Public Event AlarmSetClicked(sender As Object, e As EventArgs)
    Dim songs(5) As String

    Private Sub MyControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        songs(0) = "Media\ratbirthday.wav"
        songs(1) = "Media\YearofRats.wav"
        songs(2) = "Media\giantrat.wav"
        songs(3) = "Media\raturday.wav"
        songs(4) = "Media\veronica.wav"
        songs(5) = "Media\actualrat.wav"
        ListBox1.SelectedIndex = 0
    End Sub

    Private Sub TimePanel1_SetClicked(sender As Object, e As EventArgs) Handles TimePanel1.SetClicked
        RaiseEvent AlarmSetClicked(sender, e)
    End Sub

    Public Sub CheckboxToggle()
        OnCheckbox.Checked = Not OnCheckbox.Checked
    End Sub

    Private Sub OnCheckbox_Click(sender As Object, e As EventArgs) Handles OnCheckbox.Click
        RaiseEvent CheckboxClicked(Me, e)
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Button1.Enabled = False
        My.Computer.Audio.Stop()
    End Sub

    Public Sub playSong()
        My.Computer.Audio.Play(songs(ListBox1.SelectedIndex))
    End Sub
End Class
