Imports System.Threading
Imports System.IO
Imports Microsoft.VisualBasic
Imports System.Threading.Thread
Imports System.Runtime.InteropServices

Public Class Form1
    '
    ' Usage : Call FlashFrame(Me.hwnd, True)
    '
    <DllImport("user32.dll", EntryPoint:="FlashWindow")> _
   Public Shared Function FlashWindow(ByVal hwnd As Integer, ByVal bInvert As Integer) As Integer
    End Function


    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Me.lblMessage.Text = ""
        Me.TopMost = True
        Me.Activate()
        Dim returnValue As String()
        returnValue = Environment.GetCommandLineArgs()
        If returnValue.Length > 1 Then
            For id As Integer = 1 To returnValue.Length - 1
                Me.lblMessage.Text = Me.lblMessage.Text & " " & returnValue(id)
            Next
        End If
  
    End Sub

    Private Sub Form1_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles MyBase.KeyPress
        If Asc(e.KeyChar) = 27 Then
            Me.Close()
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        FlashWindow(Me.Handle, 1)
    End Sub
End Class
