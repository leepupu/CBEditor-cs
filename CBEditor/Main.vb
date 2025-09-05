Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Reflection
Imports System.Resources
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Namespace CBEditor
    Public Partial Class MainForm
        Inherits Form

        Private SetupLanguage As String
        Public childForm As MDIForm
        Private optionForm As OptionForm = New OptionForm()
        Private ProgramName As String = "CBEditor"
        Private DownButtonList As List(Of Button) = New List(Of Button)()
        Private RightButtonList As List(Of Button) = New List(Of Button)()
        Private LeftButtonList As List(Of Button) = New List(Of Button)()
        Public sContinueSign As String = ""

        Public Sub New()
            SetupLanguage = Properties.Settings.Default.Language
            Thread.CurrentThread.CurrentCulture = New CultureInfo(SetupLanguage)
            Thread.CurrentThread.CurrentUICulture = New CultureInfo(SetupLanguage)
            InitializeComponent()
            NewRichText()
            optionForm.mainForm = Me
            Setting.FirstLoad()        ' 讀取設定
            Setting.LoadFromFile()     ' 讀取設定
            ChangeWindows()
            ChangeSetting()            ' 變更設定
        End Sub

        Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs)
            Properties.Settings.Default.Language = SetupLanguage
            Properties.Settings.Default.Save()

            Setting.MainFormLeft = Left
            Setting.MainFormTop = Top
            Setting.MainFormWidht = Width
            Setting.MainFormHeight = Height
            Setting.MainDownPanelHeight = panelDown.Height
            Setting.MainRightPanelWidth = panelRight.Width
            Setting.MainLeftPanelWidth = panelLeft.Width

            Setting.LastSave()
        End Sub

        Private Sub NewRichText()
            childForm = New MDIForm()
            ' Set the Parent Form of the Child window.
            childForm.MdiParent = Me
            childForm.mainForm = Me
            childForm.MaximizeBox = False
            childForm.MinimizeBox = False
            childForm.ControlBox = False
            childForm.WindowState = FormWindowState.Maximized
            ' Display the new form.
            childForm.Show()
        End Sub

        Private Sub 復原UToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.RichTextUndo()
        End Sub

        Private Sub 取消復原RToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.RichTextRedo()
        End Sub

        Private Sub 開啟OToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.OpenFile()
        End Sub

        Private Sub 儲存SToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.SaveFile()
        End Sub

        Private Sub 新增NToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.OpenNewFile()
        End Sub

        Private Sub 新增NToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.OpenNewFile()
        End Sub

        Private Sub 開啟OToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.OpenFile()
        End Sub

        Private Sub 儲存SToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.SaveFile()
        End Sub

        Private Sub 另存新檔AToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.SaveAsFile()
        End Sub

        Private Sub 剪下UToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.RichTextCut()
        End Sub

        Private Sub 複製CToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.RichTextCopy()
        End Sub

        Private Sub 貼上PToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.RichTextPaste()
        End Sub

        Private Sub 剪下TToolStripMenuItem_Click(sender As Object, e As EventArgs)
            剪下UToolStripButton_Click(sender, e)
        End Sub

        Private Sub 複製CToolStripMenuItem_Click(sender As Object, e As EventArgs)
            複製CToolStripButton_Click(sender, e)
        End Sub

        Private Sub 貼上PToolStripMenuItem_Click(sender As Object, e As EventArgs)
            貼上PToolStripButton_Click(sender, e)
        End Sub

        Private Sub 全選AToolStripMenuItem_Click(sender As Object, e As EventArgs)
            If tbFindText.Focused Then
                tbFindText.SelectAll()
            Else
                childForm.RichTextSelectAll()
            End If
        End Sub

        Private Sub MainForm_Shown(sender As Object, e As EventArgs)
            ' 只是為了讓子視窗正確卡在它的位置
            Width += 1
            Width -= 1
        End Sub

        ' 更新設定內容
        Public Sub ChangeSetting()
            LoadDownButton()        ' 載入下方（單次）的按鈕
            LoadRightButton()       ' 載入右方連續的按鈕
            LoadLeftButton()        ' 載入左方連續的按鈕

            childForm.ChangeSetting()
        End Sub

        ' 變更視窗畫面
        Public Sub ChangeWindows()
            If Setting.MainFormLeft <> -1 Then
                Left = Setting.MainFormLeft
            End If
            If Setting.MainFormTop <> -1 Then
                Top = Setting.MainFormTop
            End If
            If Setting.MainFormWidht <> 0 Then
                Width = Setting.MainFormWidht
            End If
            If Setting.MainFormHeight <> 0 Then
                Height = Setting.MainFormHeight
            End If
            If Setting.MainDownPanelHeight <> 0 Then
                panelDown.Height = Setting.MainDownPanelHeight
            End If
            If Setting.MainRightPanelWidth <> 0 Then
                panelRight.Width = Setting.MainRightPanelWidth
            End If
            If Setting.MainLeftPanelWidth <> 0 Then
                panelLeft.Width = Setting.MainLeftPanelWidth
            End If
        End Sub

        ' 載入下方（單次）的按鈕
        Private Sub LoadDownButton()
            For Each button In DownButtonList
                button.Dispose()
            Next
            DownButtonList.Clear()
            'For i As Integer = Setting.DownList.Count To 1 Step -1
            For i As Integer = 0 To Setting.DownList.Count - 1
                Dim button As Button = New Button()
                button.Text = Setting.DownList(i)
                button.Parent = panelDown
                button.Dock = DockStyle.Right
                'button.AutoSize = True
                button.Font = New System.Drawing.Font(button.Font.Name, Setting.ButtonFontSize)
                button.Width = TextRenderer.MeasureText(button.Text, button.Font).Width + 10
                'AddHandler button.Click, AddressOf CheckButtonClick
                'AddHandler button.MouseDown, AddressOf CheckButtonClick

                If Setting.DownIsSingle Then
                    AddHandler button.Click, AddressOf SingleButtonClick
                Else
                    AddHandler button.Click, AddressOf CheckButtonClick
                End If
                DownButtonList.Add(button)
            Next
        End Sub

        ' 載入右方（連續）的按鈕
        Private Sub LoadRightButton()
            For Each button In RightButtonList
                button.Dispose()
            Next
            RightButtonList.Clear()
            For i As Integer = Setting.RightList.Count To 1 Step -1
                Dim button As Button = New Button()
                button.Text = Setting.RightList(i - 1)
                button.Parent = panelRight
                button.Dock = DockStyle.Top
                button.AutoSize = True
                button.Font = New System.Drawing.Font(button.Font.Name, Setting.ButtonFontSize)
                'AddHandler button.Click, AddressOf CheckButtonClick

                If Setting.RightIsSingle Then
                    AddHandler button.Click, AddressOf SingleButtonClick
                Else
                    AddHandler button.Click, AddressOf CheckButtonClick
                End If

                'AddHandler button.MouseDown, AddressOf CheckButtonClick
                RightButtonList.Add(button)
            Next
        End Sub

        ' 載入左方（連續）的按鈕
        Private Sub LoadLeftButton()
            For Each button In LeftButtonList
                button.Dispose()
            Next
            LeftButtonList.Clear()
            For i As Integer = Setting.LeftList.Count To 1 Step -1
                Dim button As Button = New Button()
                button.Text = Setting.LeftList(i - 1)
                button.Parent = panelLeft
                button.Dock = DockStyle.Top
                button.AutoSize = True
                button.Font = New System.Drawing.Font(button.Font.Name, Setting.ButtonFontSize)
                'AddHandler button.Click, AddressOf CheckButtonClick
                'AddHandler button.Click, AddressOf SingleButtonClick  ' 左方按鈕只能單次
                If Setting.LeftIsSingle Then
                    AddHandler button.Click, AddressOf SingleButtonClick
                Else
                    AddHandler button.Click, AddressOf CheckButtonClick
                End If

                'AddHandler button.MouseDown, AddressOf CheckButtonClick
                LeftButtonList.Add(button)
            Next
        End Sub

        ' 檢查有沒有按下 Ctrl，以判斷要執行哪個功能
        Private Sub CheckButtonClick(sender As Object, e As EventArgs)
            'If (ModifierKeys And Keys.Control) = Keys.Control Then
            '    SingleButtonClick(sender, e)
            'Else
            '    ContinueButtonClick(sender, e)
            'End If
            ContinueButtonClick(sender, e)
        End Sub

        Private Sub SingleButtonClick(sender As Object, e As EventArgs)
            Dim button As Button = CType(sender, Button)
            Dim sStart As String = button.Text
            Dim sEnd As String = ""

            Dim iPos As Integer = sStart.IndexOf(" ... ")
            If iPos >= 0 Then
                sEnd = sStart.Substring(iPos + 5)
                sStart = sStart.Substring(0, iPos)
            End If

            ' 如果有按下 alt , 則是用取代模式, 所選的文字都被取代.
            ' 如果沒有選, 則是第一個字被取代
            ' ps. 後來改成若有選擇文字, 沒有文字被取代
            If ((ModifierKeys And Keys.Alt) = Keys.Alt) Then ' Or (sStart = "del" And sEnd = "") Then
                If childForm.RichText.SelectionLength = 0 Then
                    childForm.RichText.SelectionLength = 1
                    childForm.RichText.SelectedText = ""
                End If
            End If

            If sStart = "del" And sEnd = "" Then
                sStart = ""
            End If

            childForm.RichText.SelectedText = sStart + childForm.RichText.SelectedText + sEnd
            childForm.RichText.Focus()
        End Sub

        Private Sub ContinueButtonClick(sender As Object, e As EventArgs)
            UnColorAllButton() ' 取消所有 Button 背景色

            Dim button As Button = CType(sender, Button)
            
            If sContinueSign = button.Text Then
                ' 按原來的按鈕, 所以取消
                lbContinueSignText.Text = "連續標點："
                sContinueSign = ""
            Else
                lbContinueSignText.Text = "連續標點：" + button.Text
                sContinueSign = button.Text
                button.BackColor = Color.Yellow
            End If
            childForm.RichText.Focus()
        End Sub

        Private Sub UnColorAllButton()
            For Each button In RightButtonList
                button.BackColor = Color.Transparent
            Next
            For Each button In DownButtonList
                button.BackColor = Color.Transparent
            Next
            For Each button In LeftButtonList
                button.BackColor = Color.Transparent
            Next
        End Sub

        Private Sub 結束XToolStripMenuItem_Click(sender As Object, e As EventArgs)
            Close()
        End Sub

        Private Sub 搜尋ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            tbFindText.Focus()
            tbFindText.SelectAll()
        End Sub

        ' 找下一筆
        Private Sub toolStripButton1_Click(sender As Object, e As EventArgs)
            If tbFindText.Text = "" Then
                MessageBox.Show("請輸入搜尋字串", "CBEditor")
                tbFindText.Focus()
                Return
            End If
            Dim selectStart As Integer = childForm.RichText.SelectionStart + childForm.RichText.SelectedText.Length

            Dim iPos As Integer = childForm.RichText.Find(tbFindText.Text, selectStart, RichTextBoxFinds.None)

            If iPos = -1 Then
                If selectStart = 0 Then
                    MessageBox.Show("找不到符合的字串", "真的找不到")
                Else
                    Dim res As DialogResult = MessageBox.Show("找不到符合的字串，要從文件開頭尋找嗎？", "尋找下一個", MessageBoxButtons.YesNo)
                    If res = DialogResult.Yes Then
                        childForm.RichText.SelectionStart = 0
                        childForm.RichText.SelectionLength = 0
                        toolStripButton1_Click(Me, e)
                    End If
                End If
            End If
        End Sub

        ' 找上一筆
        Private Sub toolStripButton2_Click(sender As Object, e As EventArgs)
            If tbFindText.Text = "" Then
                MessageBox.Show("請輸入搜尋字串", "CBEditor")
                tbFindText.Focus()
                Return
            End If
            Dim selectStart As Integer = childForm.RichText.SelectionStart ' + childForm.RichText.SelectedText.Length

            Dim iPos As Integer = childForm.RichText.Find(tbFindText.Text, 0, selectStart, RichTextBoxFinds.Reverse)

            If iPos = -1 Then
                If selectStart = 0 Then
                    MessageBox.Show("找不到符合的字串","真的找不到")
                Else
                    Dim res As DialogResult = MessageBox.Show("找不到符合的字串，要從文件結尾尋找嗎？", "尋找下一個", MessageBoxButtons.YesNo)
                    If res = DialogResult.Yes Then
                        childForm.RichText.SelectionStart = 0
                        childForm.RichText.SelectionLength = 0
                        toolStripButton2_Click(Me, e)
                    End If
                End If
            End If
        End Sub

        Private Sub tbFindText_KeyDown(sender As Object, e As KeyEventArgs)
            If e.KeyCode = Keys.Enter Then
                childForm.RichText.Focus()
                toolStripButton1_Click(Me, e)
            End If
        End Sub

        Private Sub 尋找下一筆ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.RichText.Focus()
            toolStripButton1_Click(Me, e)
        End Sub

        Private Sub 尋找上一筆ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.RichText.Focus()
            toolStripButton2_Click(Me, e)
        End Sub

        Private Sub 關於AToolStripMenuItem_Click(sender As Object, e As EventArgs)
            Dim ver As String = GetType(MainForm).Assembly.GetName().Version.ToString()

            ' 在標題加入版本號前二位，即後面的 .0.0 不要了。
            ver = "v" + ver.Replace(".0.0", "")
            MessageBox.Show("CBETA 標點編輯程式 " + ver, "CBEditor")
        End Sub

        Private Sub 按鈕說明ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            Dim helpForm As HelpForm = New HelpForm()
            helpForm.ShowDialog()
        End Sub

        Private Sub 說明LToolStripButton_Click(sender As Object, e As EventArgs)
            按鈕說明ToolStripMenuItem_Click( sender,  e)
        End Sub

        Private Sub tsbUndo_Click(sender As Object, e As EventArgs)
            childForm.RichTextUndo()
        End Sub

        Private Sub tsbRedo_Click(sender As Object, e As EventArgs)
            childForm.RichTextRedo()
        End Sub

        Private Sub 工具TToolStripMenuItem_Click(sender As Object, e As EventArgs)
            optionForm.LoadFromSetting()
            Dim result As DialogResult = optionForm.ShowDialog()
            If result = DialogResult.OK Then
                ChangeSetting()
            End If
        End Sub

        Private Sub 關閉toolStripMenuItem_Click(sender As Object, e As EventArgs)
            childForm.OpenNewFile()
        End Sub

        Private Sub 關閉ToolStripButton_Click(sender As Object, e As EventArgs)
            childForm.OpenNewFile()
        End Sub

        Private Sub 取代ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            Dim replaceForm As ReplaceForm = New ReplaceForm()
            replaceForm.mainForm = Me
            replaceForm.ShowDialog()
        End Sub
    End Class
End Namespace