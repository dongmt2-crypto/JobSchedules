Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports System.ServiceProcess
Imports Microsoft.Win32


Public Class frmMain
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents tlbMain As System.Windows.Forms.ToolBar
    Friend WithEvents tbbAdd As System.Windows.Forms.ToolBarButton
    Friend WithEvents tbbEdit As System.Windows.Forms.ToolBarButton
    Friend WithEvents tbbDelete As System.Windows.Forms.ToolBarButton
    Friend WithEvents tbbExit As System.Windows.Forms.ToolBarButton
    Friend WithEvents mitAdd As System.Windows.Forms.MenuItem
    Friend WithEvents mitEdit As System.Windows.Forms.MenuItem
    Friend WithEvents mitDelete As System.Windows.Forms.MenuItem
    Friend WithEvents mitS2 As System.Windows.Forms.MenuItem
    Friend WithEvents tbbS2 As System.Windows.Forms.ToolBarButton
    Friend WithEvents mitClose As System.Windows.Forms.MenuItem
    Friend WithEvents mmnMain As System.Windows.Forms.MainMenu
    Friend WithEvents tbbSave As System.Windows.Forms.ToolBarButton
    Friend WithEvents tbbStop As System.Windows.Forms.ToolBarButton
    Friend WithEvents tbbStart As System.Windows.Forms.ToolBarButton
    Friend WithEvents gridJob As System.Windows.Forms.DataGridView
    Friend WithEvents mitAbout As System.Windows.Forms.MenuItem
    Friend WithEvents mitDongMT As System.Windows.Forms.MenuItem
    Friend WithEvents mitUpdate As System.Windows.Forms.MenuItem
    Friend WithEvents mitMenu As System.Windows.Forms.MenuItem
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMain))
        Me.tlbMain = New System.Windows.Forms.ToolBar
        Me.tbbAdd = New System.Windows.Forms.ToolBarButton
        Me.tbbEdit = New System.Windows.Forms.ToolBarButton
        Me.tbbDelete = New System.Windows.Forms.ToolBarButton
        Me.tbbSave = New System.Windows.Forms.ToolBarButton
        Me.tbbStop = New System.Windows.Forms.ToolBarButton
        Me.tbbStart = New System.Windows.Forms.ToolBarButton
        Me.tbbS2 = New System.Windows.Forms.ToolBarButton
        Me.tbbExit = New System.Windows.Forms.ToolBarButton
        Me.mmnMain = New System.Windows.Forms.MainMenu(Me.components)
        Me.mitMenu = New System.Windows.Forms.MenuItem
        Me.mitAdd = New System.Windows.Forms.MenuItem
        Me.mitEdit = New System.Windows.Forms.MenuItem
        Me.mitDelete = New System.Windows.Forms.MenuItem
        Me.mitS2 = New System.Windows.Forms.MenuItem
        Me.mitClose = New System.Windows.Forms.MenuItem
        Me.mitAbout = New System.Windows.Forms.MenuItem
        Me.mitDongMT = New System.Windows.Forms.MenuItem
        Me.gridJob = New System.Windows.Forms.DataGridView
        Me.mitUpdate = New System.Windows.Forms.MenuItem
        CType(Me.gridJob, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tlbMain
        '
        Me.tlbMain.Appearance = System.Windows.Forms.ToolBarAppearance.Flat
        Me.tlbMain.Buttons.AddRange(New System.Windows.Forms.ToolBarButton() {Me.tbbAdd, Me.tbbEdit, Me.tbbDelete, Me.tbbSave, Me.tbbStop, Me.tbbStart, Me.tbbS2, Me.tbbExit})
        Me.tlbMain.DropDownArrows = True
        Me.tlbMain.Location = New System.Drawing.Point(0, 0)
        Me.tlbMain.Name = "tlbMain"
        Me.tlbMain.ShowToolTips = True
        Me.tlbMain.Size = New System.Drawing.Size(752, 28)
        Me.tlbMain.TabIndex = 9
        '
        'tbbAdd
        '
        Me.tbbAdd.Name = "tbbAdd"
        Me.tbbAdd.Tag = "L001"
        '
        'tbbEdit
        '
        Me.tbbEdit.Name = "tbbEdit"
        Me.tbbEdit.Tag = "L002"
        '
        'tbbDelete
        '
        Me.tbbDelete.Name = "tbbDelete"
        Me.tbbDelete.Tag = "L003"
        '
        'tbbSave
        '
        Me.tbbSave.Name = "tbbSave"
        Me.tbbSave.Tag = "L004"
        '
        'tbbStop
        '
        Me.tbbStop.Name = "tbbStop"
        Me.tbbStop.Tag = "L005"
        Me.tbbStop.ToolTipText = "Stop Service"
        '
        'tbbStart
        '
        Me.tbbStart.Name = "tbbStart"
        Me.tbbStart.Tag = "L006"
        Me.tbbStart.ToolTipText = "Start Service"
        '
        'tbbS2
        '
        Me.tbbS2.Name = "tbbS2"
        Me.tbbS2.Style = System.Windows.Forms.ToolBarButtonStyle.Separator
        Me.tbbS2.Tag = "L007"
        '
        'tbbExit
        '
        Me.tbbExit.Name = "tbbExit"
        Me.tbbExit.Tag = "L008"
        '
        'mmnMain
        '
        Me.mmnMain.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mitMenu, Me.mitAbout})
        '
        'mitMenu
        '
        Me.mitMenu.Index = 0
        Me.mitMenu.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mitAdd, Me.mitEdit, Me.mitDelete, Me.mitS2, Me.mitClose})
        Me.mitMenu.Tag = "mitMenu"
        Me.mitMenu.Text = "mitMenu"
        '
        'mitAdd
        '
        Me.mitAdd.Index = 0
        Me.mitAdd.Tag = "mitAdd"
        Me.mitAdd.Text = "mitAdd"
        '
        'mitEdit
        '
        Me.mitEdit.Index = 1
        Me.mitEdit.Tag = "mitEdit"
        Me.mitEdit.Text = "mitEdit"
        '
        'mitDelete
        '
        Me.mitDelete.Index = 2
        Me.mitDelete.Tag = "mitDelete"
        Me.mitDelete.Text = "mitDelete"
        '
        'mitS2
        '
        Me.mitS2.Index = 3
        Me.mitS2.Tag = "mitS2"
        Me.mitS2.Text = "mitS2"
        '
        'mitClose
        '
        Me.mitClose.Index = 4
        Me.mitClose.Tag = "mitClose"
        Me.mitClose.Text = "mitClose"
        '
        'mitAbout
        '
        Me.mitAbout.Index = 1
        Me.mitAbout.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mitDongMT, Me.mitUpdate})
        Me.mitAbout.Tag = "mitAbout"
        Me.mitAbout.Text = "mitAbout"
        '
        'mitDongMT
        '
        Me.mitDongMT.Index = 0
        Me.mitDongMT.Tag = ""
        Me.mitDongMT.Text = "DongMT  @ 2012"
        '
        'gridJob
        '
        Me.gridJob.AllowUserToAddRows = False
        Me.gridJob.BackgroundColor = System.Drawing.SystemColors.Control
        Me.gridJob.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.gridJob.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridJob.Location = New System.Drawing.Point(0, 28)
        Me.gridJob.Name = "gridJob"
        Me.gridJob.Size = New System.Drawing.Size(752, 364)
        Me.gridJob.TabIndex = 11
        '
        'mitUpdate
        '
        Me.mitUpdate.Index = 1
        Me.mitUpdate.Tag = "mitUpdate"
        Me.mitUpdate.Text = "Update"
        '
        'frmMain
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(752, 392)
        Me.Controls.Add(Me.gridJob)
        Me.Controls.Add(Me.tlbMain)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Menu = Me.mmnMain
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Tag = "L000"
        Me.Text = "Job Scheduldes Interface"
        CType(Me.gridJob, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region
    Public dsJobs As New DataSet
    Public dvJobs As New DataView
    Private clsLan As ClassLan
    Private key As RegistryKey

    Private Sub frmMain_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadProcessItems()
        LoadData()
        key = Registry.CurrentUser.OpenSubKey("software\microsoft\windows\currentversion\run", True)
        key.SetValue("EngineURL", Application.StartupPath + "\MyJobSchedulesEngine.exe")

    End Sub

    Private Sub LoadData()
        Try
            dsJobs.ReadXml(Application.StartupPath + "\database\data.xml")
        Catch ex As Exception
            dsJobs = CreateDataset()
        End Try

        If (dsJobs.Tables.Count = 0) Then
            dsJobs = CreateDataset()
        End If

        dvJobs = dsJobs.Tables(0).DefaultView
        dvJobs.AllowNew = False
        gridJob.ReadOnly = True

        Dim cFields As String = clsLan.oLan("009")
        Dim cHeaders As String = clsLan.oLan("010")
        Dim cFormat As String = clsLan.oLan("011")
        Dim cWidth As String = clsLan.oLan("012")
        Me.gridJob.Columns.Clear()

        '"New grid
        For i As Integer = 0 To cHeaders.Split(",").Length - 1
            Dim col As New System.Windows.Forms.DataGridViewTextBoxColumn
            col.DataPropertyName = cFields.Split(",")(i).Trim
            col.HeaderText = cHeaders.Split(",")(i).Trim
            col.Name = cFields.Split(",")(i).Trim
            col.Width = cWidth.Split(",")(i).Trim
            Me.gridJob.Columns.Add(col)
        Next

        Me.gridJob.AutoGenerateColumns = False
        Me.gridJob.DataSource = dsJobs
        Me.gridJob.DataMember = dsJobs.Tables(0).TableName

    End Sub

    Private Function CreateDataset() As DataSet
        Dim ds As New DataSet
        Dim dt As New DataTable
        Dim strnames As String = clsLan.oLan("013")
        Dim Columns() As String = strnames.ToString().Split(",")

        For Each colname As String In Columns
            Dim col As New DataColumn(colname.Trim(), GetType(System.String))
            dt.Columns.Add(col)
        Next

        ds.Tables.Add(dt)
        Return ds
    End Function

    Private Sub LoadProcessItems()
        clsLan = New ClassLan(Me, "frmMain", Me.mmnMain)
        ' Toolbar
        For Each iTbb As ToolBarButton In tlbMain.Buttons
            iTbb.ToolTipText = clsLan.oLan(iTbb.Tag.ToString().Substring(1, iTbb.Tag.ToString().Length - 1))
        Next

        For Each iMenu As MenuItem In mitMenu.MenuItems
            AddHandler iMenu.Click, AddressOf Menu_Item_Click
        Next

        Dim tbbImglist As New ImageList
        Dim ArrImage() As String = {"new.bmp", "edit.bmp", "delete.bmp", "save.bmp", "stop.bmp", "start.bmp", "start.bmp", "close.bmp"}
        For Each iImgName As String In ArrImage
            tbbImglist.Images.Add(Image.FromFile(Application.StartupPath + "\Images\" + iImgName))
        Next

        tlbMain.ImageList = tbbImglist
        For Each iTtb As ToolBarButton In tlbMain.Buttons
            iTtb.ImageIndex = tlbMain.Buttons.IndexOf(iTtb)
        Next

        ' Menu
        mitAdd.Shortcut = Shortcut.F4
        mitEdit.Shortcut = Shortcut.F3
        mitDelete.Shortcut = Shortcut.F8

        AddHandler tlbMain.ButtonClick, AddressOf tlbMain_ButtonClick

    End Sub

    Private Sub Menu_Item_Click(ByVal sender As Object, ByVal e As EventArgs)
        RunProcess(mitMenu.MenuItems.IndexOf(sender))
    End Sub

    Private Sub tlbMain_ButtonClick(ByVal sender As Object, ByVal e As System.Windows.Forms.ToolBarButtonClickEventArgs)
        RunProcess(sender.Buttons.IndexOf(e.Button))
    End Sub

    Private Sub RunProcess(ByVal Index As Integer)
        Select Case Index
            Case 0
                Add()
            Case 1
                Edit()
            Case 2
                Delete()
            Case 3
                Save()
            Case 4
                StopService()
            Case 5
                StartService()
            Case 7
                Me.Close()
        End Select
    End Sub

    Private Sub StartService()
        Dim proc() As Process
        proc = Process.GetProcessesByName("MyJobSchedulesEngine")
        For Each pr As Process In proc
            pr.Kill()
        Next
        key.SetValue("EngineURL", Application.StartupPath + "\MyJobSchedulesEngine.exe")

        Dim path As String = ""
        Try
            Dim key As RegistryKey = Registry.CurrentUser.OpenSubKey("software\microsoft\windows\currentversion\run", True)
            path = Trim(key.GetValue("EngineURL"))
            Dim startInfo As New ProcessStartInfo(path)
            startInfo.WindowStyle = ProcessWindowStyle.Normal
            startInfo.UseShellExecute = True
            Process.Start(startInfo)
        Catch ex As Exception
            MessageBox.Show(ex.ToString(), Me.Text)
        End Try
    End Sub

    Private Sub StopService()
        Dim proc() As Process
        proc = Process.GetProcessesByName("MyJobSchedulesEngine")
        For Each pr As Process In proc
            pr.Kill()
        Next
        Try
            key.DeleteValue("EngineURL")
        Catch ex As Exception
        End Try

    End Sub

    Private Sub Add()
        DirMain.oDatarow = dvJobs.Table.NewRow()
        DirMain.cAction = "New"

        Dim frmScheduleUpdate As New frmScheduleUpdate
        frmScheduleUpdate.ShowDialog()

        If (frmScheduleUpdate.DialogResult = System.Windows.Forms.DialogResult.OK) Then
            dvJobs.Table.Rows.Add(oDatarow)
        End If
    End Sub

    Private Sub Edit()
        DirMain.oDatarowview = dvJobs(gridJob.CurrentRow.Index)
        DirMain.cAction = "Edit"

        Dim frmScheduleUpdate As New frmScheduleUpdate
        frmScheduleUpdate.ShowDialog()

        dsJobs.AcceptChanges()

    End Sub

    Private Sub Save()
        dsJobs.WriteXml(Application.StartupPath + "\database\data.xml")
    End Sub

    Private Sub Delete()

        If (gridJob.CurrentRow.Index < 0) Then Return
        dvJobs.Delete(gridJob.CurrentRow.Index)
        dsJobs.AcceptChanges()
    End Sub

    Private Sub mitDongMT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mitDongMT.Click
        MessageBox.Show("You could Google me", "Hi there")
    End Sub

    Private Sub mitUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mitUpdate.Click
        UpdateManager.Run(Me)
    End Sub
End Class
