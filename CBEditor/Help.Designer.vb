Namespace CBEditor
    Partial Class HelpForm
        ''' <summary>
        ''' Required designer variable.
        ''' </summary>
        Private components As System.ComponentModel.IContainer = Nothing

        ''' <summary>
        ''' Clean up any resources being used.
        ''' </summary>
        ''' <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso (components IsNot Nothing) Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

#Region "Windows Form Designer generated code"

        ''' <summary>
        ''' Required method for Designer support - do not modify
        ''' the contents of this method with the code editor.
        ''' </summary>
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HelpForm))
            Me.panel1 = New System.Windows.Forms.Panel()
            Me.btOK = New System.Windows.Forms.Button()
            Me.textBox1 = New System.Windows.Forms.TextBox()
            Me.panel1.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' panel1
            ' 
            Me.panel1.Controls.Add(Me.btOK)
            Me.panel1.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.panel1.Location = New System.Drawing.Point(0, 417)
            Me.panel1.Name = "panel1"
            Me.panel1.Size = New System.Drawing.Size(557, 64)
            Me.panel1.TabIndex = 0
            ' 
            ' btOK
            ' 
            Me.btOK.Location = New System.Drawing.Point(239, 15)
            Me.btOK.Name = "btOK"
            Me.btOK.Size = New System.Drawing.Size(75, 37)
            Me.btOK.TabIndex = 0
            Me.btOK.Text = "OK"
            Me.btOK.UseVisualStyleBackColor = True
            AddHandler Me.btOK.Click, AddressOf Me.btOK_Click
            ' 
            ' textBox1
            ' 
            Me.textBox1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.textBox1.Font = New System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
            Me.textBox1.Location = New System.Drawing.Point(0, 0)
            Me.textBox1.Multiline = True
            Me.textBox1.Name = "textBox1"
            Me.textBox1.ReadOnly = True
            Me.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.textBox1.Size = New System.Drawing.Size(557, 417)
            Me.textBox1.TabIndex = 1
            Me.textBox1.Text = resources.GetString("textBox1.Text")
            ' 
            ' HelpForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8F, 15F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(557, 481)
            Me.Controls.Add(Me.textBox1)
            Me.Controls.Add(Me.panel1)
            Me.Name = "HelpForm"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "說明"
            Me.panel1.ResumeLayout(False)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private panel1 As System.Windows.Forms.Panel
        Private btOK As System.Windows.Forms.Button
        Private textBox1 As System.Windows.Forms.TextBox
    End Class
End Namespace