Namespace CBEditor
    Partial Class ReplaceForm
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
            Me.lblFindText = New System.Windows.Forms.Label()
            Me.tbFindText = New System.Windows.Forms.TextBox()
            Me.lblReplaceText = New System.Windows.Forms.Label()
            Me.tbReplaceText = New System.Windows.Forms.TextBox()
            Me.cbWholeWord = New System.Windows.Forms.CheckBox()
            Me.cbMatchCase = New System.Windows.Forms.CheckBox()
            Me.btnFindNext = New System.Windows.Forms.Button()
            Me.btnReplace = New System.Windows.Forms.Button()
            Me.btnReplaceAll = New System.Windows.Forms.Button()
            Me.btnCancel = New System.Windows.Forms.Button()
            Me.SuspendLayout()
            ' 
            ' lblFindText
            ' 
            Me.lblFindText.AutoSize = True
            Me.lblFindText.Location = New System.Drawing.Point(12, 15)
            Me.lblFindText.Name = "lblFindText"
            Me.lblFindText.Size = New System.Drawing.Size(77, 12)
            Me.lblFindText.TabIndex = 0
            Me.lblFindText.Text = "尋找目標(&N):"
            ' 
            ' tbFindText
            ' 
            Me.tbFindText.Location = New System.Drawing.Point(95, 12)
            Me.tbFindText.Name = "tbFindText"
            Me.tbFindText.Size = New System.Drawing.Size(200, 21)
            Me.tbFindText.TabIndex = 1
            ' 
            ' lblReplaceText
            ' 
            Me.lblReplaceText.AutoSize = True
            Me.lblReplaceText.Location = New System.Drawing.Point(12, 42)
            Me.lblReplaceText.Name = "lblReplaceText"
            Me.lblReplaceText.Size = New System.Drawing.Size(65, 12)
            Me.lblReplaceText.TabIndex = 2
            Me.lblReplaceText.Text = "取代為(&R):"
            ' 
            ' tbReplaceText
            ' 
            Me.tbReplaceText.Location = New System.Drawing.Point(95, 39)
            Me.tbReplaceText.Name = "tbReplaceText"
            Me.tbReplaceText.Size = New System.Drawing.Size(200, 21)
            Me.tbReplaceText.TabIndex = 3
            ' 
            ' cbWholeWord
            ' 
            Me.cbWholeWord.AutoSize = True
            Me.cbWholeWord.Location = New System.Drawing.Point(14, 75)
            Me.cbWholeWord.Name = "cbWholeWord"
            Me.cbWholeWord.Size = New System.Drawing.Size(102, 16)
            Me.cbWholeWord.TabIndex = 4
            Me.cbWholeWord.Text = "全字符合(&W)"
            Me.cbWholeWord.UseVisualStyleBackColor = True
            ' 
            ' cbMatchCase
            ' 
            Me.cbMatchCase.AutoSize = True
            Me.cbMatchCase.Location = New System.Drawing.Point(14, 97)
            Me.cbMatchCase.Name = "cbMatchCase"
            Me.cbMatchCase.Size = New System.Drawing.Size(114, 16)
            Me.cbMatchCase.TabIndex = 5
            Me.cbMatchCase.Text = "大小寫須符合(&C)"
            Me.cbMatchCase.UseVisualStyleBackColor = True
            ' 
            ' btnFindNext
            ' 
            Me.btnFindNext.Location = New System.Drawing.Point(315, 10)
            Me.btnFindNext.Name = "btnFindNext"
            Me.btnFindNext.Size = New System.Drawing.Size(85, 23)
            Me.btnFindNext.TabIndex = 6
            Me.btnFindNext.Text = "找下一個(&F)"
            Me.btnFindNext.UseVisualStyleBackColor = True
            ' 
            ' btnReplace
            ' 
            Me.btnReplace.Location = New System.Drawing.Point(315, 37)
            Me.btnReplace.Name = "btnReplace"
            Me.btnReplace.Size = New System.Drawing.Size(85, 23)
            Me.btnReplace.TabIndex = 7
            Me.btnReplace.Text = "取代(&R)"
            Me.btnReplace.UseVisualStyleBackColor = True
            ' 
            ' btnReplaceAll
            ' 
            Me.btnReplaceAll.Location = New System.Drawing.Point(315, 64)
            Me.btnReplaceAll.Name = "btnReplaceAll"
            Me.btnReplaceAll.Size = New System.Drawing.Size(85, 23)
            Me.btnReplaceAll.TabIndex = 8
            Me.btnReplaceAll.Text = "全部取代(&A)"
            Me.btnReplaceAll.UseVisualStyleBackColor = True
            ' 
            ' btnCancel
            ' 
            Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btnCancel.Location = New System.Drawing.Point(315, 91)
            Me.btnCancel.Name = "btnCancel"
            Me.btnCancel.Size = New System.Drawing.Size(85, 23)
            Me.btnCancel.TabIndex = 9
            Me.btnCancel.Text = "取消"
            Me.btnCancel.UseVisualStyleBackColor = True
            ' 
            ' ReplaceForm
            ' 
            Me.AcceptButton = Me.btnFindNext
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0F, 12.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.CancelButton = Me.btnCancel
            Me.ClientSize = New System.Drawing.Size(420, 130)
            Me.Controls.Add(Me.btnCancel)
            Me.Controls.Add(Me.btnReplaceAll)
            Me.Controls.Add(Me.btnReplace)
            Me.Controls.Add(Me.btnFindNext)
            Me.Controls.Add(Me.cbMatchCase)
            Me.Controls.Add(Me.cbWholeWord)
            Me.Controls.Add(Me.tbReplaceText)
            Me.Controls.Add(Me.lblReplaceText)
            Me.Controls.Add(Me.tbFindText)
            Me.Controls.Add(Me.lblFindText)
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "ReplaceForm"
            Me.ShowIcon = False
            Me.ShowInTaskbar = False
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
            Me.Text = "取代"
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

        Private lblFindText As System.Windows.Forms.Label
        Friend WithEvents tbFindText As System.Windows.Forms.TextBox
        Private lblReplaceText As System.Windows.Forms.Label
        Friend WithEvents tbReplaceText As System.Windows.Forms.TextBox
        Private cbWholeWord As System.Windows.Forms.CheckBox
        Private cbMatchCase As System.Windows.Forms.CheckBox
        Friend WithEvents btnFindNext As System.Windows.Forms.Button
        Friend WithEvents btnReplace As System.Windows.Forms.Button
        Friend WithEvents btnReplaceAll As System.Windows.Forms.Button
        Friend WithEvents btnCancel As System.Windows.Forms.Button
    End Class
End Namespace