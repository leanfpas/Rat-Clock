<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Clock
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        ClockPanel = New TimePanel()
        PictureBox1 = New PictureBox()
        CheckBox3 = New CheckBox()
        CheckBox2 = New CheckBox()
        CheckBox1 = New CheckBox()
        TabPage2 = New TabPage()
        AlarmPanel1 = New AlarmPanel()
        TabPage3 = New TabPage()
        AlarmPanel2 = New AlarmPanel()
        TabPage4 = New TabPage()
        AlarmPanel3 = New AlarmPanel()
        Keypad = New Panel()
        ButtonCancel = New Button()
        ButtonOK = New Button()
        Button0 = New Button()
        Button9 = New Button()
        Button8 = New Button()
        Button7 = New Button()
        Button6 = New Button()
        Button5 = New Button()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        Button1 = New Button()
        Timer = New Timer(components)
        TabControl1.SuspendLayout()
        TabPage1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        TabPage2.SuspendLayout()
        TabPage3.SuspendLayout()
        TabPage4.SuspendLayout()
        Keypad.SuspendLayout()
        SuspendLayout()
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Controls.Add(TabPage4)
        TabControl1.Location = New Point(8, 12)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(320, 310)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.Controls.Add(ClockPanel)
        TabPage1.Controls.Add(PictureBox1)
        TabPage1.Controls.Add(CheckBox3)
        TabPage1.Controls.Add(CheckBox2)
        TabPage1.Controls.Add(CheckBox1)
        TabPage1.Location = New Point(4, 24)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(312, 282)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Clock"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' ClockPanel
        ' 
        ClockPanel.IsAlarm = False
        ClockPanel.Location = New Point(6, 6)
        ClockPanel.Name = "ClockPanel"
        ClockPanel.Size = New Size(286, 118)
        ClockPanel.TabIndex = 6
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.RatStare
        PictureBox1.Location = New Point(19, 140)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(128, 128)
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' CheckBox3
        ' 
        CheckBox3.AutoSize = True
        CheckBox3.Location = New Point(183, 224)
        CheckBox3.Name = "CheckBox3"
        CheckBox3.Size = New Size(86, 19)
        CheckBox3.TabIndex = 3
        CheckBox3.Text = "Alarm 3 On"
        CheckBox3.UseVisualStyleBackColor = True
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(183, 186)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(86, 19)
        CheckBox2.TabIndex = 2
        CheckBox2.Text = "Alarm 2 On"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(183, 148)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(86, 19)
        CheckBox1.TabIndex = 1
        CheckBox1.Text = "Alarm 1 On"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Controls.Add(AlarmPanel1)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(312, 282)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Alarm 1"
        TabPage2.UseVisualStyleBackColor = True
        ' 
        ' AlarmPanel1
        ' 
        AlarmPanel1.Location = New Point(5, 5)
        AlarmPanel1.Name = "AlarmPanel1"
        AlarmPanel1.Size = New Size(302, 272)
        AlarmPanel1.TabIndex = 0
        ' 
        ' TabPage3
        ' 
        TabPage3.Controls.Add(AlarmPanel2)
        TabPage3.Location = New Point(4, 24)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(312, 282)
        TabPage3.TabIndex = 2
        TabPage3.Text = "Alarm 2"
        TabPage3.UseVisualStyleBackColor = True
        ' 
        ' AlarmPanel2
        ' 
        AlarmPanel2.Location = New Point(5, 5)
        AlarmPanel2.Name = "AlarmPanel2"
        AlarmPanel2.Size = New Size(302, 272)
        AlarmPanel2.TabIndex = 0
        ' 
        ' TabPage4
        ' 
        TabPage4.Controls.Add(AlarmPanel3)
        TabPage4.Location = New Point(4, 24)
        TabPage4.Name = "TabPage4"
        TabPage4.Padding = New Padding(3)
        TabPage4.Size = New Size(312, 282)
        TabPage4.TabIndex = 3
        TabPage4.Text = "Alarm 3"
        TabPage4.UseVisualStyleBackColor = True
        ' 
        ' AlarmPanel3
        ' 
        AlarmPanel3.Location = New Point(5, 5)
        AlarmPanel3.Name = "AlarmPanel3"
        AlarmPanel3.Size = New Size(302, 272)
        AlarmPanel3.TabIndex = 0
        ' 
        ' Keypad
        ' 
        Keypad.BackColor = SystemColors.ControlLightLight
        Keypad.BorderStyle = BorderStyle.FixedSingle
        Keypad.Controls.Add(ButtonCancel)
        Keypad.Controls.Add(ButtonOK)
        Keypad.Controls.Add(Button0)
        Keypad.Controls.Add(Button9)
        Keypad.Controls.Add(Button8)
        Keypad.Controls.Add(Button7)
        Keypad.Controls.Add(Button6)
        Keypad.Controls.Add(Button5)
        Keypad.Controls.Add(Button4)
        Keypad.Controls.Add(Button3)
        Keypad.Controls.Add(Button2)
        Keypad.Controls.Add(Button1)
        Keypad.Location = New Point(338, 36)
        Keypad.Name = "Keypad"
        Keypad.Size = New Size(208, 282)
        Keypad.TabIndex = 1
        Keypad.Visible = False
        ' 
        ' ButtonCancel
        ' 
        ButtonCancel.Location = New Point(138, 207)
        ButtonCancel.Name = "ButtonCancel"
        ButtonCancel.Size = New Size(55, 55)
        ButtonCancel.TabIndex = 11
        ButtonCancel.Text = "Cancel"
        ButtonCancel.UseVisualStyleBackColor = True
        ' 
        ' ButtonOK
        ' 
        ButtonOK.Enabled = False
        ButtonOK.Location = New Point(16, 207)
        ButtonOK.Name = "ButtonOK"
        ButtonOK.Size = New Size(55, 55)
        ButtonOK.TabIndex = 10
        ButtonOK.Text = "OK"
        ButtonOK.UseVisualStyleBackColor = True
        ' 
        ' Button0
        ' 
        Button0.Location = New Point(77, 207)
        Button0.Name = "Button0"
        Button0.Size = New Size(55, 55)
        Button0.TabIndex = 9
        Button0.Text = "0"
        Button0.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.Enabled = False
        Button9.Location = New Point(138, 146)
        Button9.Name = "Button9"
        Button9.Size = New Size(55, 55)
        Button9.TabIndex = 8
        Button9.Text = "9"
        Button9.UseVisualStyleBackColor = True
        ' 
        ' Button8
        ' 
        Button8.Enabled = False
        Button8.Location = New Point(77, 146)
        Button8.Name = "Button8"
        Button8.Size = New Size(55, 55)
        Button8.TabIndex = 7
        Button8.Text = "8"
        Button8.UseVisualStyleBackColor = True
        ' 
        ' Button7
        ' 
        Button7.Enabled = False
        Button7.Location = New Point(16, 146)
        Button7.Name = "Button7"
        Button7.Size = New Size(55, 55)
        Button7.TabIndex = 6
        Button7.Text = "7"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Enabled = False
        Button6.Location = New Point(138, 85)
        Button6.Name = "Button6"
        Button6.Size = New Size(55, 55)
        Button6.TabIndex = 5
        Button6.Text = "6"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Enabled = False
        Button5.Location = New Point(77, 85)
        Button5.Name = "Button5"
        Button5.Size = New Size(55, 55)
        Button5.TabIndex = 4
        Button5.Text = "5"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Enabled = False
        Button4.Location = New Point(16, 85)
        Button4.Name = "Button4"
        Button4.Size = New Size(55, 55)
        Button4.TabIndex = 3
        Button4.Text = "4"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Enabled = False
        Button3.Location = New Point(138, 24)
        Button3.Name = "Button3"
        Button3.Size = New Size(55, 55)
        Button3.TabIndex = 2
        Button3.Text = "3"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Enabled = False
        Button2.Location = New Point(77, 24)
        Button2.Name = "Button2"
        Button2.Size = New Size(55, 55)
        Button2.TabIndex = 1
        Button2.Text = "2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(16, 24)
        Button1.Name = "Button1"
        Button1.Size = New Size(55, 55)
        Button1.TabIndex = 0
        Button1.Text = "1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Timer
        ' 
        Timer.Enabled = True
        Timer.Interval = 1000
        ' 
        ' Clock
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(556, 331)
        Controls.Add(Keypad)
        Controls.Add(TabControl1)
        Name = "Clock"
        Text = "Leandro's Clock"
        TabControl1.ResumeLayout(False)
        TabPage1.ResumeLayout(False)
        TabPage1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        TabPage2.ResumeLayout(False)
        TabPage3.ResumeLayout(False)
        TabPage4.ResumeLayout(False)
        Keypad.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Keypad As Panel
    Friend WithEvents Timer As Timer
    Friend WithEvents Button1 As Button
    Friend WithEvents ButtonCancel As Button
    Friend WithEvents ButtonOK As Button
    Friend WithEvents Button0 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents AlarmPanel1 As AlarmPanel
    Friend WithEvents CheckBox3 As CheckBox
    Friend WithEvents CheckBox2 As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ClockPanel As TimePanel
    Friend WithEvents AlarmPanel2 As AlarmPanel
    Friend WithEvents AlarmPanel3 As AlarmPanel

End Class
