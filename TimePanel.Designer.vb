<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class TimePanel
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Label5 = New Label()
        AMindicator = New RadioButton()
        PMindicator = New RadioButton()
        SetButton = New Button()
        ResetButton = New Button()
        TensHour = New DigitLED()
        OnesHour = New DigitLED()
        TensMinute = New DigitLED()
        OnesMinute = New DigitLED()
        SuspendLayout()
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.Location = New Point(106, 24)
        Label5.Name = "Label5"
        Label5.Size = New Size(13, 21)
        Label5.TabIndex = 4
        Label5.Text = ":"
        ' 
        ' AMindicator
        ' 
        AMindicator.AutoSize = True
        AMindicator.Checked = True
        AMindicator.Location = New Point(231, 14)
        AMindicator.Name = "AMindicator"
        AMindicator.Size = New Size(44, 19)
        AMindicator.TabIndex = 5
        AMindicator.TabStop = True
        AMindicator.Text = "AM"
        AMindicator.UseVisualStyleBackColor = True
        ' 
        ' PMindicator
        ' 
        PMindicator.AutoSize = True
        PMindicator.Location = New Point(231, 39)
        PMindicator.Name = "PMindicator"
        PMindicator.Size = New Size(43, 19)
        PMindicator.TabIndex = 6
        PMindicator.Text = "PM"
        PMindicator.UseVisualStyleBackColor = True
        ' 
        ' SetButton
        ' 
        SetButton.Location = New Point(12, 73)
        SetButton.Name = "SetButton"
        SetButton.Size = New Size(107, 34)
        SetButton.TabIndex = 7
        SetButton.Text = "Set"
        SetButton.UseVisualStyleBackColor = True
        ' 
        ' ResetButton
        ' 
        ResetButton.Location = New Point(168, 73)
        ResetButton.Name = "ResetButton"
        ResetButton.Size = New Size(107, 34)
        ResetButton.TabIndex = 8
        ResetButton.Text = "Reset"
        ResetButton.UseVisualStyleBackColor = True
        ' 
        ' TensHour
        ' 
        TensHour.AutoSize = True
        TensHour.Font = New Font("Segoe UI", 26F, FontStyle.Regular, GraphicsUnit.Point)
        TensHour.Location = New Point(12, 11)
        TensHour.MaxDigit = 1
        TensHour.Name = "TensHour"
        TensHour.Size = New Size(39, 47)
        TensHour.TabIndex = 9
        TensHour.Text = "0"
        ' 
        ' OnesHour
        ' 
        OnesHour.AutoSize = True
        OnesHour.Font = New Font("Segoe UI", 26F, FontStyle.Regular, GraphicsUnit.Point)
        OnesHour.Location = New Point(57, 11)
        OnesHour.MaxDigit = 9
        OnesHour.Name = "OnesHour"
        OnesHour.Size = New Size(39, 47)
        OnesHour.TabIndex = 10
        OnesHour.Text = "0"
        ' 
        ' TensMinute
        ' 
        TensMinute.AutoSize = True
        TensMinute.Font = New Font("Segoe UI", 26F, FontStyle.Regular, GraphicsUnit.Point)
        TensMinute.Location = New Point(129, 11)
        TensMinute.MaxDigit = 5
        TensMinute.Name = "TensMinute"
        TensMinute.Size = New Size(39, 47)
        TensMinute.TabIndex = 11
        TensMinute.Text = "0"
        ' 
        ' OnesMinute
        ' 
        OnesMinute.AutoSize = True
        OnesMinute.Font = New Font("Segoe UI", 26F, FontStyle.Regular, GraphicsUnit.Point)
        OnesMinute.Location = New Point(174, 11)
        OnesMinute.MaxDigit = 9
        OnesMinute.Name = "OnesMinute"
        OnesMinute.Size = New Size(39, 47)
        OnesMinute.TabIndex = 12
        OnesMinute.Text = "0"
        ' 
        ' TimePanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        Controls.Add(TensHour)
        Controls.Add(ResetButton)
        Controls.Add(SetButton)
        Controls.Add(PMindicator)
        Controls.Add(AMindicator)
        Controls.Add(Label5)
        Controls.Add(OnesHour)
        Controls.Add(TensMinute)
        Controls.Add(OnesMinute)
        Name = "TimePanel"
        Size = New Size(286, 118)
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label5 As Label
    Friend WithEvents AMindicator As RadioButton
    Friend WithEvents PMindicator As RadioButton
    Friend WithEvents SetButton As Button
    Friend WithEvents ResetButton As Button
    Friend WithEvents TensHour As DigitLED
    Friend WithEvents OnesHour As DigitLED
    Friend WithEvents TensMinute As DigitLED
    Friend WithEvents OnesMinute As DigitLED

End Class
