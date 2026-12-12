<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class minisec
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BackButton = New ATMSS.RoundedActionButton()
        Me.History = New System.Windows.Forms.FlowLayoutPanel()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.25!)
        Me.Label1.Location = New System.Drawing.Point(85, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(470, 25)
        Me.Label1.TabIndex = 40
        Me.Label1.Tag = "HeaderText"
        Me.Label1.Text = "History"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter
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
        Me.BackButton.Location = New System.Drawing.Point(235, 278)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(166, 39)
        Me.BackButton.TabIndex = 39
        Me.BackButton.Tag = ""
        Me.BackButton.Text = "Back"
        Me.BackButton.TextColor = System.Drawing.Color.Black
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'History
        '
        Me.History.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.History.Location = New System.Drawing.Point(86, 55)
        Me.History.Name = "History"
        Me.History.Size = New System.Drawing.Size(469, 218)
        Me.History.TabIndex = 43
        Me.History.Tag = "History"
        '
        'minisec
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.History)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BackButton)
        Me.Name = "minisec"
        Me.Text = "minisec"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents BackButton As RoundedActionButton
    Friend WithEvents History As FlowLayoutPanel
End Class
