Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.Runtime.InteropServices
Imports System.IO

Namespace CBEditor
    Public Class IniFile
        Private FileName As String

        ' 這是輸入為 utf8 , 輸出是 ANSI
        ' <DllImport("kernel32", CharSet:=CharSet.Unicode)>
        ' Shared Function WritePrivateProfileString(Section As String, Key As String, Value As String, FilePath As String) As Long
        ' End Function
        ' <DllImport("kernel32", CharSet:=CharSet.Unicode)>
        ' Shared Function GetPrivateProfileString(Section As String, Key As String, [Default] As String, RetVal As StringBuilder, Size As Integer, FilePath As String) As Integer
        ' End Function

        <DllImport("kernel32")>
        Shared Function WritePrivateProfileString(Section As String, Key As String, Value As Byte(), FilePath As String) As Long
        End Function
        
        <DllImport("kernel32")>
        Shared Function GetPrivateProfileString(Section As String, Key As String, [Default] As Byte(), RetVal As Byte(), Size As Integer, FilePath As String) As Integer
        End Function

        Public Sub New(file As String)
            FileName = file
        End Sub

        ' 轉成 utf8
        Private Shared Function u8(s As String) As Byte()
            Return If(s Is Nothing, Nothing, Encoding.GetEncoding("utf-8").GetBytes(s))
        End Function

        Public Function ReadString(Section As String, Key As String, [Default] As String) As String
            ' ANSI 的版本
            'Dim RetVal As New StringBuilder(255)
            'GetPrivateProfileString(Section, Key, [Default], RetVal, 255, FileName)
            'Return RetVal.ToString()

            Dim buffer(1023) As Byte
            Dim count As Integer = GetPrivateProfileString(Section, Key, u8([Default]), buffer, 255, FileName)
            Dim result As String = Encoding.GetEncoding("utf-8").GetString(buffer, 0, count)

            ' 移除換行符號和Tab但保留其他空白字元（包括全形空白）
            Return result.Replace(Microsoft.VisualBasic.Constants.vbCrLf, "").Replace(Microsoft.VisualBasic.Constants.vbCr, "").Replace(Microsoft.VisualBasic.Constants.vbLf, "").Replace(Microsoft.VisualBasic.Constants.vbTab, "")
        End Function

        Public Function ReadInteger(Section As String, Key As String, [Default] As Integer) As Integer
            Dim s As String = ReadString(Section, Key, [Default].ToString())
            Return Convert.ToInt32(s)
        End Function

        Public Function ReadFloat(Section As String, Key As String, [Default] As Single) As Single
            Dim s As String = ReadString(Section, Key, [Default].ToString())
            Return CSng(Convert.ToDouble(s))
        End Function

        Public Function ReadBool(Section As String, Key As String, [Default] As Boolean) As Boolean
            Dim s As String = ReadString(Section, Key, If([Default], "1", "0"))
            Return s = "1"
        End Function

        Public Sub WriteString(Section As String, Key As String, Value As String)
            WritePrivateProfileString(Section, Key, u8(Value), FileName)
        End Sub

        Public Sub WriteInteger(Section As String, Key As String, Value As Integer)
            WritePrivateProfileString(Section, Key, u8(Value.ToString()), FileName)
        End Sub

        Public Sub WriteFloat(Section As String, Key As String, Value As Single)
            WritePrivateProfileString(Section, Key, u8(Value.ToString()), FileName)
        End Sub

        Public Sub WriteBool(Section As String, Key As String, Value As Boolean)
            Dim b As String = If(Value, "1", "0")
            WritePrivateProfileString(Section, Key, u8(b), FileName)
        End Sub

        Public Sub DeleteKey(Section As String, Key As String)
            WriteString(Section, Key, Nothing)
        End Sub

        Public Sub DeleteSection(Section As String)
            WriteString(Section, Nothing, Nothing)
        End Sub

        Public Function KeyExists(Section As String, Key As String) As Boolean
            Return ReadString(Section, Key, "").Length > 0
        End Function
    End Class
End Namespace
