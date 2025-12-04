<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AlarmPanel
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        ListBox1 = New ListBox()
        OnCheckbox = New CheckBox()
        TimePanel1 = New TimePanel()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 15
        ListBox1.Items.AddRange(New Object() {"Rats Birthday Mixtape", "Year of the Rats", "We're the Rats", "Raturday", "Harmonica Rat", "Literal Rat Noises"})
        ListBox1.Location = New Point(169, 161)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(120, 94)
        ListBox1.TabIndex = 1
        ' 
        ' OnCheckbox
        ' 
        OnCheckbox.AutoSize = True
        OnCheckbox.Location = New Point(220, 127)
        OnCheckbox.Name = "OnCheckbox"
        OnCheckbox.Size = New Size(69, 19)
        OnCheckbox.TabIndex = 2
        OnCheckbox.Text = "Turn On"
        OnCheckbox.UseVisualStyleBackColor = True
        ' 
        ' TimePanel1
        ' 
        TimePanel1.IsAlarm = True
        TimePanel1.Location = New Point(3, 3)
        TimePanel1.Name = "TimePanel1"
        TimePanel1.Size = New Size(286, 118)
        TimePanel1.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.Enabled = False
        Button1.Image = My.Resources.Resources.Spinning_Rat
        Button1.Location = New Point(15, 127)
        Button1.Name = "Button1"
        Button1.Size = New Size(128, 128)
        Button1.TabIndex = 4
        Button1.UseVisualStyleBackColor = True
        ' 
        ' AlarmPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(Button1)
        Controls.Add(TimePanel1)
        Controls.Add(OnCheckbox)
        Controls.Add(ListBox1)
        Name = "AlarmPanel"
        Size = New Size(302, 272)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents OnCheckbox As CheckBox
    Friend WithEvents TimePanel1 As TimePanel
    Friend WithEvents Button1 As Button

End Class
