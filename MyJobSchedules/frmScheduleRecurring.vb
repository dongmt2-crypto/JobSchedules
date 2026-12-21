
Public Class frmScheduleRecurring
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
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cmdOk As System.Windows.Forms.Button
    Friend WithEvents grpOcurrs2 As System.Windows.Forms.GroupBox
    Friend WithEvents grpFrequency As System.Windows.Forms.GroupBox
    Friend WithEvents grpDuration As System.Windows.Forms.GroupBox
    Friend WithEvents groupall As System.Windows.Forms.GroupBox
    Friend WithEvents grpOcurrs As System.Windows.Forms.GroupBox
    Friend WithEvents chkMonthly As System.Windows.Forms.RadioButton
    Friend WithEvents chkWeekly As System.Windows.Forms.RadioButton
    Friend WithEvents chkDaily As System.Windows.Forms.RadioButton
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents chkOcurrsEveryDay As System.Windows.Forms.RadioButton
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtJob_Name As System.Windows.Forms.TextBox
    Friend WithEvents nmrDF_Every_Minutes As System.Windows.Forms.NumericUpDown
    Friend WithEvents chkDF_IsOnce As System.Windows.Forms.RadioButton
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents rdoJob_Is_EndDate As System.Windows.Forms.RadioButton
    Friend WithEvents rdoJob_IsNo_EndDate As System.Windows.Forms.RadioButton
    Friend WithEvents TxtDF_End_Time As System.Windows.Forms.MaskedTextBox
    Friend WithEvents TxtDF_Start_Time As System.Windows.Forms.MaskedTextBox
    Friend WithEvents TxtDF_Once_Time As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtJob_From_Date As System.Windows.Forms.MaskedTextBox
    Friend WithEvents TxtJob_To_Date As System.Windows.Forms.MaskedTextBox
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmScheduleRecurring))
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtJob_Name = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.grpOcurrs2 = New System.Windows.Forms.GroupBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.grpFrequency = New System.Windows.Forms.GroupBox
        Me.TxtDF_Once_Time = New System.Windows.Forms.MaskedTextBox
        Me.TxtDF_Start_Time = New System.Windows.Forms.MaskedTextBox
        Me.TxtDF_End_Time = New System.Windows.Forms.MaskedTextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.nmrDF_Every_Minutes = New System.Windows.Forms.NumericUpDown
        Me.chkOcurrsEveryDay = New System.Windows.Forms.RadioButton
        Me.chkDF_IsOnce = New System.Windows.Forms.RadioButton
        Me.grpDuration = New System.Windows.Forms.GroupBox
        Me.TxtJob_To_Date = New System.Windows.Forms.MaskedTextBox
        Me.txtJob_From_Date = New System.Windows.Forms.MaskedTextBox
        Me.rdoJob_Is_EndDate = New System.Windows.Forms.RadioButton
        Me.Label7 = New System.Windows.Forms.Label
        Me.rdoJob_IsNo_EndDate = New System.Windows.Forms.RadioButton
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.cmdCancel = New System.Windows.Forms.Button
        Me.cmdOk = New System.Windows.Forms.Button
        Me.groupall = New System.Windows.Forms.GroupBox
        Me.grpOcurrs = New System.Windows.Forms.GroupBox
        Me.chkMonthly = New System.Windows.Forms.RadioButton
        Me.chkWeekly = New System.Windows.Forms.RadioButton
        Me.chkDaily = New System.Windows.Forms.RadioButton
        Me.grpFrequency.SuspendLayout()
        CType(Me.nmrDF_Every_Minutes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpDuration.SuspendLayout()
        Me.grpOcurrs.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Tag = "L001"
        Me.Label1.Text = "Job Name"
        '
        'txtJob_Name
        '
        Me.txtJob_Name.BackColor = System.Drawing.SystemColors.HighlightText
        Me.txtJob_Name.Location = New System.Drawing.Point(152, 21)
        Me.txtJob_Name.Name = "txtJob_Name"
        Me.txtJob_Name.ReadOnly = True
        Me.txtJob_Name.Size = New System.Drawing.Size(364, 20)
        Me.txtJob_Name.TabIndex = 1
        Me.txtJob_Name.Tag = "FCNB"
        Me.txtJob_Name.Text = "txtJob_Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 56)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Tag = "L002"
        Me.Label2.Text = "Ocurrs"
        '
        'grpOcurrs2
        '
        Me.grpOcurrs2.Location = New System.Drawing.Point(152, 80)
        Me.grpOcurrs2.Name = "grpOcurrs2"
        Me.grpOcurrs2.Size = New System.Drawing.Size(448, 96)
        Me.grpOcurrs2.TabIndex = 3
        Me.grpOcurrs2.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(24, 80)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Tag = "L006"
        Me.Label3.Text = "Ocurrs2"
        '
        'grpFrequency
        '
        Me.grpFrequency.Controls.Add(Me.TxtDF_Once_Time)
        Me.grpFrequency.Controls.Add(Me.TxtDF_Start_Time)
        Me.grpFrequency.Controls.Add(Me.TxtDF_End_Time)
        Me.grpFrequency.Controls.Add(Me.Label8)
        Me.grpFrequency.Controls.Add(Me.Label4)
        Me.grpFrequency.Controls.Add(Me.nmrDF_Every_Minutes)
        Me.grpFrequency.Controls.Add(Me.chkOcurrsEveryDay)
        Me.grpFrequency.Controls.Add(Me.chkDF_IsOnce)
        Me.grpFrequency.Location = New System.Drawing.Point(152, 176)
        Me.grpFrequency.Name = "grpFrequency"
        Me.grpFrequency.Size = New System.Drawing.Size(448, 96)
        Me.grpFrequency.TabIndex = 4
        Me.grpFrequency.TabStop = False
        '
        'TxtDF_Once_Time
        '
        Me.TxtDF_Once_Time.Location = New System.Drawing.Point(128, 15)
        Me.TxtDF_Once_Time.Mask = "00:00"
        Me.TxtDF_Once_Time.Name = "TxtDF_Once_Time"
        Me.TxtDF_Once_Time.Size = New System.Drawing.Size(100, 20)
        Me.TxtDF_Once_Time.TabIndex = 1
        Me.TxtDF_Once_Time.Tag = "FT"
        Me.TxtDF_Once_Time.ValidatingType = GetType(Date)
        '
        'TxtDF_Start_Time
        '
        Me.TxtDF_Start_Time.Location = New System.Drawing.Point(128, 61)
        Me.TxtDF_Start_Time.Mask = "00:00"
        Me.TxtDF_Start_Time.Name = "TxtDF_Start_Time"
        Me.TxtDF_Start_Time.Size = New System.Drawing.Size(100, 20)
        Me.TxtDF_Start_Time.TabIndex = 4
        Me.TxtDF_Start_Time.Tag = "FT"
        Me.TxtDF_Start_Time.ValidatingType = GetType(Date)
        '
        'TxtDF_End_Time
        '
        Me.TxtDF_End_Time.Location = New System.Drawing.Point(240, 61)
        Me.TxtDF_End_Time.Mask = "00:00"
        Me.TxtDF_End_Time.Name = "TxtDF_End_Time"
        Me.TxtDF_End_Time.Size = New System.Drawing.Size(100, 20)
        Me.TxtDF_End_Time.TabIndex = 5
        Me.TxtDF_End_Time.Tag = "FT"
        Me.TxtDF_End_Time.ValidatingType = GetType(Date)
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(240, 42)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 13)
        Me.Label8.TabIndex = 50
        Me.Label8.Tag = "L010"
        Me.Label8.Text = "Minutes"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 64)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 13)
        Me.Label4.TabIndex = 4
        Me.Label4.Tag = "L011"
        Me.Label4.Text = "Starting and Ending at"
        '
        'nmrDF_Every_Minutes
        '
        Me.nmrDF_Every_Minutes.Location = New System.Drawing.Point(128, 38)
        Me.nmrDF_Every_Minutes.Name = "nmrDF_Every_Minutes"
        Me.nmrDF_Every_Minutes.Size = New System.Drawing.Size(104, 20)
        Me.nmrDF_Every_Minutes.TabIndex = 3
        Me.nmrDF_Every_Minutes.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'chkOcurrsEveryDay
        '
        Me.chkOcurrsEveryDay.Location = New System.Drawing.Point(16, 38)
        Me.chkOcurrsEveryDay.Name = "chkOcurrsEveryDay"
        Me.chkOcurrsEveryDay.Size = New System.Drawing.Size(112, 24)
        Me.chkOcurrsEveryDay.TabIndex = 2
        Me.chkOcurrsEveryDay.TabStop = True
        Me.chkOcurrsEveryDay.Tag = "L009"
        Me.chkOcurrsEveryDay.Text = "Ocurrs Every"
        '
        'chkDF_IsOnce
        '
        Me.chkDF_IsOnce.Location = New System.Drawing.Point(16, 14)
        Me.chkDF_IsOnce.Name = "chkDF_IsOnce"
        Me.chkDF_IsOnce.Size = New System.Drawing.Size(112, 24)
        Me.chkDF_IsOnce.TabIndex = 0
        Me.chkDF_IsOnce.TabStop = True
        Me.chkDF_IsOnce.Tag = "L008"
        Me.chkDF_IsOnce.Text = "Ocurrs One at"
        '
        'grpDuration
        '
        Me.grpDuration.Controls.Add(Me.TxtJob_To_Date)
        Me.grpDuration.Controls.Add(Me.txtJob_From_Date)
        Me.grpDuration.Controls.Add(Me.rdoJob_Is_EndDate)
        Me.grpDuration.Controls.Add(Me.Label7)
        Me.grpDuration.Controls.Add(Me.rdoJob_IsNo_EndDate)
        Me.grpDuration.Location = New System.Drawing.Point(152, 272)
        Me.grpDuration.Name = "grpDuration"
        Me.grpDuration.Size = New System.Drawing.Size(448, 72)
        Me.grpDuration.TabIndex = 5
        Me.grpDuration.TabStop = False
        '
        'TxtJob_To_Date
        '
        Me.TxtJob_To_Date.Location = New System.Drawing.Point(128, 40)
        Me.TxtJob_To_Date.Mask = "00/00/0000"
        Me.TxtJob_To_Date.Name = "TxtJob_To_Date"
        Me.TxtJob_To_Date.Size = New System.Drawing.Size(100, 20)
        Me.TxtJob_To_Date.TabIndex = 3
        Me.TxtJob_To_Date.Tag = "FD"
        Me.TxtJob_To_Date.ValidatingType = GetType(Date)
        '
        'txtJob_From_Date
        '
        Me.txtJob_From_Date.Location = New System.Drawing.Point(128, 17)
        Me.txtJob_From_Date.Mask = "00/00/0000"
        Me.txtJob_From_Date.Name = "txtJob_From_Date"
        Me.txtJob_From_Date.Size = New System.Drawing.Size(100, 20)
        Me.txtJob_From_Date.TabIndex = 1
        Me.txtJob_From_Date.Tag = "FD"
        Me.txtJob_From_Date.ValidatingType = GetType(Date)
        '
        'rdoJob_Is_EndDate
        '
        Me.rdoJob_Is_EndDate.Location = New System.Drawing.Point(16, 40)
        Me.rdoJob_Is_EndDate.Name = "rdoJob_Is_EndDate"
        Me.rdoJob_Is_EndDate.Size = New System.Drawing.Size(112, 24)
        Me.rdoJob_Is_EndDate.TabIndex = 2
        Me.rdoJob_Is_EndDate.TabStop = True
        Me.rdoJob_Is_EndDate.Tag = "L014"
        Me.rdoJob_Is_EndDate.Text = "End date"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 20)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(34, 13)
        Me.Label7.TabIndex = 50
        Me.Label7.Tag = "L013"
        Me.Label7.Text = "Begin"
        '
        'rdoJob_IsNo_EndDate
        '
        Me.rdoJob_IsNo_EndDate.Location = New System.Drawing.Point(240, 40)
        Me.rdoJob_IsNo_EndDate.Name = "rdoJob_IsNo_EndDate"
        Me.rdoJob_IsNo_EndDate.Size = New System.Drawing.Size(200, 24)
        Me.rdoJob_IsNo_EndDate.TabIndex = 4
        Me.rdoJob_IsNo_EndDate.TabStop = True
        Me.rdoJob_IsNo_EndDate.Tag = "L015"
        Me.rdoJob_IsNo_EndDate.Text = "No end date"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(24, 176)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Tag = "L007"
        Me.Label5.Text = "Daily Frequency"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(24, 280)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(47, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Tag = "L012"
        Me.Label6.Text = "Duration"
        '
        'cmdCancel
        '
        Me.cmdCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdCancel.Location = New System.Drawing.Point(83, 352)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
        Me.cmdCancel.TabIndex = 12
        Me.cmdCancel.Tag = "L032"
        Me.cmdCancel.Text = "Huy"
        '
        'cmdOk
        '
        Me.cmdOk.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdOk.Location = New System.Drawing.Point(8, 352)
        Me.cmdOk.Name = "cmdOk"
        Me.cmdOk.Size = New System.Drawing.Size(75, 23)
        Me.cmdOk.TabIndex = 11
        Me.cmdOk.Tag = "L031"
        Me.cmdOk.Text = "Nhan"
        '
        'groupall
        '
        Me.groupall.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.groupall.Location = New System.Drawing.Point(8, 0)
        Me.groupall.Name = "groupall"
        Me.groupall.Size = New System.Drawing.Size(592, 344)
        Me.groupall.TabIndex = 0
        Me.groupall.TabStop = False
        '
        'grpOcurrs
        '
        Me.grpOcurrs.Controls.Add(Me.chkMonthly)
        Me.grpOcurrs.Controls.Add(Me.chkWeekly)
        Me.grpOcurrs.Controls.Add(Me.chkDaily)
        Me.grpOcurrs.Location = New System.Drawing.Point(152, 40)
        Me.grpOcurrs.Name = "grpOcurrs"
        Me.grpOcurrs.Size = New System.Drawing.Size(448, 40)
        Me.grpOcurrs.TabIndex = 2
        Me.grpOcurrs.TabStop = False
        '
        'chkMonthly
        '
        Me.chkMonthly.Location = New System.Drawing.Point(296, 8)
        Me.chkMonthly.Name = "chkMonthly"
        Me.chkMonthly.Size = New System.Drawing.Size(104, 24)
        Me.chkMonthly.TabIndex = 2
        Me.chkMonthly.TabStop = True
        Me.chkMonthly.Tag = "L005"
        Me.chkMonthly.Text = "Monthly"
        '
        'chkWeekly
        '
        Me.chkWeekly.Location = New System.Drawing.Point(168, 8)
        Me.chkWeekly.Name = "chkWeekly"
        Me.chkWeekly.Size = New System.Drawing.Size(96, 24)
        Me.chkWeekly.TabIndex = 1
        Me.chkWeekly.TabStop = True
        Me.chkWeekly.Tag = "L004"
        Me.chkWeekly.Text = "Weekly"
        '
        'chkDaily
        '
        Me.chkDaily.Location = New System.Drawing.Point(48, 8)
        Me.chkDaily.Name = "chkDaily"
        Me.chkDaily.Size = New System.Drawing.Size(80, 24)
        Me.chkDaily.TabIndex = 0
        Me.chkDaily.TabStop = True
        Me.chkDaily.Tag = "L003"
        Me.chkDaily.Text = "Daily"
        '
        'frmScheduleRecurring
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(608, 389)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.cmdOk)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.grpOcurrs2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtJob_Name)
        Me.Controls.Add(Me.grpOcurrs)
        Me.Controls.Add(Me.grpFrequency)
        Me.Controls.Add(Me.grpDuration)
        Me.Controls.Add(Me.groupall)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmScheduleRecurring"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Tag = "L000"
        Me.Text = "frmScheduleRecurring"
        Me.grpFrequency.ResumeLayout(False)
        Me.grpFrequency.PerformLayout()
        CType(Me.nmrDF_Every_Minutes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpDuration.ResumeLayout(False)
        Me.grpDuration.PerformLayout()
        Me.grpOcurrs.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region
    Private ctDaily As New ctrlRecurringDaily
    Private ctWeekly As New ctrlRecurringWeekly
    Private ctMonthly As New ctrlRecurringMonthly
    Private clsLan As ClassLan

    Private Sub frmScheduleRecurring_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        clsLan = New ClassLan(Me, "frmUpdate2")
        clsLan.ControlCaption(Me.grpOcurrs)
        clsLan.ControlCaption(Me.ctDaily)
        clsLan.ControlCaption(Me.ctWeekly)
        clsLan.ControlCaption(Me.ctMonthly)
        clsLan.ControlCaption(Me.grpFrequency)
        clsLan.ControlCaption(Me.grpDuration)

        grpOcurrs2.Controls.Add(ctDaily)
        grpOcurrs2.Controls.Add(ctWeekly)
        grpOcurrs2.Controls.Add(ctMonthly)
        chkDaily.Checked = True

        ctDaily.Location = New Point(3, 6)
        ctWeekly.Location = ctDaily.Location
        ctMonthly.Location = ctDaily.Location

        If (cAction = "New") Then

            AddNew()
        Else
            BindingData()
        End If

    End Sub

    Private Sub chk_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDaily.CheckedChanged, chkWeekly.CheckedChanged, chkMonthly.CheckedChanged
        Select Case sender.Name
            Case "chkDaily"
                ctDaily.Visible = True
                ctWeekly.Visible = Not ctDaily.Visible
                ctMonthly.Visible = Not ctDaily.Visible
            Case "chkWeekly"
                ctWeekly.Visible = True
                ctDaily.Visible = Not ctWeekly.Visible
                ctMonthly.Visible = Not ctWeekly.Visible
            Case "chkMonthly"
                ctMonthly.Visible = True
                ctDaily.Visible = Not ctMonthly.Visible
                ctWeekly.Visible = Not ctMonthly.Visible
        End Select

    End Sub

    Private Sub AddNew()
        TxtDF_Start_Time.Text = "00:00"
        TxtDF_End_Time.Text = "23:59"
        TxtDF_Once_Time.Text = DateTime.Now.ToString("HH:mm")
        txtJob_From_Date.Text = System.DateTime.Now.ToString("dd/MM/yyyy")
        rdoJob_IsNo_EndDate.Checked = True
        chkDF_IsOnce.Checked = True

    End Sub

    Private Sub BindingData()
        Me.txtJob_Name.Text = DirMain.oDatarowview("Job_Name")
        ctDaily.Daily_Frequency = DirMain.oDatarowview("Daily_Frequency")
        'weekly
        ctWeekly.Weekly_Days = DirMain.oDatarowview("Weekly_Days")
        ctWeekly.Weekly_Frequency = DirMain.oDatarowview("Weekly_Frequency")
        'monthly
        For Each ictrl As Control In ctMonthly.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                CType(ictrl, NumericUpDown).Value = IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), 0, oDatarowview(Mid(ictrl.Name, 4)))
            End If
        Next
        'chose
        Select Case DirMain.oDatarowview("Job_Type")
            Case "2"
                Me.chkDaily.Checked = True
            Case "3"
                Me.chkWeekly.Checked = True
            Case "4"
                Me.chkMonthly.Checked = True
            Case Else
                Me.chkDaily.Checked = True
        End Select
        'group box frequency
        For Each ictrl As Control In Me.grpFrequency.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                CType(ictrl, NumericUpDown).Value = IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), 0, oDatarowview(Mid(ictrl.Name, 4)))
            End If
            If InStr(ictrl.Tag, "FT") > 0 Then
                ictrl.Text = RTrim(IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), "00:00", oDatarowview(Mid(ictrl.Name, 4))))
            End If
        Next
        chkDF_IsOnce.Checked = IIf(oDatarowview("DF_IsOnce") = "1", True, False)
        TxtDF_Once_Time.Enabled = chkDF_IsOnce.Checked

        chkOcurrsEveryDay.Checked = Not chkDF_IsOnce.Checked
        nmrDF_Every_Minutes.Enabled = chkOcurrsEveryDay.Checked
        TxtDF_Start_Time.Enabled = chkOcurrsEveryDay.Checked
        TxtDF_End_Time.Enabled = chkOcurrsEveryDay.Checked

        ' group box duration
        For Each ictrl As Control In Me.grpDuration.Controls
            If InStr(ictrl.Tag, "FD") > 0 Then
                ictrl.Text = RTrim(IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), "00:00", oDatarowview(Mid(ictrl.Name, 4))))
            End If
        Next
        rdoJob_Is_EndDate.Checked = IIf(oDatarowview("Job_Is_EndDate") = "1", True, False)
        TxtJob_To_Date.Enabled = rdoJob_Is_EndDate.Checked
        rdoJob_IsNo_EndDate.Checked = Not rdoJob_Is_EndDate.Checked

    End Sub

    Private Sub chkDF_IsOnce_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDF_IsOnce.CheckedChanged
        nmrDF_Every_Minutes.Enabled = Not chkDF_IsOnce.Checked
        TxtDF_Start_Time.Enabled = Not chkDF_IsOnce.Checked
        TxtDF_End_Time.Enabled = Not chkDF_IsOnce.Checked
    End Sub

    Private Sub chkOcurrsEveryDay_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOcurrsEveryDay.CheckedChanged
        TxtDF_Once_Time.Enabled = Not chkOcurrsEveryDay.Checked
    End Sub

    Private Sub rdoJob_Is_EndDate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoJob_Is_EndDate.CheckedChanged
        TxtJob_To_Date.Enabled = rdoJob_Is_EndDate.Checked
    End Sub

    Private Sub rdoJob_IsNo_EndDate_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoJob_IsNo_EndDate.CheckedChanged
        TxtJob_To_Date.Enabled = Not rdoJob_IsNo_EndDate.Checked
    End Sub

    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click

        If (rdoJob_IsNo_EndDate.Checked) Then
            TxtJob_To_Date.Text = "00/00/0000"
        End If

        If (cAction = "New") Then
            'cap nhat datarow  
            AddNewDR()
        Else
            UpdateDV()
        End If
        Me.Close()
    End Sub

    Private Sub AddNewDR()
        ' cap nhap lai datarowview

        If (chkDaily.Checked) Then
            oDatarow("Job_Type") = "2"
        End If
        If (chkWeekly.Checked) Then
            oDatarow("Job_Type") = "3"
        End If
        If (chkMonthly.Checked) Then
            oDatarow("Job_Type") = "4"
        End If
        'daily
        oDatarow("Daily_Frequency") = ctDaily.Daily_Frequency
        'weekly
        oDatarow("Weekly_Frequency") = ctWeekly.Weekly_Frequency
        oDatarow("Weekly_Days") = ctWeekly.Weekly_Days
        'monthly
        For Each ictrl As Control In ctMonthly.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                oDatarow(Mid(ictrl.Name, 4)) = CType(ictrl, NumericUpDown).Value
            End If
        Next
        'group box frequency
        For Each ictrl As Control In Me.grpFrequency.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                oDatarow(Mid(ictrl.Name, 4)) = CType(ictrl, NumericUpDown).Value
            End If

            If InStr(ictrl.Tag, "FT") > 0 Then
                oDatarow(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next
        oDatarow("DF_IsOnce") = IIf(chkDF_IsOnce.Checked, "1", "0")
        ' group box duration
        For Each ictrl As Control In Me.grpDuration.Controls
            If InStr(ictrl.Tag, "FD") > 0 Then
                oDatarow(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next
        oDatarow("Job_Is_EndDate") = IIf(rdoJob_Is_EndDate.Checked, "1", "0")
        If (rdoJob_IsNo_EndDate.Checked) Then
            TxtJob_To_Date.ResetText()
        End If


    End Sub

    Private Sub UpdateDV()
       
        ' cap nhap lai datarowview
        If (chkDaily.Checked) Then
            oDatarowview("Job_Type") = "2"
        End If
        If (chkWeekly.Checked) Then
            oDatarowview("Job_Type") = "3"
        End If
        If (chkMonthly.Checked) Then
            oDatarowview("Job_Type") = "4"
        End If

        'daily
        oDatarowview("Daily_Frequency") = ctDaily.Daily_Frequency
        'weekly
        oDatarowview("Weekly_Frequency") = ctWeekly.Weekly_Frequency
        oDatarowview("Weekly_Days") = ctWeekly.Weekly_Days
        'monthly
        For Each ictrl As Control In ctMonthly.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                oDatarowview(Mid(ictrl.Name, 4)) = CType(ictrl, NumericUpDown).Value
            End If
        Next
        'group box frequency
        For Each ictrl As Control In Me.grpFrequency.Controls
            If ictrl.GetType Is GetType(NumericUpDown) Then
                oDatarowview(Mid(ictrl.Name, 4)) = CType(ictrl, NumericUpDown).Value
            End If
            If InStr(ictrl.Tag, "FT") > 0 Then
                oDatarowview(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next
        oDatarowview("DF_IsOnce") = IIf(chkDF_IsOnce.Checked, "1", "0")
        ' group box duration
        For Each ictrl As Control In Me.grpDuration.Controls
            If InStr(ictrl.Tag, "FD") > 0 Then
                oDatarowview(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next
        oDatarowview("Job_Is_EndDate") = IIf(rdoJob_Is_EndDate.Checked, "1", "0")
    End Sub

End Class
