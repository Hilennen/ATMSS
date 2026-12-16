<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Transferform2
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BackButton = New ATMSS.RoundedActionButton()
        Me.RecieptBox = New System.Windows.Forms.FlowLayoutPanel()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.25!)
        Me.Label1.Location = New System.Drawing.Point(87, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(470, 25)
        Me.Label1.TabIndex = 34
        Me.Label1.Tag = "HeaderText"
        Me.Label1.Text = "Transfer Complete!"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Label2.Location = New System.Drawing.Point(85, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(470, 24)
        Me.Label2.TabIndex = 36
        Me.Label2.Tag = "HeaderText"
        Me.Label2.Text = "Reciept:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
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
        Me.BackButton.Location = New System.Drawing.Point(237, 274)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(166, 39)
        Me.BackButton.TabIndex = 33
        Me.BackButton.Tag = ""
        Me.BackButton.Text = "Back"
        Me.BackButton.TextColor = System.Drawing.Color.Black
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'RecieptBox
        '
        Me.RecieptBox.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.RecieptBox.Location = New System.Drawing.Point(189, 67)
        Me.RecieptBox.Name = "RecieptBox"
        Me.RecieptBox.Size = New System.Drawing.Size(263, 200)
        Me.RecieptBox.TabIndex = 39
        Me.RecieptBox.Tag = "RecieptBox"
        '
        'Transferform2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.RecieptBox)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.Label2)
        Me.Name = "Transferform2"
        Me.Text = "Transferform2"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents BackButton As RoundedActionButton
    Friend WithEvents Label2 As Label
    Friend WithEvents RecieptBox As FlowLayoutPanel
End Class
