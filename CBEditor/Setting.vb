Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks

Namespace CBEditor
    Public Module Setting
        ' 主視窗畫面
        Public MainFormLeft As Integer
        Public MainFormTop As Integer
        Public MainFormWidht As Integer
        Public MainFormHeight As Integer
        Public MainDownPanelHeight As Integer
        Public MainRightPanelWidth As Integer
        Public MainLeftPanelWidth As Integer

        ' 持續性按鈕是左鍵或右鍵
        'Public ContinueButtonIsLeft As Boolean    ' 暫時不用了

        Public ButtonFontSize As Integer = 10          ' 按鈕文字的大小
        Public CursorKeepLast3Line As Boolean = True  ' 游標保持在倒數第三行
        Public AutoBackup As Boolean = True           ' 自動備份
        Public BackupTime As Integer = 5               ' 自動備份時間
        Public RememberLastPos As Boolean = True      ' 記憶檔案最後開啟位置

        Public Font As Font = New Font("", 10)
        Public BackColor As Color = Color.White
        Public ForeColor As Color = Color.Black
        Public LeftList As New List(Of String)()
        Public RightList As New List(Of String)()
        Public DownList As New List(Of String)()

        Public LeftIsSingle As Boolean = False    ' 記錄左方按鈕是連續還是單次
        Public RightIsSingle As Boolean = False   ' 記錄右方按鈕是連續還是單次
        Public DownIsSingle As Boolean = False     ' 記錄下方按鈕是連續還是單次

        Public OpenFileName As New List(Of String)()   ' 曾經開啟過的檔名
        Public OpenFilePos As New List(Of Integer)()          ' 曾經開啟過的檔案最後編輯位置

        Public Sub SaveToFile()
            Dim file As String = System.Windows.Forms.Application.StartupPath + "\CBEditor.ini"
            Dim iniFile As New IniFile(file)

            Dim Section As String = "Option"

            ' 持續性按鈕是左鍵嗎？
            'iniFile.WriteBool(Section, "CountinueButtonIsLeft", ContinueButtonIsLeft)

            ' 按鈕文字的大小
            iniFile.WriteInteger(Section, "ButtonFontSize", ButtonFontSize)

            ' 游標保持在倒數第三行
            iniFile.WriteBool(Section, "CursorKeepLast3Line", CursorKeepLast3Line)

            ' 自動備份
            iniFile.WriteBool(Section, "AutoBackup", AutoBackup)
            ' 備份時間
            iniFile.WriteInteger(Section, "BackupTime", BackupTime)
            ' 記憶檔案最後開啟位置
            iniFile.WriteBool(Section, "RememberLastPos", RememberLastPos)

            ' 前/背景色
            iniFile.WriteInteger(Section, "ForeColor", ForeColor.ToArgb())
            iniFile.WriteInteger(Section, "BackColor", BackColor.ToArgb())

            ' 字型
            iniFile.WriteFloat(Section, "FontSize", Font.Size)
            iniFile.WriteString(Section, "FontName", Font.Name)
            iniFile.WriteBool(Section, "FontBold", Font.Bold)
            iniFile.WriteBool(Section, "FontItalic", Font.Italic)
            iniFile.WriteBool(Section, "FontUnderline", Font.Underline)
            iniFile.WriteBool(Section, "FontStrikeout", Font.Strikeout)

            iniFile.WriteBool(Section, "LeftIsSingle", LeftIsSingle)
            iniFile.WriteBool(Section, "RightIsSingle", RightIsSingle)
            iniFile.WriteBool(Section, "DownIsSingle", DownIsSingle)

            ' 左方（連續）按鈕
            iniFile.WriteInteger(Section, "LeftButtonCount", LeftList.Count)
            For i As Integer = 0 To LeftList.Count - 1
                Dim fieldName As String = "LeftButton" + i.ToString()
                iniFile.WriteString(Section, fieldName, LeftList(i))
            Next
            ' 下方（單次）按鈕
            iniFile.WriteInteger(Section, "SingleButtonCount", DownList.Count)
            For i As Integer = 0 To DownList.Count - 1
                Dim fieldName As String = "SingleButton" + i.ToString()
                iniFile.WriteString(Section, fieldName, DownList(i))
            Next
            ' 右方（連續）按鈕
            iniFile.WriteInteger(Section, "ContinueButtonCount", RightList.Count)
            For i As Integer = 0 To RightList.Count - 1
                Dim fieldName As String = "ContinueButton" + i.ToString()
                iniFile.WriteString(Section, fieldName, RightList(i))
            Next
        End Sub

        Public Sub LastSave()
            Dim file As String = System.Windows.Forms.Application.StartupPath + "\CBEditor.ini"
            Dim iniFile As New IniFile(file)

            Dim Section As String = "Main"

            iniFile.WriteInteger(Section, "MainFormLeft", MainFormLeft)
            iniFile.WriteInteger(Section, "MainFormTop", MainFormTop)
            iniFile.WriteInteger(Section, "MainFormWidth", MainFormWidht)
            iniFile.WriteInteger(Section, "MainFormHeight", MainFormHeight)
            iniFile.WriteInteger(Section, "MainDownPanelHeight", MainDownPanelHeight)
            iniFile.WriteInteger(Section, "MainRightPanelWidth", MainRightPanelWidth)
            iniFile.WriteInteger(Section, "MainLeftPanelWidth", MainLeftPanelWidth)

            Section = "File"

            ' 開啟過的檔案及最後位置
            Dim iOpenFileCount As Integer = OpenFileName.Count
            If iOpenFileCount > 20 Then
                iOpenFileCount = 20
            End If
            iniFile.WriteInteger(Section, "OpenFileCount", iOpenFileCount)
            For i As Integer = 0 To iOpenFileCount - 1
                Dim fieldName As String = "OpenFileName" + i.ToString()
                iniFile.WriteString(Section, fieldName, OpenFileName(i))
            Next
            For i As Integer = 0 To iOpenFileCount - 1
                Dim fieldName As String = "OpenFilePos" + i.ToString()
                iniFile.WriteInteger(Section, fieldName, OpenFilePos(i))
            Next
        End Sub

        Public Sub FirstLoad()
            Dim file As String = System.Windows.Forms.Application.StartupPath + "\CBEditor.ini"
            Dim iniFile As New IniFile(file)

            Dim Section As String = "Main"

            MainFormLeft = iniFile.ReadInteger(Section, "MainFormLeft", -1)
            MainFormTop = iniFile.ReadInteger(Section, "MainFormTop", -1)
            MainFormWidht = iniFile.ReadInteger(Section, "MainFormWidth", 0)
            MainFormHeight = iniFile.ReadInteger(Section, "MainFormHeight", 0)
            MainDownPanelHeight = iniFile.ReadInteger(Section, "MainDownPanelHeight", 0)
            MainRightPanelWidth = iniFile.ReadInteger(Section, "MainRightPanelWidth", 0)
            MainLeftPanelWidth = iniFile.ReadInteger(Section, "MainLeftPanelWidth", 0)

            Section = "File"

            ' 開啟過的檔案及最後位置
            Dim iOpenFileCount As Integer = iniFile.ReadInteger(Section, "OpenFileCount", 0)
            OpenFileName.Clear()
            For i As Integer = 0 To iOpenFileCount - 1
                Dim fieldName As String = "OpenFileName" + i.ToString()
                Dim sItem As String = iniFile.ReadString(Section, fieldName, "")
                OpenFileName.Add(sItem)
            Next
            OpenFilePos.Clear()
            For i As Integer = 0 To iOpenFileCount - 1
                Dim fieldName As String = "OpenFilePos" + i.ToString()
                Dim iItem As Integer = iniFile.ReadInteger(Section, fieldName, 0)
                OpenFilePos.Add(iItem)
            Next
        End Sub

        Public Sub LoadFromFile()
            Dim file As String = System.Windows.Forms.Application.StartupPath + "\CBEditor.ini"
            Dim iniFile As New IniFile(file)

            Dim Section As String = "Option"

            ' 持續性按鈕是左鍵嗎？
            'ContinueButtonIsLeft = iniFile.ReadBool(Section, "CountinueButtonIsLeft", True)

            ' 按鈕文字的大小
            ButtonFontSize = iniFile.ReadInteger(Section, "ButtonFontSize", 10)

            ' 游標保持在倒數第三行
            CursorKeepLast3Line = iniFile.ReadBool(Section, "CursorKeepLast3Line", True)

            ' 自動備份
            AutoBackup = iniFile.ReadBool(Section, "AutoBackup", True)
            ' 備份時間
            BackupTime = iniFile.ReadInteger(Section, "BackupTime", 5)
            ' 記憶檔案最後開啟位置
            RememberLastPos = iniFile.ReadBool(Section, "RememberLastPos", True)

            ' 前/背景色
            Dim iColor As Integer = iniFile.ReadInteger(Section, "ForeColor", Color.Black.ToArgb())
            ForeColor = Color.FromArgb(iColor)
            iColor = iniFile.ReadInteger(Section, "BackColor", Color.White.ToArgb())
            BackColor = Color.FromArgb(iColor)

            ' 字型
            Dim fontSize As Single = iniFile.ReadFloat(Section, "FontSize", 12.0F)
            Dim fontName As String = iniFile.ReadString(Section, "FontName", "微軟正黑體")
            Dim fontBold As Boolean = iniFile.ReadBool(Section, "FontBold", False)

            Dim fontItalic As Boolean = iniFile.ReadBool(Section, "FontItalic", False)
            Dim fontUnderline As Boolean = iniFile.ReadBool(Section, "FontUnderline", False)
            Dim fontStrikeout As Boolean = iniFile.ReadBool(Section, "FontStrikeout", False)

            Dim fontStyle As FontStyle = FontStyle.Regular
            If fontBold Then fontStyle = fontStyle Or FontStyle.Bold
            If fontItalic Then fontStyle = fontStyle Or FontStyle.Italic
            If fontUnderline Then fontStyle = fontStyle Or FontStyle.Underline
            If fontStrikeout Then fontStyle = fontStyle Or FontStyle.Strikeout

            ' 像正黑體有淡色，會無法正常處理，所以要靠 Properties.Settings.Default.Font 來儲存
            Font = New Font(fontName, fontSize, fontStyle)

            LeftIsSingle = iniFile.ReadBool(Section, "LeftIsSingle", LeftIsSingle)
            RightIsSingle = iniFile.ReadBool(Section, "RightIsSingle", RightIsSingle)
            DownIsSingle = iniFile.ReadBool(Section, "DownIsSingle", DownIsSingle)

            ' 下方（單次）按鈕
            Dim singleButtonCount As Integer = iniFile.ReadInteger(Section, "SingleButtonCount", 0)
            DownList.Clear()
            For i As Integer = 0 To singleButtonCount - 1
                Dim fieldName As String = "SingleButton" + i.ToString()
                Dim sItem As String = iniFile.ReadString(Section, fieldName, "")
                DownList.Add(sItem)
            Next
            ' 右方（連續）按鈕
            Dim continueButtonCount As Integer = iniFile.ReadInteger(Section, "ContinueButtonCount", 0)
            RightList.Clear()
            For i As Integer = 0 To continueButtonCount - 1
                Dim fieldName As String = "ContinueButton" + i.ToString()
                Dim sItem As String = iniFile.ReadString(Section, fieldName, "")
                RightList.Add(sItem)
            Next
            ' 左方（連續）按鈕
            Dim leftButtonCount As Integer = iniFile.ReadInteger(Section, "LeftButtonCount", 0)
            LeftList.Clear()
            For i As Integer = 0 To leftButtonCount - 1
                Dim fieldName As String = "LeftButton" + i.ToString()
                Dim sItem As String = iniFile.ReadString(Section, fieldName, "")
                LeftList.Add(sItem)
            Next
        End Sub
    End Module
End Namespace