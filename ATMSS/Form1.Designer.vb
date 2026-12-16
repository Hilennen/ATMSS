<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.LOGINbutton = New ATMSS.RoundedActionButton()
        Me.HeaderLbl = New System.Windows.Forms.Label()
        Me.ClearButton = New ATMSS.RoundedActionButton()
        Me.accnumbox = New System.Windows.Forms.TextBox()
        Me.pinbox = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.OutputLabel1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LOGINbutton
        '
        Me.LOGINbutton.BackColor = System.Drawing.Color.Transparent
        Me.LOGINbutton.BorderColor = System.Drawing.Color.Silver
        Me.LOGINbutton.BorderThickness = 2.5!
        Me.LOGINbutton.CornerRadius = 5
        Me.LOGINbutton.FillColor = System.Drawing.Color.SteelBlue
        Me.LOGINbutton.FlatAppearance.BorderSize = 0
        Me.LOGINbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.LOGINbutton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LOGINbutton.ForeColor = System.Drawing.Color.Black
        Me.LOGINbutton.Location = New System.Drawing.Point(319, 246)
        Me.LOGINbutton.Name = "LOGINbutton"
        Me.LOGINbutton.Size = New System.Drawing.Size(116, 42)
        Me.LOGINbutton.TabIndex = 5
        Me.LOGINbutton.Tag = "Login"
        Me.LOGINbutton.Text = "Login"
        Me.LOGINbutton.TextColor = System.Drawing.Color.Black
        Me.LOGINbutton.UseVisualStyleBackColor = False
        '
        'HeaderLbl
        '
        Me.HeaderLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HeaderLbl.Location = New System.Drawing.Point(80, 23)
        Me.HeaderLbl.Name = "HeaderLbl"
        Me.HeaderLbl.Size = New System.Drawing.Size(470, 25)
        Me.HeaderLbl.TabIndex = 19
        Me.HeaderLbl.Tag = "HeaderText"
        Me.HeaderLbl.Text = "ATMSS LOGIN"
        Me.HeaderLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'ClearButton
        '
        Me.ClearButton.BackColor = System.Drawing.Color.Transparent
        Me.ClearButton.BorderColor = System.Drawing.Color.Silver
        Me.ClearButton.BorderThickness = 2.5!
        Me.ClearButton.CornerRadius = 5
        Me.ClearButton.FillColor = System.Drawing.Color.SteelBlue
        Me.ClearButton.FlatAppearance.BorderSize = 0
        Me.ClearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ClearButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ClearButton.ForeColor = System.Drawing.Color.Black
        Me.ClearButton.Location = New System.Drawing.Point(200, 246)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(116, 42)
        Me.ClearButton.TabIndex = 20
        Me.ClearButton.Text = "Clear"
        Me.ClearButton.TextColor = System.Drawing.Color.Black
        Me.ClearButton.UseVisualStyleBackColor = False
        '
        'accnumbox
        '
        Me.accnumbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.accnumbox.Location = New System.Drawing.Point(206, 107)
        Me.accnumbox.Name = "accnumbox"
        Me.accnumbox.Size = New System.Drawing.Size(221, 23)
        Me.accnumbox.TabIndex = 21
        '
        'pinbox
        '
        Me.pinbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.pinbox.Location = New System.Drawing.Point(208, 185)
        Me.pinbox.Name = "pinbox"
        Me.pinbox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.pinbox.Size = New System.Drawing.Size(221, 23)
        Me.pinbox.TabIndex = 22
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Label1.Location = New System.Drawing.Point(82, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(470, 25)
        Me.Label1.TabIndex = 23
        Me.Label1.Tag = "HeaderText"
        Me.Label1.Text = "Account Number:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Label2.Location = New System.Drawing.Point(82, 157)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(470, 25)
        Me.Label2.TabIndex = 24
        Me.Label2.Tag = "HeaderText"
        Me.Label2.Text = "PIN:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'OutputLabel1
        '
        Me.OutputLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.OutputLabel1.Location = New System.Drawing.Point(81, 211)
        Me.OutputLabel1.Name = "OutputLabel1"
        Me.OutputLabel1.Size = New System.Drawing.Size(470, 31)
        Me.OutputLabel1.TabIndex = 25
        Me.OutputLabel1.Tag = "Output"
        Me.OutputLabel1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.OutputLabel1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pinbox)
        Me.Controls.Add(Me.accnumbox)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.HeaderLbl)
        Me.Controls.Add(Me.LOGINbutton)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LOGINbutton As RoundedActionButton
    Friend WithEvents HeaderLbl As Label
    Friend WithEvents ClearButton As RoundedActionButton
    Friend WithEvents accnumbox As TextBox
    Friend WithEvents pinbox As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents OutputLabel1 As Label
End Class
