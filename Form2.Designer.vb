<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.HeaderLbl = New System.Windows.Forms.Label()
        Me.BalanceButton = New ATMSS.RoundedActionButton()
        Me.FundButton = New ATMSS.RoundedActionButton()
        Me.WithdrawButton = New ATMSS.RoundedActionButton()
        Me.MinisecButton = New ATMSS.RoundedActionButton()
        Me.DepositButton = New ATMSS.RoundedActionButton()
        Me.ChangePinButton = New ATMSS.RoundedActionButton()
        Me.RoundedActionButton5 = New ATMSS.RoundedActionButton()
        Me.SuspendLayout()
        '
        'HeaderLbl
        '
        Me.HeaderLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HeaderLbl.Location = New System.Drawing.Point(85, 31)
        Me.HeaderLbl.Name = "HeaderLbl"
        Me.HeaderLbl.Size = New System.Drawing.Size(470, 25)
        Me.HeaderLbl.TabIndex = 20
        Me.HeaderLbl.Tag = "HeaderText"
        Me.HeaderLbl.Text = "Welcome to ATMSS"
        Me.HeaderLbl.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'BalanceButton
        '
        Me.BalanceButton.BackColor = System.Drawing.Color.Transparent
        Me.BalanceButton.BorderColor = System.Drawing.Color.Silver
        Me.BalanceButton.BorderThickness = 2.5!
        Me.BalanceButton.CornerRadius = 5
        Me.BalanceButton.FillColor = System.Drawing.Color.SteelBlue
        Me.BalanceButton.FlatAppearance.BorderSize = 0
        Me.BalanceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BalanceButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BalanceButton.ForeColor = System.Drawing.Color.Black
        Me.BalanceButton.Location = New System.Drawing.Point(109, 88)
        Me.BalanceButton.Name = "BalanceButton"
        Me.BalanceButton.Size = New System.Drawing.Size(187, 42)
        Me.BalanceButton.TabIndex = 22
        Me.BalanceButton.Text = "Check Balance"
        Me.BalanceButton.TextColor = System.Drawing.Color.Black
        Me.BalanceButton.UseVisualStyleBackColor = False
        '
        'FundButton
        '
        Me.FundButton.BackColor = System.Drawing.Color.Transparent
        Me.FundButton.BorderColor = System.Drawing.Color.Silver
        Me.FundButton.BorderThickness = 2.5!
        Me.FundButton.CornerRadius = 5
        Me.FundButton.FillColor = System.Drawing.Color.SteelBlue
        Me.FundButton.FlatAppearance.BorderSize = 0
        Me.FundButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.FundButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FundButton.ForeColor = System.Drawing.Color.Black
        Me.FundButton.Location = New System.Drawing.Point(344, 88)
        Me.FundButton.Name = "FundButton"
        Me.FundButton.Size = New System.Drawing.Size(187, 42)
        Me.FundButton.TabIndex = 21
        Me.FundButton.Tag = ""
        Me.FundButton.Text = "Fund Transfer"
        Me.FundButton.TextColor = System.Drawing.Color.Black
        Me.FundButton.UseVisualStyleBackColor = False
        '
        'WithdrawButton
        '
        Me.WithdrawButton.BackColor = System.Drawing.Color.Transparent
        Me.WithdrawButton.BorderColor = System.Drawing.Color.Silver
        Me.WithdrawButton.BorderThickness = 2.5!
        Me.WithdrawButton.CornerRadius = 5
        Me.WithdrawButton.FillColor = System.Drawing.Color.SteelBlue
        Me.WithdrawButton.FlatAppearance.BorderSize = 0
        Me.WithdrawButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.WithdrawButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WithdrawButton.ForeColor = System.Drawing.Color.Black
        Me.WithdrawButton.Location = New System.Drawing.Point(109, 145)
        Me.WithdrawButton.Name = "WithdrawButton"
        Me.WithdrawButton.Size = New System.Drawing.Size(187, 42)
        Me.WithdrawButton.TabIndex = 24
        Me.WithdrawButton.Text = "Cash Withdrawal"
        Me.WithdrawButton.TextColor = System.Drawing.Color.Black
        Me.WithdrawButton.UseVisualStyleBackColor = False
        '
        'MinisecButton
        '
        Me.MinisecButton.BackColor = System.Drawing.Color.Transparent
        Me.MinisecButton.BorderColor = System.Drawing.Color.Silver
        Me.MinisecButton.BorderThickness = 2.5!
        Me.MinisecButton.CornerRadius = 5
        Me.MinisecButton.FillColor = System.Drawing.Color.SteelBlue
        Me.MinisecButton.FlatAppearance.BorderSize = 0
        Me.MinisecButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MinisecButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MinisecButton.ForeColor = System.Drawing.Color.Black
        Me.MinisecButton.Location = New System.Drawing.Point(344, 145)
        Me.MinisecButton.Name = "MinisecButton"
        Me.MinisecButton.Size = New System.Drawing.Size(187, 42)
        Me.MinisecButton.TabIndex = 23
        Me.MinisecButton.Tag = "Login"
        Me.MinisecButton.Text = "Transaction History"
        Me.MinisecButton.TextColor = System.Drawing.Color.Black
        Me.MinisecButton.UseVisualStyleBackColor = False
        '
        'DepositButton
        '
        Me.DepositButton.BackColor = System.Drawing.Color.Transparent
        Me.DepositButton.BorderColor = System.Drawing.Color.Silver
        Me.DepositButton.BorderThickness = 2.5!
        Me.DepositButton.CornerRadius = 5
        Me.DepositButton.FillColor = System.Drawing.Color.SteelBlue
        Me.DepositButton.FlatAppearance.BorderSize = 0
        Me.DepositButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.DepositButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DepositButton.ForeColor = System.Drawing.Color.Black
        Me.DepositButton.Location = New System.Drawing.Point(109, 200)
        Me.DepositButton.Name = "DepositButton"
        Me.DepositButton.Size = New System.Drawing.Size(187, 42)
        Me.DepositButton.TabIndex = 26
        Me.DepositButton.Text = "Cash Deposit"
        Me.DepositButton.TextColor = System.Drawing.Color.Black
        Me.DepositButton.UseVisualStyleBackColor = False
        '
        'ChangePinButton
        '
        Me.ChangePinButton.BackColor = System.Drawing.Color.Transparent
        Me.ChangePinButton.BorderColor = System.Drawing.Color.Silver
        Me.ChangePinButton.BorderThickness = 2.5!
        Me.ChangePinButton.CornerRadius = 5
        Me.ChangePinButton.FillColor = System.Drawing.Color.SteelBlue
        Me.ChangePinButton.FlatAppearance.BorderSize = 0
        Me.ChangePinButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.ChangePinButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChangePinButton.ForeColor = System.Drawing.Color.Black
        Me.ChangePinButton.Location = New System.Drawing.Point(344, 200)
        Me.ChangePinButton.Name = "ChangePinButton"
        Me.ChangePinButton.Size = New System.Drawing.Size(187, 42)
        Me.ChangePinButton.TabIndex = 25
        Me.ChangePinButton.Tag = "Login"
        Me.ChangePinButton.Text = "Change PIN"
        Me.ChangePinButton.TextColor = System.Drawing.Color.Black
        Me.ChangePinButton.UseVisualStyleBackColor = False
        '
        'RoundedActionButton5
        '
        Me.RoundedActionButton5.BackColor = System.Drawing.Color.Transparent
        Me.RoundedActionButton5.BorderColor = System.Drawing.Color.Silver
        Me.RoundedActionButton5.BorderThickness = 2.5!
        Me.RoundedActionButton5.CornerRadius = 5
        Me.RoundedActionButton5.FillColor = System.Drawing.Color.IndianRed
        Me.RoundedActionButton5.FlatAppearance.BorderSize = 0
        Me.RoundedActionButton5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RoundedActionButton5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RoundedActionButton5.ForeColor = System.Drawing.Color.Black
        Me.RoundedActionButton5.Location = New System.Drawing.Point(237, 280)
        Me.RoundedActionButton5.Name = "RoundedActionButton5"
        Me.RoundedActionButton5.Size = New System.Drawing.Size(166, 39)
        Me.RoundedActionButton5.TabIndex = 27
        Me.RoundedActionButton5.Tag = "Login"
        Me.RoundedActionButton5.Text = "Exit"
        Me.RoundedActionButton5.TextColor = System.Drawing.Color.Black
        Me.RoundedActionButton5.UseVisualStyleBackColor = False
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.RoundedActionButton5)
        Me.Controls.Add(Me.DepositButton)
        Me.Controls.Add(Me.ChangePinButton)
        Me.Controls.Add(Me.WithdrawButton)
        Me.Controls.Add(Me.MinisecButton)
        Me.Controls.Add(Me.BalanceButton)
        Me.Controls.Add(Me.FundButton)
        Me.Controls.Add(Me.HeaderLbl)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents HeaderLbl As Label
    Friend WithEvents BalanceButton As RoundedActionButton
    Friend WithEvents FundButton As RoundedActionButton
    Friend WithEvents WithdrawButton As RoundedActionButton
    Friend WithEvents MinisecButton As RoundedActionButton
    Friend WithEvents DepositButton As RoundedActionButton
    Friend WithEvents ChangePinButton As RoundedActionButton
    Friend WithEvents RoundedActionButton5 As RoundedActionButton
End Class
