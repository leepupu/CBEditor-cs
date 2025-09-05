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
    Public Partial Class OptionForm
        Inherits Form

        Public mainForm As MainForm

        Public Sub New()
            InitializeComponent()
        End Sub

        Public Sub LoadFromSetting()
            ' 持續性按鈕是左鍵嗎？
            'rbMouseLeft.Checked = Setting.ContinueButtonIsLeft
            rbMouseRight.Checked = Not rbMouseLeft.Checked

            ' 按鈕文字的大小
            tbButtonFontSize.Value = Setting.ButtonFontSize

            ' 游標保持在倒數第三行
            cbCursorKeepLast3Line.Checked = Setting.CursorKeepLast3Line

            ' 自動備份
            cbAutoBackup.Checked = Setting.AutoBackup

            ' 備份時間
            tbBackupTime.Value = Setting.BackupTime

            ' 記憶檔案最後開啟位置
            cbRememberLastPos.Checked = Setting.RememberLastPos

            btSetForeColor.BackColor = Setting.ForeColor
            btSetBackColor.BackColor = Setting.BackColor
            fontDialog.Font = Setting.Font

            cbLeftSingle.Checked = Setting.LeftIsSingle
            cbRightSingle.Checked = Setting.RightIsSingle
            cbDownSingle.Checked = Setting.DownIsSingle

            lbDownList.Items.Clear()
            For Each item In Setting.DownList
                lbDownList.Items.Add(item)
            Next

            lbLeftList.Items.Clear()
            For Each item In Setting.LeftList
                lbLeftList.Items.Add(item)
            Next

            lbRightList.Items.Clear()
            For Each item In Setting.RightList
                lbRightList.Items.Add(item)
            Next
        End Sub

        Private Sub SaveToSetting()
            ' 持續性按鈕是左鍵嗎？
            'Setting.ContinueButtonIsLeft = rbMouseLeft.Checked

            ' 按鈕文字的大小
            Setting.ButtonFontSize = CInt(tbButtonFontSize.Value)

            ' 游標保持在倒數第三行
            Setting.CursorKeepLast3Line = cbCursorKeepLast3Line.Checked

            ' 自動備份
            Setting.AutoBackup = cbAutoBackup.Checked
            ' 備份時間
            Setting.BackupTime = CInt(tbBackupTime.Value)
            ' 記憶檔案最後開啟位置
            Setting.RememberLastPos = cbRememberLastPos.Checked

            Setting.ForeColor = btSetForeColor.BackColor
            Setting.BackColor = btSetBackColor.BackColor
            Setting.Font = fontDialog.Font

            ' 儲存左方（連續）標點
            Setting.LeftList.Clear()
            For Each item In lbLeftList.Items
                Setting.LeftList.Add(item.ToString())
            Next
            ' 儲存下方（單次）標點
            Setting.DownList.Clear()
            For Each item In lbDownList.Items
                Setting.DownList.Add(item.ToString())
            Next
            ' 儲存右方（連續）標點
            Setting.RightList.Clear()
            For Each item In lbRightList.Items
                Setting.RightList.Add(item.ToString())
            Next

            Setting.LeftIsSingle = cbLeftSingle.Checked
            Setting.RightIsSingle = cbRightSingle.Checked
            Setting.DownIsSingle = cbDownSingle.Checked

            Setting.SaveToFile()
        End Sub

        Private Sub btOK_Click(sender As Object, e As EventArgs) Handles btOK.Click
            SaveToSetting()
            Close()
        End Sub

        Private Sub btSetFont_Click(sender As Object, e As EventArgs) Handles btSetFont.Click
            fontDialog.ShowDialog()
        End Sub

        Private Sub btSetForeColor_Click(sender As Object, e As EventArgs) Handles btSetForeColor.Click
            colorDialog.Color = btSetForeColor.BackColor
            Dim result As DialogResult = colorDialog.ShowDialog()
            If result = DialogResult.OK Then
                btSetForeColor.BackColor = colorDialog.Color
            End If
        End Sub

        Private Sub btSetBackColor_Click(sender As Object, e As EventArgs) Handles btSetBackColor.Click
            colorDialog.Color = btSetBackColor.BackColor
            Dim result As DialogResult = colorDialog.ShowDialog()
            If result = DialogResult.OK Then
                btSetBackColor.BackColor = colorDialog.Color
            End If
        End Sub

        ' 左方 panel 標點新增一筆

        Private Sub btLeftAdd_Click(sender As Object, e As EventArgs) Handles btLeftAdd.Click
            If tbLeftStart.Text <> "" Then
                Dim s As String = tbLeftStart.Text
                If tbLeftEnd.Text <> "" Then
                    s += " ... " + tbLeftEnd.Text
                End If
                lbLeftList.Items.Add(s)
            End If
        End Sub

        ' 單次標點新增一筆
        Private Sub btDownAdd_Click(sender As Object, e As EventArgs) Handles btSingleAdd.Click
            If tbDownStart.Text <> "" Then
                Dim s As String = tbDownStart.Text
                If tbDownEnd.Text <> "" Then
                    s += " ... " + tbDownEnd.Text
                End If
                lbDownList.Items.Add(s)
            End If
        End Sub

        ' 連續標點新增一筆

        Private Sub btRightAdd_Click(sender As Object, e As EventArgs) Handles btContinueAdd.Click
            If tbRightStart.Text <> "" Then
                Dim s As String = tbRightStart.Text
                If tbRightEnd.Text <> "" Then
                    s += " ... " + tbRightEnd.Text
                End If
                lbRightList.Items.Add(s)
            End If
        End Sub


        ' 刪除一筆

        Private Sub btLeftDel_Click(sender As Object, e As EventArgs) Handles btLeftDel.Click
            Dim index As Integer = lbLeftList.SelectedIndex
            If index <> -1 Then
                lbLeftList.Items.RemoveAt(index)
                If lbLeftList.Items.Count > 0 Then
                    If index < lbLeftList.Items.Count Then
                        lbLeftList.SelectedIndex = index
                    Else
                        lbLeftList.SelectedIndex = index - 1
                    End If
                End If
            End If
        End Sub

        Private Sub btDownDel_Click(sender As Object, e As EventArgs) Handles btSingleDel.Click
            Dim index As Integer = lbDownList.SelectedIndex
            If index <> -1 Then
                lbDownList.Items.RemoveAt(index)
                If lbDownList.Items.Count > 0 Then
                    If index < lbDownList.Items.Count Then
                        lbDownList.SelectedIndex = index
                    Else
                        lbDownList.SelectedIndex = index - 1
                    End If
                End If
            End If
        End Sub

        Private Sub btRightDel_Click(sender As Object, e As EventArgs) Handles btContinueDel.Click
            Dim index As Integer = lbRightList.SelectedIndex
            If index <> -1 Then
                lbRightList.Items.RemoveAt(index)
                If lbRightList.Items.Count > 0 Then
                    If index < lbRightList.Items.Count Then
                        lbRightList.SelectedIndex = index
                    Else
                        lbRightList.SelectedIndex = index - 1
                    End If
                End If
            End If
        End Sub

        ' 上移一筆


        Private Sub btLeftUp_Click(sender As Object, e As EventArgs) Handles btLeftUp.Click
            Dim index As Integer = lbLeftList.SelectedIndex
            If index > 0 Then
                Dim item = lbLeftList.Items(index)
                lbLeftList.Items(index) = lbLeftList.Items(index - 1)
                lbLeftList.Items(index - 1) = item
                lbLeftList.SelectedIndex = index - 1
            End If
        End Sub

        Private Sub btDownUp_Click(sender As Object, e As EventArgs) Handles btSingleUp.Click
            Dim index As Integer = lbDownList.SelectedIndex
            If index > 0 Then
                Dim item = lbDownList.Items(index)
                lbDownList.Items(index) = lbDownList.Items(index - 1)
                lbDownList.Items(index - 1) = item
                lbDownList.SelectedIndex = index - 1
            End If
        End Sub

        Private Sub btRightUp_Click(sender As Object, e As EventArgs) Handles btContinueUp.Click
            Dim index As Integer = lbRightList.SelectedIndex
            If index > 0 Then
                Dim item = lbRightList.Items(index)
                lbRightList.Items(index) = lbRightList.Items(index - 1)
                lbRightList.Items(index - 1) = item
                lbRightList.SelectedIndex = index - 1
            End If

        End Sub

        ' 下移一筆

        Private Sub btLeftDown_Click(sender As Object, e As EventArgs) Handles btLeftDown.Click
            Dim index As Integer = lbLeftList.SelectedIndex
            If index <> -1 AndAlso index <> lbLeftList.Items.Count - 1 Then
                Dim item = lbLeftList.Items(index)
                lbLeftList.Items(index) = lbLeftList.Items(index + 1)
                lbLeftList.Items(index + 1) = item
                lbLeftList.SelectedIndex = index + 1
            End If
        End Sub

        Private Sub btDownDown_Click(sender As Object, e As EventArgs) Handles btSingleDown.Click
            Dim index As Integer = lbDownList.SelectedIndex
            If index <> -1 AndAlso index <> lbDownList.Items.Count - 1 Then
                Dim item = lbDownList.Items(index)
                lbDownList.Items(index) = lbDownList.Items(index + 1)
                lbDownList.Items(index + 1) = item
                lbDownList.SelectedIndex = index + 1
            End If
        End Sub

        Private Sub btRightDown_Click(sender As Object, e As EventArgs) Handles btContinueDown.Click
            Dim index As Integer = lbRightList.SelectedIndex
            If index <> -1 AndAlso index <> lbRightList.Items.Count - 1 Then
                Dim item = lbRightList.Items(index)
                lbRightList.Items(index) = lbRightList.Items(index + 1)
                lbRightList.Items(index + 1) = item
                lbRightList.SelectedIndex = index + 1
            End If
        End Sub

        ' 移到其它 Panel
        ' 左方 panel 移到下方 Panel
        Private Sub btLeft2Down_Click(sender As Object, e As EventArgs) Handles btLeft2Down.Click
            Dim index As Integer = lbLeftList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbLeftList.Items(index).ToString()
                lbDownList.Items.Add(s)
                btLeftDel_Click(sender, e)
            End If
        End Sub

        ' 右方 panel 移到下方 Panel
        Private Sub btRight2Down_Click(sender As Object, e As EventArgs) Handles btRight2Down.Click
            Dim index As Integer = lbRightList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbRightList.Items(index).ToString()
                lbDownList.Items.Add(s)
                btRightDel_Click(sender, e)
            End If
        End Sub

        ' 下方 panel 移到左方 Panel
        Private Sub btDown2Left_Click(sender As Object, e As EventArgs) Handles btDown2Left.Click
            Dim index As Integer = lbDownList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbDownList.Items(index).ToString()
                lbLeftList.Items.Add(s)
                btDownDel_Click(sender, e)
            End If
        End Sub

        ' 下方 panel 移到右方 Panel
        Private Sub btDown2Right_Click(sender As Object, e As EventArgs) Handles btDown2Right.Click
            Dim index As Integer = lbDownList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbDownList.Items(index).ToString()
                lbRightList.Items.Add(s)
                btDownDel_Click(sender, e)
            End If
        End Sub

        ' 左方 panel 移到右方 Panel
        Private Sub btLeft2Right_Click(sender As Object, e As EventArgs) Handles btLeft2Right.Click
            Dim index As Integer = lbLeftList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbLeftList.Items(index).ToString()
                lbRightList.Items.Add(s)
                btLeftDel_Click(sender, e)
            End If
        End Sub

        ' 右方 panel 移到左方 Panel
        Private Sub btRight2Left_Click(sender As Object, e As EventArgs) Handles btRight2Left.Click
            Dim index As Integer = lbRightList.SelectedIndex
            If index <> -1 Then
                Dim s As String = lbRightList.Items(index).ToString()
                lbLeftList.Items.Add(s)
                btRightDel_Click(sender, e)
            End If
        End Sub
    End Class
End Namespace