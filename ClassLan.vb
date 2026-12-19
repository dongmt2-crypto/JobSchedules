Imports System
Imports System.Windows.Forms
Imports System.Xml
Imports Microsoft.VisualBasic
Imports System.Collections

Public Class ClassLan
    Public oLan As Collection
    Public frm As Form
    Public mainMenu As MainMenu
    Public ma_frm As String

    Public Sub New(ByVal _frm As Form, ByVal _ma_frm As String)
        Me.frm = _frm
        Me.ma_frm = _ma_frm
        oLan = New Collection
        LoadLanguage()
    End Sub

    Public Sub New(ByVal _frm As Form, ByVal _ma_frm As String, ByVal _mainMenu As mainMenu)
        Me.frm = _frm
        Me.ma_frm = _ma_frm
        Me.mainMenu = _mainMenu
        oLan = New Collection
        LoadLanguage()
        LoadMenuLan()
    End Sub

    Private Sub LoadLanguage()
        Dim doc As New XmlDocument
        Dim xmlLanguage As String = Application.StartupPath + "\database\message.xml"
        doc.Load(xmlLanguage)
        Dim oNode As XmlNode = doc.DocumentElement
        Dim oNodeList As XmlNodeList = oNode.SelectNodes("dsname")
        For i As Integer = 0 To oNodeList.Count - 1
            If (oNodeList.Item(i).ChildNodes(0).InnerText = ma_frm) Then
                oLan.Add(oNodeList.Item(i).ChildNodes(2).InnerText.Replace("!", "&"), oNodeList.Item(i).ChildNodes(1).InnerText)
            End If
        Next
        Me.ControlCaption()
    End Sub

    Public Sub ControlCaption()
        For Each iControl As Control In frm.Controls
            If Microsoft.VisualBasic.Left(iControl.Tag, 1) = "L" Then
                iControl.Text = oLan(Mid(iControl.Tag, 2, 3))
            End If
        Next
        If (frm.Tag = Nothing) Then Return
        frm.Text = oLan(frm.Tag.ToString().Substring(1, frm.Tag.ToString().Length - 1).ToString())
    End Sub

    Public Sub ControlCaption(ByVal ct As Control)
        For Each iControl As Control In ct.Controls
            If Microsoft.VisualBasic.Left(iControl.Tag, 1) = "L" Then
                iControl.Text = oLan(Mid(iControl.Tag, 2, 3))
            End If
        Next
        If (ct.Tag = Nothing) Then Return
        ct.Text = oLan(ct.Tag.ToString().Substring(1, ct.Tag.ToString().Length - 1))
    End Sub

    Private Sub LoadMenuLan()
        For Each mi As MenuItem In Me.mainMenu.MenuItems
            MyMenuLan(mi)
        Next
    End Sub

    Private Sub MyMenuLan(ByVal mi As MenuItem)
        If mi.Tag <> "" Then
            Try
                mi.Text = oLan(mi.Tag)
            Catch ex As Exception
                ' Keep the designer text when message.xml does not define the tag.
            End Try
            For Each mi2 As MenuItem In mi.MenuItems
                MyMenuLan(mi2)
            Next
        End If
    End Sub
End Class

