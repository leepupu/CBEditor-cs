Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms

Namespace CBEditor
    Public Partial Class ReplaceForm
        Inherits Form

        Public mainForm As MainForm

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub ReplaceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' 如果主視窗有選取的文字，則預設填入搜尋框
            If mainForm IsNot Nothing AndAlso mainForm.childForm IsNot Nothing Then
                Dim selectedText As String = mainForm.childForm.RichText.SelectedText
                If Not String.IsNullOrEmpty(selectedText) AndAlso Not selectedText.Contains(Microsoft.VisualBasic.Constants.vbLf) Then
                    tbFindText.Text = selectedText
                End If
            End If
            tbFindText.Focus()
        End Sub

        Private Sub btnFindNext_Click(sender As Object, e As EventArgs) Handles btnFindNext.Click
            FindNext()
        End Sub

        Private Sub btnReplace_Click(sender As Object, e As EventArgs) Handles btnReplace.Click
            Replace()
        End Sub

        Private Sub btnReplaceAll_Click(sender As Object, e As EventArgs) Handles btnReplaceAll.Click
            ReplaceAll()
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            Me.Close()
        End Sub

        Private Sub FindNext()
            If String.IsNullOrEmpty(tbFindText.Text) Then
                MessageBox.Show("請輸入搜尋字串", "CBEditor")
                tbFindText.Focus()
                Return
            End If

            If mainForm?.childForm?.RichText Is Nothing Then Return

            Dim richText As RichTextBox = mainForm.childForm.RichText
            Dim selectStart As Integer = richText.SelectionStart + richText.SelectedText.Length

            Dim findOptions As RichTextBoxFinds = RichTextBoxFinds.None
            If cbMatchCase.Checked Then
                findOptions = findOptions Or RichTextBoxFinds.MatchCase
            End If
            If cbWholeWord.Checked Then
                findOptions = findOptions Or RichTextBoxFinds.WholeWord
            End If

            Dim iPos As Integer = richText.Find(tbFindText.Text, selectStart, findOptions)

            If iPos = -1 Then
                If selectStart = 0 Then
                    MessageBox.Show("找不到符合的字串", "搜尋結果")
                Else
                    Dim res As DialogResult = MessageBox.Show("找不到符合的字串，要從文件開頭尋找嗎？", "搜尋結果", MessageBoxButtons.YesNo)
                    If res = DialogResult.Yes Then
                        richText.SelectionStart = 0
                        richText.SelectionLength = 0
                        FindNext()
                    End If
                End If
            Else
                richText.Focus()
            End If
        End Sub

        Private Sub Replace()
            If String.IsNullOrEmpty(tbFindText.Text) Then
                MessageBox.Show("請輸入搜尋字串", "CBEditor")
                tbFindText.Focus()
                Return
            End If

            If mainForm?.childForm?.RichText Is Nothing Then Return

            Dim richText As RichTextBox = mainForm.childForm.RichText

            ' 如果目前選取的文字符合搜尋條件，則取代
            If IsCurrentSelectionMatch() Then
                richText.SelectedText = tbReplaceText.Text
            End If

            ' 尋找下一個
            FindNext()
        End Sub

        Private Sub ReplaceAll()
            If String.IsNullOrEmpty(tbFindText.Text) Then
                MessageBox.Show("請輸入搜尋字串", "CBEditor")
                tbFindText.Focus()
                Return
            End If

            If mainForm?.childForm?.RichText Is Nothing Then Return

            Dim richText As RichTextBox = mainForm.childForm.RichText
            Dim replaceCount As Integer = 0
            Dim startPos As Integer = 0

            Dim findOptions As RichTextBoxFinds = RichTextBoxFinds.None
            If cbMatchCase.Checked Then
                findOptions = findOptions Or RichTextBoxFinds.MatchCase
            End If
            If cbWholeWord.Checked Then
                findOptions = findOptions Or RichTextBoxFinds.WholeWord
            End If

            richText.SelectionStart = 0
            richText.SelectionLength = 0

            While True
                Dim iPos As Integer = richText.Find(tbFindText.Text, startPos, findOptions)
                If iPos = -1 Then Exit While

                richText.SelectionStart = iPos
                richText.SelectionLength = tbFindText.Text.Length
                richText.SelectedText = tbReplaceText.Text
                
                startPos = iPos + tbReplaceText.Text.Length
                replaceCount += 1
            End While

            MessageBox.Show($"已取代 {replaceCount} 個項目", "取代完成")
        End Sub

        Private Function IsCurrentSelectionMatch() As Boolean
            If mainForm?.childForm?.RichText Is Nothing Then Return False

            Dim richText As RichTextBox = mainForm.childForm.RichText
            Dim selectedText As String = richText.SelectedText

            If String.IsNullOrEmpty(selectedText) Then Return False

            Dim findText As String = tbFindText.Text

            If cbMatchCase.Checked Then
                Return selectedText = findText
            Else
                Return String.Equals(selectedText, findText, StringComparison.OrdinalIgnoreCase)
            End If
        End Function

        Private Sub tbFindText_KeyDown(sender As Object, e As KeyEventArgs) Handles tbFindText.KeyDown
            If e.KeyCode = Keys.Enter Then
                FindNext()
            End If
        End Sub

        Private Sub tbReplaceText_KeyDown(sender As Object, e As KeyEventArgs) Handles tbReplaceText.KeyDown
            If e.KeyCode = Keys.Enter Then
                FindNext()
            End If
        End Sub
    End Class
End Namespace