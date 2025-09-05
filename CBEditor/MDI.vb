Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.IO
Imports System.Windows.Forms
Imports System.Runtime.InteropServices

Namespace CBEditor
    Public Partial Class MDIForm
        Inherits Form

        ' RichEdit 設定
        Const EM_SETOPTIONS As Integer = &H44D      ' WM_USER + 77
        Const ECOOP_AND As Integer = &H3
        Const ECO_AUTOWORDSELECTION As Integer = &H1

        Private IsTextChanged As Boolean = False     ' 文字有沒有更改過
        Private FileName As String = ""           ' 檔名
        Private BackupFileName As String = ""     ' 備份檔名
        Public mainForm As MainForm
        Private LastEditedPosition As Integer = 0     ' 最後編輯位置

        Const WM_USER As Integer = &H400
        Const EM_GETSCROLLPOS As Integer = WM_USER + 221
        Const EM_SETSCROLLPOS As Integer = WM_USER + 222

        <DllImport("user32.dll")>
        Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As Integer, ByRef lParam As Point) As Integer
        End Function

        <DllImport("User32.dll")>
        Public Shared Function GetScrollPos(hWnd As IntPtr, nBar As Integer) As Integer
        End Function

        <DllImport("User32.dll")>
        Public Shared Function SendMessage(hWnd As IntPtr, msg As UInteger, wParam As IntPtr, lParam As IntPtr) As Integer
        End Function

        Public Sub New()
            InitializeComponent()
            SendMessage(
                RichText.Handle,
                EM_SETOPTIONS,
                CType(ECOOP_AND, IntPtr),
                CType((Not ECO_AUTOWORDSELECTION), IntPtr)
            )
            
            ' 註冊鍵盤事件處理
            Me.KeyPreview = True
            AddHandler Me.KeyDown, AddressOf MDIForm_KeyDown
            
            ' 註冊文字編輯事件
            AddHandler RichText.KeyPress, AddressOf RichText_KeyPress
            AddHandler RichText.TextChanged, AddressOf RichText_TextChanged
            AddHandler RichText.KeyDown, AddressOf RichText_KeyDown
        End Sub
        
        ' 處理鍵盤快捷鍵
        Private Sub MDIForm_KeyDown(sender As Object, e As KeyEventArgs)
            If e.Shift AndAlso e.KeyCode = Keys.F5 Then
                ReturnToLastEditedPosition()
                e.Handled = True
            End If
        End Sub
        
        ' 回到最後編輯位置
        Public Sub ReturnToLastEditedPosition()
            If LastEditedPosition >= 0 AndAlso LastEditedPosition < RichText.Text.Length Then
                RichText.SelectionStart = LastEditedPosition
                RichText.SelectionLength = 0
                RichText.ScrollToCaret()
                RichText.Focus()
            End If
        End Sub
        
        ' 更新最後編輯位置
        Private Sub UpdateLastEditedPosition()
            LastEditedPosition = RichText.SelectionStart
        End Sub
        
        ' 處理按鍵輸入事件 - 更新最後編輯位置
        Private Sub RichText_KeyPress(sender As Object, e As KeyPressEventArgs)
            ' 只更新可列印字元或退格鍵的編輯位置
            If Char.IsLetterOrDigit(e.KeyChar) OrElse Char.IsPunctuation(e.KeyChar) OrElse 
                Char.IsSymbol(e.KeyChar) OrElse Char.IsWhiteSpace(e.KeyChar) OrElse 
                e.KeyChar = Microsoft.VisualBasic.ControlChars.Back OrElse e.KeyChar = Microsoft.VisualBasic.ControlChars.Cr OrElse e.KeyChar = Microsoft.VisualBasic.ControlChars.Lf Then
                UpdateLastEditedPosition()
            End If
        End Sub
        
        ' 處理按鍵按下事件 - 處理刪除鍵等
        Private Sub RichText_KeyDown(sender As Object, e As KeyEventArgs)
            ' 處理會修改文字的按鍵
            If e.KeyCode = Keys.Delete OrElse e.KeyCode = Keys.Back Then
                UpdateLastEditedPosition()
            End If
        End Sub
        
        Public Sub RichTextUndo()
            RichText.Undo()
            UpdateLastEditedPosition() ' 復原操作會修改文字
        End Sub
        
        Public Sub RichTextRedo()
            RichText.Redo()
            UpdateLastEditedPosition() ' 重做操作會修改文字
        End Sub

        Private Sub RichText_TextChanged(sender As Object, e As EventArgs)
            IsTextChanged = True
            UpdateLastEditedPosition() ' 更新最後編輯位置
            ChangeTitle()
        End Sub

        Private Sub MDIForm_FormClosing(sender As Object, e As FormClosingEventArgs)
            ' 先判斷檔案有沒有修改
            If Not FileClose() Then
                e.Cancel = True
            End If
        End Sub

        Private Function FileClose() As Boolean
            ' 先判斷檔案有沒有修改
            If IsTextChanged Then
                ' 詢問是否存檔
                Dim result As DialogResult = MessageBox.Show("是否儲存檔案？", "CBEditor", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                If result = DialogResult.No Then
                    ' 不存檔
                    RemoveBackupFile()
                    SetFileLastPos(FileName, -1)
                ElseIf result = DialogResult.Cancel Then
                    ' 不關閉
                    Return False
                ElseIf result = DialogResult.Yes Then
                    ' 要存檔
                    If Not SaveFile() Then
                        Return False
                    End If
                    SetFileLastPos(FileName, RichText.SelectionStart)
                End If
            Else
                SetFileLastPos(FileName, RichText.SelectionStart)
            End If

            Return True
        End Function


        Public Sub SetFileLastPos(sFile As String, iPos As Integer)
            If sFile = "" Then
                Return
            End If

            Dim index As Integer = Setting.OpenFileName.FindIndex(Function(x) x = sFile)
            If index <> -1 Then
                If iPos = -1 Then
                    iPos = Setting.OpenFilePos(index)
                End If
                Setting.OpenFileName.RemoveAt(index)
                Setting.OpenFilePos.RemoveAt(index)
            Else
                If iPos = -1 Then
                    iPos = 0
                End If
            End If

            Setting.OpenFileName.Insert(0, sFile)
            Setting.OpenFilePos.Insert(0, iPos)
        End Sub


        Public Function SaveFile() As Boolean
            ' 先判斷檔案有沒有修改
            If IsTextChanged Then
                If FileName <> "" Then
                    SaveFileUtf8(FileName)
                Else
                    If saveFileDialog.ShowDialog() = DialogResult.OK Then
                        FileName = saveFileDialog.FileName
                        SaveFileUtf8(FileName)
                    Else
                        Return False
                    End If
                End If
            End If
            Return True
        End Function

        Public Function SaveAsFile() As Boolean
            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                ' 若有舊的備份也要刪掉
                RemoveBackupFile()
                FileName = saveFileDialog.FileName
                SaveFileUtf8(FileName)
            Else
                Return False
            End If
            Return True
        End Function

        Private Sub SaveFileUtf8(filename As String)
            Dim sw As StreamWriter = New StreamWriter(filename, False, Encoding.UTF8)
            sw.Write(RichText.Text)
            sw.Close()
            IsTextChanged = False
            ChangeTitle()
            RemoveBackupFile()
        End Sub

        Private Sub OpenFileUtf8(filename As String)
            Dim sr As StreamReader = New StreamReader(filename, Encoding.UTF8)
            RichText.Text = sr.ReadToEnd()
            sr.Close()
            IsTextChanged = False
            ChangeTitle()
            
            ' 初始化最後編輯位置為文件開頭
            LastEditedPosition = 0
        End Sub

        ' 開啟檔案
        Public Sub OpenFile()
            If FileClose() Then
                Dim resutlt As DialogResult = openFileDialog.ShowDialog()
                If resutlt = DialogResult.OK Then
                    timerBackup.Enabled = False
                    FileName = openFileDialog.FileName
                    OpenFileUtf8(FileName)
                    If FindBackupFile() Then
                        ' 發現有備份的檔案
                        MessageBox.Show("發現此檔案有備份檔 " + BackupFileName + "。如果備份檔較新，可將備份檔案取代本檔。按下確定後會自動關閉本程式。")
                        mainForm.Close()
                    End If
                    If Setting.AutoBackup Then
                        timerBackup.Enabled = True
                    End If
                    ' 檢查是否有記錄最後結束位置
                    If Setting.RememberLastPos Then
                        Dim iPos As Integer = GetFileLastPos(FileName)    ' 取得檔案最後位置
                        RichText.SelectionStart = iPos
                        LastEditedPosition = iPos ' 設定最後編輯位置
                    End If
                End If
            End If
        End Sub

        ' 取得檔案最後位置
        Public Function GetFileLastPos(file As String) As Integer
            Dim index As Integer = Setting.OpenFileName.FindIndex(Function(x) x = file)
            If index <> -1 Then
                Dim iPos As Integer = Setting.OpenFilePos(index)
                Return iPos
            End If
            Return 0
        End Function

        Public Function FindBackupFile() As Boolean
            SetBackupFileName()
            If File.Exists(BackupFileName) Then
                Return True
            End If
            Return False
        End Function

        Public Sub OpenNewFile()
            If FileClose() Then
                RichText.Clear()
                IsTextChanged = False
                FileName = ""
                LastEditedPosition = 0 ' 重置最後編輯位置
                ChangeTitle()
            End If
        End Sub

        Public Sub ChangeTitle()
            Dim title As String = ""
            If FileName = "" Then
                title = "未命名"
            Else
                title = FileName
            End If

            If IsTextChanged Then
                title += " *"
            End If

            Text = title
        End Sub

        Public Sub ChangeSetting()
            RichText.ForeColor = Setting.ForeColor
            RichText.BackColor = Setting.BackColor
            If RichText.Font IsNot Setting.Font Then
                RichText.Font = Setting.Font
            End If
            timerBackup.Interval = Setting.BackupTime * 60000
        End Sub

        Private Sub RichText_MouseDown(sender As Object, e As MouseEventArgs)
            If e.Button = MouseButtons.Left Then
                'RichText.SelectedText = mainForm.sContinueSign + RichText.SelectedText
            End If
        End Sub

        Private Sub RichText_MouseUp(sender As Object, e As MouseEventArgs)
            If (ModifierKeys And Keys.Control) = Keys.Control Then
            'If ModifierKeys = Keys.Control Then
                Return
            End If

            If e.Button = MouseButtons.Left AndAlso mainForm.sContinueSign <> "" Then

                Dim sStart As String = mainForm.sContinueSign
                Dim sEnd As String = ""

                Dim iPos As Integer = sStart.IndexOf(" ... ")
                If iPos >= 0 Then
                    sEnd = sStart.Substring(iPos + 5)
                    sStart = sStart.Substring(0, iPos)
                End If

                ' 如果有按下 alt , 則是用取代模式, 所選的文字都被取代.
                ' 如果沒有選, 則是第一個字被取代
                If ((ModifierKeys And Keys.Alt) = Keys.Alt) Then ' Or (sStart = "del" And sEnd = "") Then
                    If RichText.SelectionLength = 0 Then
                        RichText.SelectionLength = 1
                        RichText.SelectedText = ""
                    End If
                End If

                If sStart = "del" AndAlso sEnd = "" Then
                    sStart = ""
                End If

                RichText.SelectedText = sStart + RichText.SelectedText + sEnd
                UpdateLastEditedPosition() ' 滑鼠操作修改文字
            End If
        End Sub

        Public Sub RichTextCut()
            RichText.Cut()
            UpdateLastEditedPosition() ' 剪下操作會修改文字
        End Sub

        Public Sub RichTextCopy()
            RichText.Copy()
            ' 複製不會修改文字，所以不需要更新最後編輯位置
        End Sub

        Public Sub RichTextPaste()
            RichText.Paste()
            UpdateLastEditedPosition() ' 貼上操作會修改文字
        End Sub

        Public Sub RichTextSelectAll()
            RichText.SelectAll()
        End Sub

        Private Sub 全選ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            RichText.SelectAll()
        End Sub

        Private Sub 剪下ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            RichText.Cut()
            UpdateLastEditedPosition() ' 剪下操作會修改文字
        End Sub

        Private Sub 複製ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            RichText.Copy()
            ' 複製不會修改文字，所以不需要更新最後編輯位置
        End Sub

        Private Sub 貼上ToolStripMenuItem_Click(sender As Object, e As EventArgs)
            RichText.Paste()
            UpdateLastEditedPosition() ' 貼上操作會修改文字
        End Sub

        Private Sub RichText_SelectionChanged(sender As Object, e As EventArgs)
            ' 游標保持在倒數第三行
            If Not Setting.CursorKeepLast3Line Then
                Return
            End If

            ' 第一行座標
            Dim p1 As Point = RichText.GetPositionFromCharIndex(0)
            Dim index As Integer = RichText.GetFirstCharIndexFromLine(1)
            Dim p2 As Point = RichText.GetPositionFromCharIndex(index)
            Dim lineHeight As Integer = p2.Y - p1.Y       ' 行高
            If lineHeight < 0 Then Return

            Dim currentIndex As Integer = RichText.GetFirstCharIndexOfCurrentLine()
            Dim currentPos As Point = RichText.GetPositionFromCharIndex(currentIndex)

            Dim buttomY As Integer = currentPos.Y + lineHeight * 3
            Dim diffY As Integer = RichText.Height - buttomY - 6

            Dim newP As Point = New Point(0, 0)

            SendMessage(RichText.Handle, EM_GETSCROLLPOS, 0, newP)
            If diffY < 0 Then
                newP.Y -= diffY
                SendMessage(RichText.Handle, EM_SETSCROLLPOS, 0, newP)
            End If
        End Sub

        ' 自動備份
        Private Sub timerBackup_Tick(sender As Object, e As EventArgs)
            If Setting.AutoBackup = False OrElse IsTextChanged = False Then
                Return
            End If
            SetBackupFileName()
            If BackupFileName = "" Then
                Return
            End If

            Dim sw As StreamWriter = New StreamWriter(BackupFileName, False, Encoding.UTF8)
            sw.Write(RichText.Text)
            sw.Close()
        End Sub

        Private Sub SetBackupFileName()
            If FileName <> "" Then
                BackupFileName = FileName + ".~cbe_backup"
            End If
        End Sub

        Private Sub RemoveBackupFile()
            SetBackupFileName()
            If BackupFileName <> "" Then
                File.Delete(BackupFileName)
            End If
        End Sub
    End Class
End Namespace