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
    Public Partial Class HelpForm
        Inherits Form

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub btOK_Click(sender As Object, e As EventArgs)
            Close()
        End Sub

    End Class
End Namespace