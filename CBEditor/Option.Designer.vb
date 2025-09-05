Namespace CBEditor
    Partial Class OptionForm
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
            Me.tabControl = New System.Windows.Forms.TabControl()
            Me.tpNormal = New System.Windows.Forms.TabPage()
            Me.cbRememberLastPos = New System.Windows.Forms.CheckBox()
            Me.label13 = New System.Windows.Forms.Label()
            Me.label11 = New System.Windows.Forms.Label()
            Me.tbBackupTime = New System.Windows.Forms.NumericUpDown()
            Me.cbAutoBackup = New System.Windows.Forms.CheckBox()
            Me.cbCursorKeepLast3Line = New System.Windows.Forms.CheckBox()
            Me.label10 = New System.Windows.Forms.Label()
            Me.tbButtonFontSize = New System.Windows.Forms.NumericUpDown()
            Me.groupBox1 = New System.Windows.Forms.GroupBox()
            Me.label9 = New System.Windows.Forms.Label()
            Me.rbMouseRight = New System.Windows.Forms.RadioButton()
            Me.rbMouseLeft = New System.Windows.Forms.RadioButton()
            Me.btSetForeColor = New System.Windows.Forms.Button()
            Me.label2 = New System.Windows.Forms.Label()
            Me.btSetBackColor = New System.Windows.Forms.Button()
            Me.btSetFont = New System.Windows.Forms.Button()
            Me.label1 = New System.Windows.Forms.Label()
            Me.tpButton = New System.Windows.Forms.TabPage()
            Me.panel2 = New System.Windows.Forms.Panel()
            Me.btRight2Left = New System.Windows.Forms.Button()
            Me.btRight2Down = New System.Windows.Forms.Button()
            Me.lbRightList = New System.Windows.Forms.ListBox()
            Me.panel5 = New System.Windows.Forms.Panel()
            Me.label8 = New System.Windows.Forms.Label()
            Me.tbRightEnd = New System.Windows.Forms.TextBox()
            Me.label7 = New System.Windows.Forms.Label()
            Me.label6 = New System.Windows.Forms.Label()
            Me.tbRightStart = New System.Windows.Forms.TextBox()
            Me.btContinueDown = New System.Windows.Forms.Button()
            Me.btContinueUp = New System.Windows.Forms.Button()
            Me.btContinueDel = New System.Windows.Forms.Button()
            Me.btContinueAdd = New System.Windows.Forms.Button()
            Me.panel1 = New System.Windows.Forms.Panel()
            Me.btDown2Left = New System.Windows.Forms.Button()
            Me.btDown2Right = New System.Windows.Forms.Button()
            Me.lbDownList = New System.Windows.Forms.ListBox()
            Me.panel4 = New System.Windows.Forms.Panel()
            Me.label3 = New System.Windows.Forms.Label()
            Me.label4 = New System.Windows.Forms.Label()
            Me.label5 = New System.Windows.Forms.Label()
            Me.tbDownStart = New System.Windows.Forms.TextBox()
            Me.tbDownEnd = New System.Windows.Forms.TextBox()
            Me.btSingleDown = New System.Windows.Forms.Button()
            Me.btSingleUp = New System.Windows.Forms.Button()
            Me.btSingleDel = New System.Windows.Forms.Button()
            Me.btSingleAdd = New System.Windows.Forms.Button()
            Me.panel6 = New System.Windows.Forms.Panel()
            Me.btLeft2Right = New System.Windows.Forms.Button()
            Me.btLeft2Down = New System.Windows.Forms.Button()
            Me.lbLeftList = New System.Windows.Forms.ListBox()
            Me.panel7 = New System.Windows.Forms.Panel()
            Me.label12 = New System.Windows.Forms.Label()
            Me.tbLeftEnd = New System.Windows.Forms.TextBox()
            Me.label14 = New System.Windows.Forms.Label()
            Me.label15 = New System.Windows.Forms.Label()
            Me.tbLeftStart = New System.Windows.Forms.TextBox()
            Me.btLeftDown = New System.Windows.Forms.Button()
            Me.btLeftUp = New System.Windows.Forms.Button()
            Me.btLeftDel = New System.Windows.Forms.Button()
            Me.btLeftAdd = New System.Windows.Forms.Button()
            Me.btOK = New System.Windows.Forms.Button()
            Me.btCancel = New System.Windows.Forms.Button()
            Me.colorDialog = New System.Windows.Forms.ColorDialog()
            Me.fontDialog = New System.Windows.Forms.FontDialog()
            Me.panel3 = New System.Windows.Forms.Panel()
            Me.cbLeftSingle = New System.Windows.Forms.CheckBox()
            Me.cbDownSingle = New System.Windows.Forms.CheckBox()
            Me.cbRightSingle = New System.Windows.Forms.CheckBox()
            Me.tabControl.SuspendLayout()
            Me.tpNormal.SuspendLayout()
            CType(Me.tbBackupTime, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.tbButtonFontSize, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.groupBox1.SuspendLayout()
            Me.tpButton.SuspendLayout()
            Me.panel2.SuspendLayout()
            Me.panel5.SuspendLayout()
            Me.panel1.SuspendLayout()
            Me.panel4.SuspendLayout()
            Me.panel6.SuspendLayout()
            Me.panel7.SuspendLayout()
            Me.panel3.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' tabControl
            ' 
            Me.tabControl.Controls.Add(Me.tpNormal)
            Me.tabControl.Controls.Add(Me.tpButton)
            Me.tabControl.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabControl.Location = New System.Drawing.Point(0, 0)
            Me.tabControl.Name = "tabControl"
            Me.tabControl.SelectedIndex = 0
            Me.tabControl.Size = New System.Drawing.Size(893, 451)
            Me.tabControl.TabIndex = 0
            ' 
            ' tpNormal
            ' 
            Me.tpNormal.Controls.Add(Me.cbRememberLastPos)
            Me.tpNormal.Controls.Add(Me.label13)
            Me.tpNormal.Controls.Add(Me.label11)
            Me.tpNormal.Controls.Add(Me.tbBackupTime)
            Me.tpNormal.Controls.Add(Me.cbAutoBackup)
            Me.tpNormal.Controls.Add(Me.cbCursorKeepLast3Line)
            Me.tpNormal.Controls.Add(Me.label10)
            Me.tpNormal.Controls.Add(Me.tbButtonFontSize)
            Me.tpNormal.Controls.Add(Me.groupBox1)
            Me.tpNormal.Controls.Add(Me.btSetForeColor)
            Me.tpNormal.Controls.Add(Me.label2)
            Me.tpNormal.Controls.Add(Me.btSetBackColor)
            Me.tpNormal.Controls.Add(Me.btSetFont)
            Me.tpNormal.Controls.Add(Me.label1)
            Me.tpNormal.Location = New System.Drawing.Point(4, 34)
            Me.tpNormal.Name = "tpNormal"
            Me.tpNormal.Padding = New System.Windows.Forms.Padding(3)
            Me.tpNormal.Size = New System.Drawing.Size(885, 413)
            Me.tpNormal.TabIndex = 0
            Me.tpNormal.Text = "一般"
            Me.tpNormal.UseVisualStyleBackColor = True
            ' 
            ' cbRememberLastPos
            ' 
            Me.cbRememberLastPos.AutoSize = True
            Me.cbRememberLastPos.Checked = True
            Me.cbRememberLastPos.CheckState = System.Windows.Forms.CheckState.Checked
            Me.cbRememberLastPos.Location = New System.Drawing.Point(310, 258)
            Me.cbRememberLastPos.Name = "cbRememberLastPos"
            Me.cbRememberLastPos.Size = New System.Drawing.Size(234, 29)
            Me.cbRememberLastPos.TabIndex = 15
            Me.cbRememberLastPos.Text = "記憶檔案最後開啟位置"
            Me.cbRememberLastPos.UseVisualStyleBackColor = True
            ' 
            ' label13
            ' 
            Me.label13.AutoSize = True
            Me.label13.Location = New System.Drawing.Point(333, 210)
            Me.label13.Name = "label13"
            Me.label13.Size = New System.Drawing.Size(32, 25)
            Me.label13.TabIndex = 14
            Me.label13.Text = "每"
            ' 
            ' label11
            ' 
            Me.label11.AutoSize = True
            Me.label11.Location = New System.Drawing.Point(433, 210)
            Me.label11.Name = "label11"
            Me.label11.Size = New System.Drawing.Size(132, 25)
            Me.label11.TabIndex = 12
            Me.label11.Text = "分鐘自動備份"
            ' 
            ' tbBackupTime
            ' 
            Me.tbBackupTime.Location = New System.Drawing.Point(371, 208)
            Me.tbBackupTime.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
            Me.tbBackupTime.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.tbBackupTime.Name = "tbBackupTime"
            Me.tbBackupTime.Size = New System.Drawing.Size(56, 34)
            Me.tbBackupTime.TabIndex = 11
            Me.tbBackupTime.Value = New Decimal(New Integer() {5, 0, 0, 0})
            ' 
            ' cbAutoBackup
            ' 
            Me.cbAutoBackup.AutoSize = True
            Me.cbAutoBackup.Checked = True
            Me.cbAutoBackup.CheckState = System.Windows.Forms.CheckState.Checked
            Me.cbAutoBackup.Location = New System.Drawing.Point(310, 210)
            Me.cbAutoBackup.Name = "cbAutoBackup"
            Me.cbAutoBackup.Size = New System.Drawing.Size(18, 17)
            Me.cbAutoBackup.TabIndex = 10
            Me.cbAutoBackup.UseVisualStyleBackColor = True
            ' 
            ' cbCursorKeepLast3Line
            ' 
            Me.cbCursorKeepLast3Line.AutoSize = True
            Me.cbCursorKeepLast3Line.Checked = True
            Me.cbCursorKeepLast3Line.CheckState = System.Windows.Forms.CheckState.Checked
            Me.cbCursorKeepLast3Line.Location = New System.Drawing.Point(310, 164)
            Me.cbCursorKeepLast3Line.Name = "cbCursorKeepLast3Line"
            Me.cbCursorKeepLast3Line.Size = New System.Drawing.Size(234, 29)
            Me.cbCursorKeepLast3Line.TabIndex = 9
            Me.cbCursorKeepLast3Line.Text = "游標保持在最後第三行"
            Me.cbCursorKeepLast3Line.UseVisualStyleBackColor = True
            ' 
            ' label10
            ' 
            Me.label10.AutoSize = True
            Me.label10.Location = New System.Drawing.Point(305, 46)
            Me.label10.Name = "label10"
            Me.label10.Size = New System.Drawing.Size(172, 25)
            Me.label10.TabIndex = 8
            Me.label10.Text = "標點按鈕文字大小"
            ' 
            ' tbButtonFontSize
            ' 
            Me.tbButtonFontSize.Location = New System.Drawing.Point(310, 91)
            Me.tbButtonFontSize.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
            Me.tbButtonFontSize.Minimum = New Decimal(New Integer() {8, 0, 0, 0})
            Me.tbButtonFontSize.Name = "tbButtonFontSize"
            Me.tbButtonFontSize.Size = New System.Drawing.Size(120, 34)
            Me.tbButtonFontSize.TabIndex = 7
            Me.tbButtonFontSize.Value = New Decimal(New Integer() {10, 0, 0, 0})
            ' 
            ' groupBox1
            ' 
            Me.groupBox1.Controls.Add(Me.label9)
            Me.groupBox1.Controls.Add(Me.rbMouseRight)
            Me.groupBox1.Controls.Add(Me.rbMouseLeft)
            Me.groupBox1.Location = New System.Drawing.Point(20, 210)
            Me.groupBox1.Name = "groupBox1"
            Me.groupBox1.Size = New System.Drawing.Size(249, 211)
            Me.groupBox1.TabIndex = 6
            Me.groupBox1.TabStop = False
            Me.groupBox1.Text = "持續性標點"
            Me.groupBox1.Visible = False
            ' 
            ' label9
            ' 
            Me.label9.Location = New System.Drawing.Point(11, 105)
            Me.label9.Name = "label9"
            Me.label9.Size = New System.Drawing.Size(232, 89)
            Me.label9.TabIndex = 2
            Me.label9.Text = "請選擇持續性標點是左鍵或右鍵，另一鍵則是單次標點。"
            ' 
            ' rbMouseRight
            ' 
            Me.rbMouseRight.AutoSize = True
            Me.rbMouseRight.Location = New System.Drawing.Point(13, 69)
            Me.rbMouseRight.Name = "rbMouseRight"
            Me.rbMouseRight.Size = New System.Drawing.Size(113, 29)
            Me.rbMouseRight.TabIndex = 1
            Me.rbMouseRight.Text = "滑鼠右鍵"
            Me.rbMouseRight.UseVisualStyleBackColor = True
            ' 
            ' rbMouseLeft
            ' 
            Me.rbMouseLeft.AutoSize = True
            Me.rbMouseLeft.Checked = True
            Me.rbMouseLeft.Location = New System.Drawing.Point(13, 34)
            Me.rbMouseLeft.Name = "rbMouseLeft"
            Me.rbMouseLeft.Size = New System.Drawing.Size(113, 29)
            Me.rbMouseLeft.TabIndex = 0
            Me.rbMouseLeft.TabStop = True
            Me.rbMouseLeft.Text = "滑鼠左鍵"
            Me.rbMouseLeft.UseVisualStyleBackColor = True
            ' 
            ' btSetForeColor
            ' 
            Me.btSetForeColor.BackColor = System.Drawing.Color.Black
            Me.btSetForeColor.ForeColor = System.Drawing.SystemColors.ControlText
            Me.btSetForeColor.Location = New System.Drawing.Point(129, 46)
            Me.btSetForeColor.Name = "btSetForeColor"
            Me.btSetForeColor.Size = New System.Drawing.Size(118, 40)
            Me.btSetForeColor.TabIndex = 5
            Me.btSetForeColor.UseVisualStyleBackColor = False
            ' 
            ' label2
            ' 
            Me.label2.AutoSize = True
            Me.label2.Location = New System.Drawing.Point(51, 54)
            Me.label2.Name = "label2"
            Me.label2.Size = New System.Drawing.Size(72, 25)
            Me.label2.TabIndex = 4
            Me.label2.Text = "前景色"
            ' 
            ' btSetBackColor
            ' 
            Me.btSetBackColor.BackColor = System.Drawing.Color.White
            Me.btSetBackColor.Location = New System.Drawing.Point(129, 92)
            Me.btSetBackColor.Name = "btSetBackColor"
            Me.btSetBackColor.Size = New System.Drawing.Size(118, 40)
            Me.btSetBackColor.TabIndex = 3
            Me.btSetBackColor.UseVisualStyleBackColor = False
            ' 
            ' btSetFont
            ' 
            Me.btSetFont.Location = New System.Drawing.Point(56, 164)
            Me.btSetFont.Name = "btSetFont"
            Me.btSetFont.Size = New System.Drawing.Size(118, 40)
            Me.btSetFont.TabIndex = 2
            Me.btSetFont.Text = "設定字型"
            Me.btSetFont.UseVisualStyleBackColor = True
            ' 
            ' label1
            ' 
            Me.label1.AutoSize = True
            Me.label1.Location = New System.Drawing.Point(51, 100)
            Me.label1.Name = "label1"
            Me.label1.Size = New System.Drawing.Size(72, 25)
            Me.label1.TabIndex = 0
            Me.label1.Text = "背景色"
            ' 
            ' tpButton
            ' 
            Me.tpButton.Controls.Add(Me.panel2)
            Me.tpButton.Controls.Add(Me.panel1)
            Me.tpButton.Controls.Add(Me.panel6)
            Me.tpButton.Location = New System.Drawing.Point(4, 34)
            Me.tpButton.Name = "tpButton"
            Me.tpButton.Padding = New System.Windows.Forms.Padding(3)
            Me.tpButton.Size = New System.Drawing.Size(885, 413)
            Me.tpButton.TabIndex = 1
            Me.tpButton.Text = "按鍵"
            Me.tpButton.UseVisualStyleBackColor = True
            ' 
            ' panel2
            ' 
            Me.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.panel2.Controls.Add(Me.btRight2Left)
            Me.panel2.Controls.Add(Me.btRight2Down)
            Me.panel2.Controls.Add(Me.lbRightList)
            Me.panel2.Controls.Add(Me.panel5)
            Me.panel2.Controls.Add(Me.btContinueDown)
            Me.panel2.Controls.Add(Me.btContinueUp)
            Me.panel2.Controls.Add(Me.btContinueDel)
            Me.panel2.Controls.Add(Me.btContinueAdd)
            Me.panel2.Dock = System.Windows.Forms.DockStyle.Fill
            Me.panel2.Location = New System.Drawing.Point(591, 3)
            Me.panel2.Name = "panel2"
            Me.panel2.Size = New System.Drawing.Size(291, 407)
            Me.panel2.TabIndex = 1
            ' 
            ' btRight2Left
            ' 
            Me.btRight2Left.Location = New System.Drawing.Point(193, 290)
            Me.btRight2Left.Name = "btRight2Left"
            Me.btRight2Left.Size = New System.Drawing.Size(88, 33)
            Me.btRight2Left.TabIndex = 15
            Me.btRight2Left.Text = "←←左"
            Me.btRight2Left.UseVisualStyleBackColor = True
            ' 
            ' btRight2Down
            ' 
            Me.btRight2Down.Location = New System.Drawing.Point(193, 329)
            Me.btRight2Down.Name = "btRight2Down"
            Me.btRight2Down.Size = New System.Drawing.Size(88, 33)
            Me.btRight2Down.TabIndex = 13
            Me.btRight2Down.Text = "←下"
            Me.btRight2Down.UseVisualStyleBackColor = True
            ' 
            ' lbRightList
            ' 
            Me.lbRightList.Dock = System.Windows.Forms.DockStyle.Left
            Me.lbRightList.FormattingEnabled = True
            Me.lbRightList.ItemHeight = 25
            Me.lbRightList.Location = New System.Drawing.Point(0, 90)
            Me.lbRightList.Name = "lbRightList"
            Me.lbRightList.Size = New System.Drawing.Size(187, 313)
            Me.lbRightList.TabIndex = 9
            ' 
            ' panel5
            ' 
            Me.panel5.Controls.Add(Me.cbRightSingle)
            Me.panel5.Controls.Add(Me.label8)
            Me.panel5.Controls.Add(Me.tbRightEnd)
            Me.panel5.Controls.Add(Me.label7)
            Me.panel5.Controls.Add(Me.label6)
            Me.panel5.Controls.Add(Me.tbRightStart)
            Me.panel5.Dock = System.Windows.Forms.DockStyle.Top
            Me.panel5.Location = New System.Drawing.Point(0, 0)
            Me.panel5.Name = "panel5"
            Me.panel5.Size = New System.Drawing.Size(287, 90)
            Me.panel5.TabIndex = 12
            ' 
            ' label8
            ' 
            Me.label8.AutoSize = True
            Me.label8.Location = New System.Drawing.Point(4, 11)
            Me.label8.Name = "label8"
            Me.label8.Size = New System.Drawing.Size(152, 25)
            Me.label8.TabIndex = 0
            Me.label8.Text = "右側標點工具列"
            ' 
            ' tbRightEnd
            ' 
            Me.tbRightEnd.Location = New System.Drawing.Point(193, 45)
            Me.tbRightEnd.Name = "tbRightEnd"
            Me.tbRightEnd.Size = New System.Drawing.Size(67, 34)
            Me.tbRightEnd.TabIndex = 11
            ' 
            ' label7
            ' 
            Me.label7.AutoSize = True
            Me.label7.Location = New System.Drawing.Point(4, 48)
            Me.label7.Name = "label7"
            Me.label7.Size = New System.Drawing.Size(52, 25)
            Me.label7.TabIndex = 1
            Me.label7.Text = "起始"
            ' 
            ' label6
            ' 
            Me.label6.AutoSize = True
            Me.label6.Location = New System.Drawing.Point(135, 48)
            Me.label6.Name = "label6"
            Me.label6.Size = New System.Drawing.Size(52, 25)
            Me.label6.TabIndex = 10
            Me.label6.Text = "結束"
            ' 
            ' tbRightStart
            ' 
            Me.tbRightStart.Location = New System.Drawing.Point(62, 45)
            Me.tbRightStart.Name = "tbRightStart"
            Me.tbRightStart.Size = New System.Drawing.Size(67, 34)
            Me.tbRightStart.TabIndex = 3
            ' 
            ' btContinueDown
            ' 
            Me.btContinueDown.Location = New System.Drawing.Point(193, 236)
            Me.btContinueDown.Name = "btContinueDown"
            Me.btContinueDown.Size = New System.Drawing.Size(88, 33)
            Me.btContinueDown.TabIndex = 8
            Me.btContinueDown.Text = "下移↓"
            Me.btContinueDown.UseVisualStyleBackColor = True
            ' 
            ' btContinueUp
            ' 
            Me.btContinueUp.Location = New System.Drawing.Point(193, 197)
            Me.btContinueUp.Name = "btContinueUp"
            Me.btContinueUp.Size = New System.Drawing.Size(88, 33)
            Me.btContinueUp.TabIndex = 7
            Me.btContinueUp.Text = "上移↑"
            Me.btContinueUp.UseVisualStyleBackColor = True
            ' 
            ' btContinueDel
            ' 
            Me.btContinueDel.Location = New System.Drawing.Point(193, 139)
            Me.btContinueDel.Name = "btContinueDel"
            Me.btContinueDel.Size = New System.Drawing.Size(88, 33)
            Me.btContinueDel.TabIndex = 6
            Me.btContinueDel.Text = "刪除"
            Me.btContinueDel.UseVisualStyleBackColor = True
            ' 
            ' btContinueAdd
            ' 
            Me.btContinueAdd.BackColor = System.Drawing.Color.Transparent
            Me.btContinueAdd.Location = New System.Drawing.Point(193, 96)
            Me.btContinueAdd.Name = "btContinueAdd"
            Me.btContinueAdd.Size = New System.Drawing.Size(88, 33)
            Me.btContinueAdd.TabIndex = 5
            Me.btContinueAdd.Text = "新增"
            Me.btContinueAdd.UseVisualStyleBackColor = False
            ' 
            ' panel1
            ' 
            Me.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.panel1.Controls.Add(Me.btDown2Left)
            Me.panel1.Controls.Add(Me.btDown2Right)
            Me.panel1.Controls.Add(Me.lbDownList)
            Me.panel1.Controls.Add(Me.panel4)
            Me.panel1.Controls.Add(Me.btSingleDown)
            Me.panel1.Controls.Add(Me.btSingleUp)
            Me.panel1.Controls.Add(Me.btSingleDel)
            Me.panel1.Controls.Add(Me.btSingleAdd)
            Me.panel1.Dock = System.Windows.Forms.DockStyle.Left
            Me.panel1.Location = New System.Drawing.Point(296, 3)
            Me.panel1.Name = "panel1"
            Me.panel1.Size = New System.Drawing.Size(295, 407)
            Me.panel1.TabIndex = 0
            ' 
            ' btDown2Left
            ' 
            Me.btDown2Left.Location = New System.Drawing.Point(193, 290)
            Me.btDown2Left.Name = "btDown2Left"
            Me.btDown2Left.Size = New System.Drawing.Size(88, 33)
            Me.btDown2Left.TabIndex = 12
            Me.btDown2Left.Text = "←左"
            Me.btDown2Left.UseVisualStyleBackColor = True
            ' 
            ' btDown2Right
            ' 
            Me.btDown2Right.Location = New System.Drawing.Point(193, 329)
            Me.btDown2Right.Name = "btDown2Right"
            Me.btDown2Right.Size = New System.Drawing.Size(88, 33)
            Me.btDown2Right.TabIndex = 11
            Me.btDown2Right.Text = "右→"
            Me.btDown2Right.UseVisualStyleBackColor = True
            ' 
            ' lbDownList
            ' 
            Me.lbDownList.Dock = System.Windows.Forms.DockStyle.Left
            Me.lbDownList.FormattingEnabled = True
            Me.lbDownList.ItemHeight = 25
            Me.lbDownList.Location = New System.Drawing.Point(0, 90)
            Me.lbDownList.Name = "lbDownList"
            Me.lbDownList.Size = New System.Drawing.Size(187, 313)
            Me.lbDownList.TabIndex = 9
            ' 
            ' panel4
            ' 
            Me.panel4.Controls.Add(Me.cbDownSingle)
            Me.panel4.Controls.Add(Me.label3)
            Me.panel4.Controls.Add(Me.label4)
            Me.panel4.Controls.Add(Me.label5)
            Me.panel4.Controls.Add(Me.tbDownStart)
            Me.panel4.Controls.Add(Me.tbDownEnd)
            Me.panel4.Dock = System.Windows.Forms.DockStyle.Top
            Me.panel4.Location = New System.Drawing.Point(0, 0)
            Me.panel4.Name = "panel4"
            Me.panel4.Size = New System.Drawing.Size(291, 90)
            Me.panel4.TabIndex = 10
            ' 
            ' label3
            ' 
            Me.label3.AutoSize = True
            Me.label3.Location = New System.Drawing.Point(3, 11)
            Me.label3.Name = "label3"
            Me.label3.Size = New System.Drawing.Size(152, 25)
            Me.label3.TabIndex = 0
            Me.label3.Text = "下方標點工具列"
            ' 
            ' label4
            ' 
            Me.label4.AutoSize = True
            Me.label4.Location = New System.Drawing.Point(5, 48)
            Me.label4.Name = "label4"
            Me.label4.Size = New System.Drawing.Size(52, 25)
            Me.label4.TabIndex = 1
            Me.label4.Text = "起始"
            ' 
            ' label5
            ' 
            Me.label5.AutoSize = True
            Me.label5.Location = New System.Drawing.Point(135, 48)
            Me.label5.Name = "label5"
            Me.label5.Size = New System.Drawing.Size(52, 25)
            Me.label5.TabIndex = 2
            Me.label5.Text = "結束"
            ' 
            ' tbDownStart
            ' 
            Me.tbDownStart.Location = New System.Drawing.Point(63, 45)
            Me.tbDownStart.Name = "tbDownStart"
            Me.tbDownStart.Size = New System.Drawing.Size(67, 34)
            Me.tbDownStart.TabIndex = 3
            ' 
            ' tbDownEnd
            ' 
            Me.tbDownEnd.Location = New System.Drawing.Point(193, 45)
            Me.tbDownEnd.Name = "tbDownEnd"
            Me.tbDownEnd.Size = New System.Drawing.Size(63, 34)
            Me.tbDownEnd.TabIndex = 4
            ' 
            ' btSingleDown
            ' 
            Me.btSingleDown.Location = New System.Drawing.Point(193, 233)
            Me.btSingleDown.Name = "btSingleDown"
            Me.btSingleDown.Size = New System.Drawing.Size(88, 33)
            Me.btSingleDown.TabIndex = 8
            Me.btSingleDown.Text = "下移↓"
            Me.btSingleDown.UseVisualStyleBackColor = True
            ' 
            ' btSingleUp
            ' 
            Me.btSingleUp.Location = New System.Drawing.Point(193, 194)
            Me.btSingleUp.Name = "btSingleUp"
            Me.btSingleUp.Size = New System.Drawing.Size(88, 33)
            Me.btSingleUp.TabIndex = 7
            Me.btSingleUp.Text = "上移↑"
            Me.btSingleUp.UseVisualStyleBackColor = True
            ' 
            ' btSingleDel
            ' 
            Me.btSingleDel.BackColor = System.Drawing.Color.Transparent
            Me.btSingleDel.Location = New System.Drawing.Point(193, 136)
            Me.btSingleDel.Name = "btSingleDel"
            Me.btSingleDel.Size = New System.Drawing.Size(88, 33)
            Me.btSingleDel.TabIndex = 6
            Me.btSingleDel.Text = "刪除"
            Me.btSingleDel.UseVisualStyleBackColor = False
            ' 
            ' btSingleAdd
            ' 
            Me.btSingleAdd.Location = New System.Drawing.Point(193, 96)
            Me.btSingleAdd.Name = "btSingleAdd"
            Me.btSingleAdd.Size = New System.Drawing.Size(88, 33)
            Me.btSingleAdd.TabIndex = 5
            Me.btSingleAdd.Text = "新增"
            Me.btSingleAdd.UseVisualStyleBackColor = True
            ' 
            ' panel6
            ' 
            Me.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.panel6.Controls.Add(Me.btLeft2Right)
            Me.panel6.Controls.Add(Me.btLeft2Down)
            Me.panel6.Controls.Add(Me.lbLeftList)
            Me.panel6.Controls.Add(Me.panel7)
            Me.panel6.Controls.Add(Me.btLeftDown)
            Me.panel6.Controls.Add(Me.btLeftUp)
            Me.panel6.Controls.Add(Me.btLeftDel)
            Me.panel6.Controls.Add(Me.btLeftAdd)
            Me.panel6.Dock = System.Windows.Forms.DockStyle.Left
            Me.panel6.Location = New System.Drawing.Point(3, 3)
            Me.panel6.Name = "panel6"
            Me.panel6.Size = New System.Drawing.Size(293, 407)
            Me.panel6.TabIndex = 2
            ' 
            ' btLeft2Right
            ' 
            Me.btLeft2Right.Location = New System.Drawing.Point(193, 290)
            Me.btLeft2Right.Name = "btLeft2Right"
            Me.btLeft2Right.Size = New System.Drawing.Size(88, 33)
            Me.btLeft2Right.TabIndex = 14
            Me.btLeft2Right.Text = "右→→"
            Me.btLeft2Right.UseVisualStyleBackColor = True
            ' 
            ' btLeft2Down
            ' 
            Me.btLeft2Down.Location = New System.Drawing.Point(193, 329)
            Me.btLeft2Down.Name = "btLeft2Down"
            Me.btLeft2Down.Size = New System.Drawing.Size(88, 33)
            Me.btLeft2Down.TabIndex = 13
            Me.btLeft2Down.Text = "下→"
            Me.btLeft2Down.UseVisualStyleBackColor = True
            ' 
            ' lbLeftList
            ' 
            Me.lbLeftList.Dock = System.Windows.Forms.DockStyle.Left
            Me.lbLeftList.FormattingEnabled = True
            Me.lbLeftList.ItemHeight = 25
            Me.lbLeftList.Location = New System.Drawing.Point(0, 90)
            Me.lbLeftList.Name = "lbLeftList"
            Me.lbLeftList.Size = New System.Drawing.Size(187, 313)
            Me.lbLeftList.TabIndex = 9
            ' 
            ' panel7
            ' 
            Me.panel7.Controls.Add(Me.cbLeftSingle)
            Me.panel7.Controls.Add(Me.label12)
            Me.panel7.Controls.Add(Me.tbLeftEnd)
            Me.panel7.Controls.Add(Me.label14)
            Me.panel7.Controls.Add(Me.label15)
            Me.panel7.Controls.Add(Me.tbLeftStart)
            Me.panel7.Dock = System.Windows.Forms.DockStyle.Top
            Me.panel7.Location = New System.Drawing.Point(0, 0)
            Me.panel7.Name = "panel7"
            Me.panel7.Size = New System.Drawing.Size(289, 90)
            Me.panel7.TabIndex = 12
            ' 
            ' label12
            ' 
            Me.label12.AutoSize = True
            Me.label12.Location = New System.Drawing.Point(4, 11)
            Me.label12.Name = "label12"
            Me.label12.Size = New System.Drawing.Size(152, 25)
            Me.label12.TabIndex = 0
            Me.label12.Text = "左側標點工具列"
            ' 
            ' tbLeftEnd
            ' 
            Me.tbLeftEnd.Location = New System.Drawing.Point(193, 45)
            Me.tbLeftEnd.Name = "tbLeftEnd"
            Me.tbLeftEnd.Size = New System.Drawing.Size(67, 34)
            Me.tbLeftEnd.TabIndex = 11
            ' 
            ' label14
            ' 
            Me.label14.AutoSize = True
            Me.label14.Location = New System.Drawing.Point(4, 48)
            Me.label14.Name = "label14"
            Me.label14.Size = New System.Drawing.Size(52, 25)
            Me.label14.TabIndex = 1
            Me.label14.Text = "起始"
            ' 
            ' label15
            ' 
            Me.label15.AutoSize = True
            Me.label15.Location = New System.Drawing.Point(135, 48)
            Me.label15.Name = "label15"
            Me.label15.Size = New System.Drawing.Size(52, 25)
            Me.label15.TabIndex = 10
            Me.label15.Text = "結束"
            ' 
            ' tbLeftStart
            ' 
            Me.tbLeftStart.Location = New System.Drawing.Point(62, 45)
            Me.tbLeftStart.Name = "tbLeftStart"
            Me.tbLeftStart.Size = New System.Drawing.Size(67, 34)
            Me.tbLeftStart.TabIndex = 3
            ' 
            ' btLeftDown
            ' 
            Me.btLeftDown.Location = New System.Drawing.Point(193, 236)
            Me.btLeftDown.Name = "btLeftDown"
            Me.btLeftDown.Size = New System.Drawing.Size(88, 33)
            Me.btLeftDown.TabIndex = 8
            Me.btLeftDown.Text = "下移↓"
            Me.btLeftDown.UseVisualStyleBackColor = True
            ' 
            ' btLeftUp
            ' 
            Me.btLeftUp.Location = New System.Drawing.Point(193, 194)
            Me.btLeftUp.Name = "btLeftUp"
            Me.btLeftUp.Size = New System.Drawing.Size(88, 33)
            Me.btLeftUp.TabIndex = 7
            Me.btLeftUp.Text = "上移↑"
            Me.btLeftUp.UseVisualStyleBackColor = True
            ' 
            ' btLeftDel
            ' 
            Me.btLeftDel.Location = New System.Drawing.Point(193, 139)
            Me.btLeftDel.Name = "btLeftDel"
            Me.btLeftDel.Size = New System.Drawing.Size(88, 33)
            Me.btLeftDel.TabIndex = 6
            Me.btLeftDel.Text = "刪除"
            Me.btLeftDel.UseVisualStyleBackColor = True
            ' 
            ' btLeftAdd
            ' 
            Me.btLeftAdd.BackColor = System.Drawing.Color.Transparent
            Me.btLeftAdd.Location = New System.Drawing.Point(193, 96)
            Me.btLeftAdd.Name = "btLeftAdd"
            Me.btLeftAdd.Size = New System.Drawing.Size(88, 33)
            Me.btLeftAdd.TabIndex = 5
            Me.btLeftAdd.Text = "新增"
            Me.btLeftAdd.UseVisualStyleBackColor = False
            ' 
            ' btOK
            ' 
            Me.btOK.DialogResult = System.Windows.Forms.DialogResult.OK
            Me.btOK.Location = New System.Drawing.Point(662, 7)
            Me.btOK.Name = "btOK"
            Me.btOK.Size = New System.Drawing.Size(98, 40)
            Me.btOK.TabIndex = 1
            Me.btOK.Text = "確定"
            Me.btOK.UseVisualStyleBackColor = True
            ' 
            ' btCancel
            ' 
            Me.btCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Me.btCancel.Location = New System.Drawing.Point(777, 6)
            Me.btCancel.Name = "btCancel"
            Me.btCancel.Size = New System.Drawing.Size(98, 40)
            Me.btCancel.TabIndex = 2
            Me.btCancel.Text = "取消"
            Me.btCancel.UseVisualStyleBackColor = True
            ' 
            ' panel3
            ' 
            Me.panel3.Controls.Add(Me.btOK)
            Me.panel3.Controls.Add(Me.btCancel)
            Me.panel3.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.panel3.Location = New System.Drawing.Point(0, 451)
            Me.panel3.Name = "panel3"
            Me.panel3.Size = New System.Drawing.Size(893, 54)
            Me.panel3.TabIndex = 3
            ' 
            ' cbLeftSingle
            ' 
            Me.cbLeftSingle.AutoSize = True
            Me.cbLeftSingle.Location = New System.Drawing.Point(162, 11)
            Me.cbLeftSingle.Name = "cbLeftSingle"
            Me.cbLeftSingle.Size = New System.Drawing.Size(114, 29)
            Me.cbLeftSingle.TabIndex = 12
            Me.cbLeftSingle.Text = "單次標點"
            Me.cbLeftSingle.UseVisualStyleBackColor = True
            ' 
            ' cbDownSingle
            ' 
            Me.cbDownSingle.AutoSize = True
            Me.cbDownSingle.Location = New System.Drawing.Point(167, 11)
            Me.cbDownSingle.Name = "cbDownSingle"
            Me.cbDownSingle.Size = New System.Drawing.Size(114, 29)
            Me.cbDownSingle.TabIndex = 13
            Me.cbDownSingle.Text = "單次標點"
            Me.cbDownSingle.UseVisualStyleBackColor = True
            ' 
            ' cbRightSingle
            ' 
            Me.cbRightSingle.AutoSize = True
            Me.cbRightSingle.Location = New System.Drawing.Point(167, 11)
            Me.cbRightSingle.Name = "cbRightSingle"
            Me.cbRightSingle.Size = New System.Drawing.Size(114, 29)
            Me.cbRightSingle.TabIndex = 13
            Me.cbRightSingle.Text = "單次標點"
            Me.cbRightSingle.UseVisualStyleBackColor = True
            ' 
            ' OptionForm
            ' 
            Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0F, 25.0F)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.ClientSize = New System.Drawing.Size(893, 505)
            Me.Controls.Add(Me.tabControl)
            Me.Controls.Add(Me.panel3)
            Me.Font = New System.Drawing.Font("微軟正黑體", 12.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
            Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
            Me.Name = "OptionForm"
            Me.Text = "選項"
            Me.tabControl.ResumeLayout(False)
            Me.tpNormal.ResumeLayout(False)
            Me.tpNormal.PerformLayout()
            CType(Me.tbBackupTime, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.tbButtonFontSize, System.ComponentModel.ISupportInitialize).EndInit()
            Me.groupBox1.ResumeLayout(False)
            Me.groupBox1.PerformLayout()
            Me.tpButton.ResumeLayout(False)
            Me.panel2.ResumeLayout(False)
            Me.panel5.ResumeLayout(False)
            Me.panel5.PerformLayout()
            Me.panel1.ResumeLayout(False)
            Me.panel4.ResumeLayout(False)
            Me.panel4.PerformLayout()
            Me.panel6.ResumeLayout(False)
            Me.panel7.ResumeLayout(False)
            Me.panel7.PerformLayout()
            Me.panel3.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Private tabControl As System.Windows.Forms.TabControl
        Private tpNormal As System.Windows.Forms.TabPage
        Friend WithEvents btSetFont As System.Windows.Forms.Button
        Private label1 As System.Windows.Forms.Label
        Private tpButton As System.Windows.Forms.TabPage
        Friend WithEvents btOK As System.Windows.Forms.Button
        Private btCancel As System.Windows.Forms.Button
        Private colorDialog As System.Windows.Forms.ColorDialog
        Private fontDialog As System.Windows.Forms.FontDialog
        Friend WithEvents btSetBackColor As System.Windows.Forms.Button
        Friend WithEvents btSetForeColor As System.Windows.Forms.Button
        Private label2 As System.Windows.Forms.Label
        Private panel1 As System.Windows.Forms.Panel
        Friend WithEvents btSingleDown As System.Windows.Forms.Button
        Friend WithEvents btSingleUp As System.Windows.Forms.Button
        Friend WithEvents btSingleDel As System.Windows.Forms.Button
        Friend WithEvents btSingleAdd As System.Windows.Forms.Button
        Private tbDownEnd As System.Windows.Forms.TextBox
        Private tbDownStart As System.Windows.Forms.TextBox
        Private label5 As System.Windows.Forms.Label
        Private label4 As System.Windows.Forms.Label
        Private label3 As System.Windows.Forms.Label
        Private lbDownList As System.Windows.Forms.ListBox
        Private panel2 As System.Windows.Forms.Panel
        Private lbRightList As System.Windows.Forms.ListBox
        Friend WithEvents btContinueDown As System.Windows.Forms.Button
        Friend WithEvents btContinueUp As System.Windows.Forms.Button
        Friend WithEvents btContinueDel As System.Windows.Forms.Button
        Friend WithEvents btContinueAdd As System.Windows.Forms.Button
        Private tbRightStart As System.Windows.Forms.TextBox
        Private label7 As System.Windows.Forms.Label
        Private label8 As System.Windows.Forms.Label
        Private tbRightEnd As System.Windows.Forms.TextBox
        Private label6 As System.Windows.Forms.Label
        Private panel5 As System.Windows.Forms.Panel
        Private panel4 As System.Windows.Forms.Panel
        Private panel3 As System.Windows.Forms.Panel
        Private groupBox1 As System.Windows.Forms.GroupBox
        Private label9 As System.Windows.Forms.Label
        Private rbMouseRight As System.Windows.Forms.RadioButton
        Private rbMouseLeft As System.Windows.Forms.RadioButton
        Friend WithEvents btRight2Down As System.Windows.Forms.Button
        Friend WithEvents btDown2Right As System.Windows.Forms.Button
        Private label10 As System.Windows.Forms.Label
        Private tbButtonFontSize As System.Windows.Forms.NumericUpDown
        Private cbAutoBackup As System.Windows.Forms.CheckBox
        Private cbCursorKeepLast3Line As System.Windows.Forms.CheckBox
        Private label13 As System.Windows.Forms.Label
        Private label11 As System.Windows.Forms.Label
        Private tbBackupTime As System.Windows.Forms.NumericUpDown
        Private cbRememberLastPos As System.Windows.Forms.CheckBox
        Private panel6 As System.Windows.Forms.Panel
        Friend WithEvents btLeft2Down As System.Windows.Forms.Button
        Private lbLeftList As System.Windows.Forms.ListBox
        Private panel7 As System.Windows.Forms.Panel
        Private label12 As System.Windows.Forms.Label
        Private tbLeftEnd As System.Windows.Forms.TextBox
        Private label14 As System.Windows.Forms.Label
        Private label15 As System.Windows.Forms.Label
        Private tbLeftStart As System.Windows.Forms.TextBox
        Friend WithEvents btLeftDown As System.Windows.Forms.Button
        Friend WithEvents btLeftUp As System.Windows.Forms.Button
        Friend WithEvents btLeftDel As System.Windows.Forms.Button
        Friend WithEvents btLeftAdd As System.Windows.Forms.Button
        Friend WithEvents btRight2Left As System.Windows.Forms.Button
        Friend WithEvents btDown2Left As System.Windows.Forms.Button
        Friend WithEvents btLeft2Right As System.Windows.Forms.Button
        Private cbRightSingle As System.Windows.Forms.CheckBox
        Private cbDownSingle As System.Windows.Forms.CheckBox
        Private cbLeftSingle As System.Windows.Forms.CheckBox
    End Class
End Namespace