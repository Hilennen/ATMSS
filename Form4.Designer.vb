<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Me.Output = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BackButton = New ATMSS.RoundedActionButton()
        Me.SuspendLayout()
        '
        'Output
        '
        Me.Output.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!)
        Me.Output.Location = New System.Drawing.Point(90, 137)
        Me.Output.Name = "Output"
        Me.Output.Size = New System.Drawing.Size(465, 23)
        Me.Output.TabIndex = 0
        Me.Output.Tag = "Output"
        Me.Output.Text = "0"
        Me.Output.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.25!)
        Me.Label2.Location = New System.Drawing.Point(85, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(470, 25)
        Me.Label2.TabIndex = 24
        Me.Label2.Tag = "HeaderText"
        Me.Label2.Text = "Current Balance:"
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
        Me.BackButton.Location = New System.Drawing.Point(237, 264)
        Me.BackButton.Name = "BackButton"
        Me.BackButton.Size = New System.Drawing.Size(166, 39)
        Me.BackButton.TabIndex = 28
        Me.BackButton.Tag = ""
        Me.BackButton.Text = "Back"
        Me.BackButton.TextColor = System.Drawing.Color.Black
        Me.BackButton.UseVisualStyleBackColor = False
        '
        'Form4
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(641, 334)
        Me.Controls.Add(Me.BackButton)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Output)
        Me.Name = "Form4"
        Me.Text = "Form4"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Output As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BackButton As RoundedActionButton
End Class
