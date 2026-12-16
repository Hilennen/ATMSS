<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Changepin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ConfirmNewPIN = New System.Windows.Forms.TextBox()
        Me.OldPIN = New System.Windows.Forms.TextBox()
        Me.Back = New ATMSS.RoundedActionButton()
        Me.Change = New ATMSS.RoundedActionButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.NewPIN = New System.Windows.Forms.TextBox()
        Me.OutputLabel2 = New System.Windows.Forms.Label()
        Me.HeaderLbl = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.Label2.Location = New System.Drawing.Point(86, 197)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(470, 21)
        Me.Label2.TabIndex = 31
        Me.Label2.Tag = "HeaderText"
        Me.Label2.Text = "Confirm new PIN:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Label1.Location = New System.Drawing.Point(86, 75)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(470, 20)
        Me.Label1.TabIndex = 30
        Me.Label1.Tag = "HeaderText"
        Me.Label1.Text = "Old PIN:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'ConfirmNewPIN
        '
        Me.ConfirmNewPIN.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.ConfirmNewPIN.Location = New System.Drawing.Point(212, 220)
        Me.ConfirmNewPIN.Name = "ConfirmNewPIN"
        Me.ConfirmNewPIN.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.ConfirmNewPIN.Size = New System.Drawing.Size(221, 23)
        Me.ConfirmNewPIN.TabIndex = 29
        Me.ConfirmNewPIN.Tag = "ConfirmNewPIN"
        '
        'OldPIN
        '
        Me.OldPIN.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.OldPIN.Location = New System.Drawing.Point(210, 97)
        Me.OldPIN.Name = "OldPIN"
        Me.OldPIN.Size = New System.Drawing.Size(221, 23)
        Me.OldPIN.TabIndex = 28
        Me.OldPIN.Tag = "OldPIN"
        '
        'Back
        '
        Me.Back.BackColor = System.Drawing.Color.Transparent
        Me.Back.BorderColor = System.Drawing.Color.Silver
        Me.Back.BorderThickness = 2.5!
        Me.Back.CornerRadius = 5
        Me.Back.FillColor = System.Drawing.Color.SteelBlue
        Me.Back.FlatAppearance.BorderSize = 0
        Me.Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Back.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Back.ForeColor = System.Drawing.Color.Black
        Me.Back.Location = New System.Drawing.Point(204, 272)
        Me.Back.Name = "Back"
        Me.Back.Size = New System.Drawing.Size(116, 42)
        Me.Back.TabIndex = 27
        Me.Back.Tag = "Back"
        Me.Back.Text = "Back"
        Me.Back.TextColor = System.Drawing.Color.Black
        Me.Back.UseVisualStyleBackColor = False
        '
        'Change
        '
        Me.Change.BackColor = System.Drawing.Color.Transparent
        Me.Change.BorderColor = System.Drawing.Color.Silver
        Me.Change.BorderThickness = 2.5!
        Me.Change.CornerRadius = 5
        Me.Change.FillColor = System.Drawing.Color.SteelBlue
        Me.Change.FlatAppearance.BorderSize = 0
        Me.Change.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Change.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Change.ForeColor = System.Drawing.Color.Black
        Me.Change.Location = New System.Drawing.Point(323, 272)
        Me.Change.Name = "Change"
        Me.Change.Size = New System.Drawing.Size(116, 42)
        Me.Change.TabIndex = 25
        Me.Change.Tag = "Change"
        Me.Change.Text = "Change"
        Me.Change.TextColor = System.Drawing.Color.Black
        Me.Change.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!)
        Me.Label3.Location = New System.Drawing.Point(85, 149)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(470, 21)
        Me.Label3.TabIndex = 33
        Me.Label3.Tag = "HeaderText"
        Me.Label3.Text = "new PIN:"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'NewPIN
        '
        Me.NewPIN.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.NewPIN.Location = New System.Drawing.Point(211, 172)
        Me.NewPIN.Name = "NewPIN"
        Me.NewPIN.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.NewPIN.Size = New System.Drawing.Size(221, 23)
        Me.NewPIN.TabIndex = 32
        Me.NewPIN.Tag = "NewPIN"
        '
        'OutputLabel2
        '
        Me.OutputLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.OutputLabel2.Location = New System.Drawing.Point(85, 247)
        Me.OutputLabel2.Name = "OutputLabel2"
        Me.OutputLabel2.Size = New System.Drawing.Size(470, 23)
        Me.OutputLabel2.TabIndex = 51
        Me.OutputLabel2.Tag = "Output"
        Me.OutputLabel2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'HeaderLbl
        '
        Me.HeaderLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HeaderLbl.Location = New System.Drawing.Point(85, 26)
        Me.HeaderLbl.Name = "HeaderLbl"
        Me.HeaderLbl.Size = New System.Drawing.Size(470, 34)
        Me.HeaderLbl.TabIndex = 52
        Me.HeaderLbl.Tag = "HeaderText"
        Me.HeaderLbl.Text = "Change PIN"
        Me.HeaderLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Changepin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.NewPIN)
        Me.Controls.Add(Me.HeaderLbl)
        Me.Controls.Add(Me.OutputLabel2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ConfirmNewPIN)
        Me.Controls.Add(Me.OldPIN)
        Me.Controls.Add(Me.Back)
        Me.Controls.Add(Me.Change)
        Me.Name = "Changepin"
        Me.Text = "Changepin"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ConfirmNewPIN As TextBox
    Friend WithEvents OldPIN As TextBox
    Friend WithEvents Back As RoundedActionButton
    Friend WithEvents Change As RoundedActionButton
    Friend WithEvents Label3 As Label
    Friend WithEvents NewPIN As TextBox
    Friend WithEvents OutputLabel2 As Label
    Friend WithEvents HeaderLbl As Label
End Class
