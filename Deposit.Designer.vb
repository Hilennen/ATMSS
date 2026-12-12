<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Deposit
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
        Me.ContinueButton = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton4 = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton5 = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton6 = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton3 = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton2 = New ATMSS.RoundedActionButton()
        Me.TransferBox = New System.Windows.Forms.TextBox()
        Me.RoundedActionButton1 = New ATMSS.RoundedActionButton()
        Me.BackButton = New ATMSS.RoundedActionButton()
        Me.OutputLabel2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.25!)
        Me.Label2.Location = New System.Drawing.Point(85, 44)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(470, 25)
        Me.Label2.TabIndex = 48
        Me.Label2.Tag = "HeaderText"
        Me.Label2.Text = "Input the amount to deposit"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'ContinueButton
        '
        Me.ContinueButton.BackColor = System.Drawing.Color.Transparent
        Me.ContinueButton.BorderColor = System.Drawing.Color.Silver
        Me.ContinueButton.BorderThickness = 2.5!
        Me.ContinueButton.CornerRadius = 5
        Me.ContinueButton.FillColor = System.Drawing.Color.SteelBlue
        Me.ContinueButton.FlatAppearance.BorderSize = 0
        Me.ContinueButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ContinueButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContinueButton.ForeColor = System.Drawing.Color.Black
        Me.ContinueButton.Location = New System.Drawing.Point(329, 251)
        Me.ContinueButton.Name = "ContinueButton"
        Me.ContinueButton.Size = New System.Drawing.Size(102, 39)
        Me.ContinueButton.TabIndex = 47
        Me.ContinueButton.Tag = "Continue"
        Me.ContinueButton.Text = "Continue"
        Me.ContinueButton.TextColor = System.Drawing.Color.Black
        Me.ContinueButton.UseVisualStyleBackColor = False
        '
        'RoundedActionButton4
        '
        Me.RoundedActionButton4.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton4.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton4.BorderThickness = 2.5!
        Me.RoundedActionButton4.CornerRadius = 5
        Me.RoundedActionButton4.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton4.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton4.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton4.Location = New System.Drawing.Point(361, 178)
        Me.RoundedActionButton4.Name = "RoundedActionButton4"
        Me.RoundedActionButton4.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton4.TabIndex = 46
        Me.RoundedActionButton4.Tag = "AddButton"
        Me.RoundedActionButton4.Text = "-1000"
        Me.RoundedActionButton4.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton4.UseVisualStyleBackColor = False
        '
        'RoundedActionButton5
        '
        Me.RoundedActionButton5.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton5.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton5.BorderThickness = 2.5!
        Me.RoundedActionButton5.CornerRadius = 5
        Me.RoundedActionButton5.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton5.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton5.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton5.Location = New System.Drawing.Point(285, 178)
        Me.RoundedActionButton5.Name = "RoundedActionButton5"
        Me.RoundedActionButton5.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton5.TabIndex = 45
        Me.RoundedActionButton5.Tag = "AddButton"
        Me.RoundedActionButton5.Text = "-500"
        Me.RoundedActionButton5.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton5.UseVisualStyleBackColor = False
        '
        'RoundedActionButton6
        '
        Me.RoundedActionButton6.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton6.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton6.BorderThickness = 2.5!
        Me.RoundedActionButton6.CornerRadius = 5
        Me.RoundedActionButton6.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton6.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton6.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton6.Location = New System.Drawing.Point(209, 178)
        Me.RoundedActionButton6.Name = "RoundedActionButton6"
        Me.RoundedActionButton6.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton6.TabIndex = 44
        Me.RoundedActionButton6.Tag = "AddButton"
        Me.RoundedActionButton6.Text = "-100"
        Me.RoundedActionButton6.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton6.UseVisualStyleBackColor = False
        '
        'RoundedActionButton3
        '
        Me.RoundedActionButton3.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton3.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton3.BorderThickness = 2.5!
        Me.RoundedActionButton3.CornerRadius = 5
        Me.RoundedActionButton3.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton3.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton3.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton3.Location = New System.Drawing.Point(361, 129)
        Me.RoundedActionButton3.Name = "RoundedActionButton3"
        Me.RoundedActionButton3.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton3.TabIndex = 43
        Me.RoundedActionButton3.Tag = "AddButton"
        Me.RoundedActionButton3.Text = "+1000"
        Me.RoundedActionButton3.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton3.UseVisualStyleBackColor = False
        '
        'RoundedActionButton2
        '
        Me.RoundedActionButton2.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton2.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton2.BorderThickness = 2.5!
        Me.RoundedActionButton2.CornerRadius = 5
        Me.RoundedActionButton2.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton2.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton2.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton2.Location = New System.Drawing.Point(285, 129)
        Me.RoundedActionButton2.Name = "RoundedActionButton2"
        Me.RoundedActionButton2.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton2.TabIndex = 42
        Me.RoundedActionButton2.Tag = "AddButton"
        Me.RoundedActionButton2.Text = "+500"
        Me.RoundedActionButton2.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton2.UseVisualStyleBackColor = False
        '
        'TransferBox
        '
        Me.TransferBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.25!)
        Me.TransferBox.Location = New System.Drawing.Point(210, 84)
        Me.TransferBox.Name = "TransferBox"
        Me.TransferBox.Size = New System.Drawing.Size(221, 31)
        Me.TransferBox.TabIndex = 41
        '
        'RoundedActionButton1
        '
        Me.RoundedActionButton1.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton1.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton1.BorderThickness = 2.5!
        Me.RoundedActionButton1.CornerRadius = 5
        Me.RoundedActionButton1.FillColor = System.Drawing.Color.SteelBlue
        Me.RoundedActionButton1.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton1.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton1.Location = New System.Drawing.Point(209, 129)
        Me.RoundedActionButton1.Name = "RoundedActionButton1"
        Me.RoundedActionButton1.Size = New System.Drawing.Size(70, 39)
        Me.RoundedActionButton1.TabIndex = 40
        Me.RoundedActionButton1.Tag = "AddButton"
        Me.RoundedActionButton1.Text = "+100"
        Me.RoundedActionButton1.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton1.UseVisualStyleBackColor = False
        '
        'BackButton
        '
        Me.BackButton.BackColor = System.Drawing.Color.Transparent
        Me.BackButton.BorderColor = System.Drawing.Color.Silver
        Me.BackButton.BorderThickness = 2.5!
        Me.BackButton.CornerRadius = 5
        Me.BackButton.FillColor = System.Drawing.Color.SteelBlue
        Me.BackButton.FlatAppearance.BorderSize = 0
        Me.BackButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BackButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackButton.ForeColor = System.Drawing.Color.Black
        Me.BackButton.Location = New System.Drawing.Point(209, 251)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(102, 39)
        Me.BackButton.TabIndex = 39
        Me.BackButton.Tag = ""
        Me.BackButton.Text = "Back"
        Me.BackButton.TextColor = System.Drawing.Color.Black
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'OutputLabel2
        '
        Me.OutputLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.25!)
        Me.OutputLabel2.Location = New System.Drawing.Point(85, 220)
        Me.OutputLabel2.Name = "OutputLabel2"
        Me.OutputLabel2.Size = New System.Drawing.Size(470, 29)
        Me.OutputLabel2.TabIndex = 49
        Me.OutputLabel2.Tag = "Output"
        Me.OutputLabel2.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'Deposit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.OutputLabel2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ContinueButton)
        Me.Controls.Add(Me.RoundedActionButton4)
        Me.Controls.Add(Me.RoundedActionButton5)
        Me.Controls.Add(Me.RoundedActionButton6)
        Me.Controls.Add(Me.RoundedActionButton3)
        Me.Controls.Add(Me.RoundedActionButton2)
        Me.Controls.Add(Me.TransferBox)
        Me.Controls.Add(Me.RoundedActionButton1)
        Me.Controls.Add(Me.BackButton)
        Me.Name = "Deposit"
        Me.Text = "Deposit"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents ContinueButton As RoundedActionButton
    Friend WithEvents RoundedActionButton4 As RoundedActionButton
    Friend WithEvents RoundedActionButton5 As RoundedActionButton
    Friend WithEvents RoundedActionButton6 As RoundedActionButton
    Friend WithEvents RoundedActionButton3 As RoundedActionButton
    Friend WithEvents RoundedActionButton2 As RoundedActionButton
    Friend WithEvents TransferBox As TextBox
    Friend WithEvents RoundedActionButton1 As RoundedActionButton
    Friend WithEvents BackButton As RoundedActionButton
    Friend WithEvents OutputLabel2 As Label
End Class
