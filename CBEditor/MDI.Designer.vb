Namespace CBEditor
    Partial Class MDIForm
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
            Me.components = New System.ComponentModel.Container()
            Me.RichText = New System.Windows.Forms.RichTextBox()
            Me.contextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.全選ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.toolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
            Me.剪下ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.複製ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.貼上ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
            Me.saveFileDialog = New System.Windows.Forms.SaveFileDialog()
            Me.openFileDialog = New System.Windows.Forms.OpenFileDialog()
            Me.timerBackup = New System.Windows.Forms.Timer(Me.components)
            Me.contextMenuStrip1.SuspendLayout()
            Me.SuspendLayout()
            ' 
            ' RichText
            ' 
            Me.RichText.ContextMenuStrip = Me.contextMenuStrip1
            Me.RichText.Dock = System.Windows.Forms.DockStyle.Fill
            Me.RichText.HideSelection = False
            Me.RichText.Location = New System.Drawing.Point(0, 0)
            Me.RichText.Name = "RichText"
            Me.RichText.Size = New System.Drawing.Size(591, 450)
            Me.RichText.TabIndex = 0
            Me.RichText.Text = ""
            AddHandler Me.RichText.SelectionChanged, AddressOf Me.RichText_SelectionChanged
            AddHandler Me.RichText.TextChanged, AddressOf Me.RichText_TextChanged
            AddHandler Me.RichText.MouseDown, AddressOf Me.RichText_MouseDown
            AddHandler Me.RichText.MouseUp, AddressOf Me.RichText_MouseUp
            ' 
            ' contextMenuStrip1
            ' 
            Me.contextMenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
            Me.contextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() { _
            Me.全選ToolStripMenuItem, _
            Me.toolStripMenuItem1, _
            Me.剪下ToolStripMenuItem, _
            Me.複製ToolStripMenuItem, _
            Me.貼上ToolStripMenuItem})
            Me.contextMenuStrip1.Name = "contextMenuStrip1"
            Me.contextMenuStrip1.Size = New System.Drawing.Size(99, 98)
            ' 
            ' 全選ToolStripMenuItem
            ' 
            Me.全選ToolStripMenuItem.Name = "全選ToolStripMenuItem"
            Me.全選ToolStripMenuItem.Size = New System.Drawing.Size(98, 22)
            Me.全選ToolStripMenuItem.Text = "全選"
            AddHandler Me.全選ToolStripMenuItem.Click, AddressOf Me.全選ToolStripMenuItem_Click
            ' 
            ' toolStripMenuItem1
            ' 
            Me.toolStripMenuItem1.Name = "toolStripMenuItem1"
            Me.toolStripMenuItem1.Size = New System.Drawing.Size(95, 6)
            ' 
            ' 剪下ToolStripMenuItem
            ' 
            Me.剪下ToolStripMenuItem.Name = "剪下ToolStripMenuItem"
            Me.剪下ToolStripMenuItem.Size = New System.Drawing.Size(98, 22)
            Me.剪下ToolStripMenuItem.Text = "剪下"
            AddHandler Me.剪下ToolStripMenuItem.Click, AddressOf Me.剪下ToolStripMenuItem_Click
            ' 
            ' 複製ToolStripMenuItem
            ' 
            Me.複製ToolStripMenuItem.Name = "複製ToolStripMenuItem"
            Me.複製ToolStripMenuItem.Size = New System.Drawing.Size(98, 22)
            Me.複製ToolStripMenuItem.Text = "複製"
            AddHandler Me.複製ToolStripMenuItem.Click, AddressOf Me.複製ToolStripMenuItem_Click
            ' 
            ' 貼上ToolStripMenuItem
            ' 
            Me.貼上ToolStripMenuItem.Name = "貼上ToolStripMenuItem"
            Me.貼上ToolStripMenuItem.Size = New System.Drawing.Size(98, 22)
            Me.貼上ToolStripMenuItem.Text = "貼上"
            AddHandler Me.貼上ToolStripMenuItem.Click, AddressOf Me.貼上ToolStripMenuItem_Click
            ' 
            ' saveFileDialog
            ' 
            Me.saveFileDialog.Filter = "文字檔案(*.txt)|*.txt|所有檔案 (*.*)|*.*"
            ' 
            ' openFileDialog
            ' 
            Me.openFileDialog.AutoUpgradeEnabled = False
            Me.openFileDialog.Filter = "文字檔案(*.txt)|*.txt|所有檔案 (*.*)|*.*"
            Me.openFileDialog.RestoreDirectory = True
            ' 
            ' timerBackup
            ' 
            Me.timerBackup.Enabled = True
            Me.timerBackup.Interval = 5000
            AddHandler Me.timerBackup.Tick, AddressOf Me.timerBackup_Tick
            ' 
            ' MDIForm
            ' 
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
            Me.AutoScroll = True
            Me.ClientSize = New System.Drawing.Size(591, 450)
            Me.ControlBox = False
            Me.Controls.Add(Me.RichText)
            Me.Font = New System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.Name = "MDIForm"
            Me.ShowIcon = False
            Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
            AddHandler Me.FormClosing, AddressOf Me.MDIForm_FormClosing
            Me.contextMenuStrip1.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

#End Region

        Public RichText As System.Windows.Forms.RichTextBox
        Private saveFileDialog As System.Windows.Forms.SaveFileDialog
        Private openFileDialog As System.Windows.Forms.OpenFileDialog
        Private contextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
        Private 全選ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private toolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
        Private 剪下ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 複製ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private 貼上ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
        Private timerBackup As System.Windows.Forms.Timer
    End Class
End Namespace