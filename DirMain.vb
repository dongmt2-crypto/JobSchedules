Imports System.Windows.Forms
Imports System.Data.SqlClient


Module DirMain
    Public oLan As New Collection
    Public cAction As String
    Public oDatarowview As Datarowview
    Public oDatarow As Datarow

    Sub main()
        Dim fMain As New frmMain
        fMain.ShowDialog()
        fMain.Dispose()
    End Sub

End Module
