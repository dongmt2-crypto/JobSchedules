Imports Microsoft.Win32
Public Class frmScheduleUpdate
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
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents cmdOk As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdRecurring As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtJob_Name As System.Windows.Forms.TextBox
    Friend WithEvents chkJob_Enabled As System.Windows.Forms.CheckBox
    Friend WithEvents txtJob_Note As System.Windows.Forms.TextBox
    Friend WithEvents rdoRecurring As System.Windows.Forms.RadioButton
    Friend WithEvents rdoOne_Time As System.Windows.Forms.RadioButton
    Friend WithEvents txtExecution_Path As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtExecution_Parameter As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cmdPath As System.Windows.Forms.Button
    Friend WithEvents TxtJob_One_Time As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtJob_One_Date As System.Windows.Forms.MaskedTextBox
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmScheduleUpdate))
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtJob_Name = New System.Windows.Forms.TextBox
        Me.chkJob_Enabled = New System.Windows.Forms.CheckBox
        Me.rdoOne_Time = New System.Windows.Forms.RadioButton
        Me.rdoRecurring = New System.Windows.Forms.RadioButton
        Me.cmdRecurring = New System.Windows.Forms.Button
        Me.cmdCancel = New System.Windows.Forms.Button
        Me.cmdOk = New System.Windows.Forms.Button
        Me.Label2 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtJob_Note = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtExecution_Path = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtExecution_Parameter = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.cmdPath = New System.Windows.Forms.Button
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog
        Me.TxtJob_One_Time = New System.Windows.Forms.MaskedTextBox
        Me.txtJob_One_Date = New System.Windows.Forms.MaskedTextBox
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(23, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Tag = "L001"
        Me.Label1.Text = "Job Name"
        '
        'txtJob_Name
        '
        Me.txtJob_Name.Location = New System.Drawing.Point(155, 21)
        Me.txtJob_Name.Name = "txtJob_Name"
        Me.txtJob_Name.Size = New System.Drawing.Size(364, 20)
        Me.txtJob_Name.TabIndex = 0
        Me.txtJob_Name.Tag = "FCNB"
        Me.txtJob_Name.Text = "txtJob_Name"
        '
        'chkJob_Enabled
        '
        Me.chkJob_Enabled.Location = New System.Drawing.Point(155, 64)
        Me.chkJob_Enabled.Name = "chkJob_Enabled"
        Me.chkJob_Enabled.Size = New System.Drawing.Size(224, 24)
        Me.chkJob_Enabled.TabIndex = 2
        Me.chkJob_Enabled.Tag = "L004"
        Me.chkJob_Enabled.Text = "Job_Enabled"
        '
        'rdoOne_Time
        '
        Me.rdoOne_Time.Location = New System.Drawing.Point(155, 88)
        Me.rdoOne_Time.Name = "rdoOne_Time"
        Me.rdoOne_Time.Size = New System.Drawing.Size(88, 24)
        Me.rdoOne_Time.TabIndex = 3
        Me.rdoOne_Time.Tag = "L005"
        Me.rdoOne_Time.Text = "One time"
        '
        'rdoRecurring
        '
        Me.rdoRecurring.Location = New System.Drawing.Point(155, 112)
        Me.rdoRecurring.Name = "rdoRecurring"
        Me.rdoRecurring.Size = New System.Drawing.Size(88, 24)
        Me.rdoRecurring.TabIndex = 6
        Me.rdoRecurring.TabStop = True
        Me.rdoRecurring.Tag = "L006"
        Me.rdoRecurring.Text = "Recurring"
        '
        'cmdRecurring
        '
        Me.cmdRecurring.Location = New System.Drawing.Point(272, 112)
        Me.cmdRecurring.Name = "cmdRecurring"
        Me.cmdRecurring.Size = New System.Drawing.Size(56, 23)
        Me.cmdRecurring.TabIndex = 7
        Me.cmdRecurring.Tag = ""
        Me.cmdRecurring.Text = "..."
        '
        'cmdCancel
        '
        Me.cmdCancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdCancel.Location = New System.Drawing.Point(83, 200)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(75, 23)
        Me.cmdCancel.TabIndex = 12
        Me.cmdCancel.Tag = "L010"
        Me.cmdCancel.Text = "Huy"
        '
        'cmdOk
        '
        Me.cmdOk.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cmdOk.Location = New System.Drawing.Point(8, 200)
        Me.cmdOk.Name = "cmdOk"
        Me.cmdOk.Size = New System.Drawing.Size(75, 23)
        Me.cmdOk.TabIndex = 11
        Me.cmdOk.Tag = "L009"
        Me.cmdOk.Text = "Nhan"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(23, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(79, 13)
        Me.Label2.TabIndex = 40
        Me.Label2.Tag = "L003"
        Me.Label2.Text = "Schedule Type"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
                    Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 7)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(590, 185)
        Me.GroupBox1.TabIndex = 41
        Me.GroupBox1.TabStop = False
        '
        'txtJob_Note
        '
        Me.txtJob_Note.Location = New System.Drawing.Point(155, 44)
        Me.txtJob_Note.Name = "txtJob_Note"
        Me.txtJob_Note.Size = New System.Drawing.Size(364, 20)
        Me.txtJob_Note.TabIndex = 1
        Me.txtJob_Note.Tag = "FC"
        Me.txtJob_Note.Text = "txtJob_Note"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(23, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(78, 13)
        Me.Label3.TabIndex = 43
        Me.Label3.Tag = "L002"
        Me.Label3.Text = "Schedule Note"
        '
        'txtExecution_Path
        '
        Me.txtExecution_Path.BackColor = System.Drawing.SystemColors.HighlightText
        Me.txtExecution_Path.Location = New System.Drawing.Point(155, 142)
        Me.txtExecution_Path.Name = "txtExecution_Path"
        Me.txtExecution_Path.ReadOnly = True
        Me.txtExecution_Path.Size = New System.Drawing.Size(301, 20)
        Me.txtExecution_Path.TabIndex = 8
        Me.txtExecution_Path.Tag = "FCNB"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(23, 144)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 13)
        Me.Label4.TabIndex = 45
        Me.Label4.Tag = "L007"
        Me.Label4.Text = "Execution Path"
        '
        'txtExecution_Parameter
        '
        Me.txtExecution_Parameter.Location = New System.Drawing.Point(155, 165)
        Me.txtExecution_Parameter.Name = "txtExecution_Parameter"
        Me.txtExecution_Parameter.Size = New System.Drawing.Size(364, 20)
        Me.txtExecution_Parameter.TabIndex = 10
        Me.txtExecution_Parameter.Tag = "FC"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(24, 167)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(55, 13)
        Me.Label5.TabIndex = 46
        Me.Label5.Tag = "L008"
        Me.Label5.Text = "Parameter"
        '
        'cmdPath
        '
        Me.cmdPath.Location = New System.Drawing.Point(464, 141)
        Me.cmdPath.Name = "cmdPath"
        Me.cmdPath.Size = New System.Drawing.Size(56, 23)
        Me.cmdPath.TabIndex = 9
        Me.cmdPath.Tag = ""
        Me.cmdPath.Text = "..."
        '
        'TxtJob_One_Time
        '
        Me.TxtJob_One_Time.Location = New System.Drawing.Point(418, 88)
        Me.TxtJob_One_Time.Mask = "00:00"
        Me.TxtJob_One_Time.Name = "TxtJob_One_Time"
        Me.TxtJob_One_Time.Size = New System.Drawing.Size(100, 20)
        Me.TxtJob_One_Time.TabIndex = 5
        Me.TxtJob_One_Time.Tag = "FT"
        Me.TxtJob_One_Time.ValidatingType = GetType(Date)
        '
        'txtJob_One_Date
        '
        Me.txtJob_One_Date.Location = New System.Drawing.Point(272, 88)
        Me.txtJob_One_Date.Mask = "00/00/0000"
        Me.txtJob_One_Date.Name = "txtJob_One_Date"
        Me.txtJob_One_Date.Size = New System.Drawing.Size(100, 20)
        Me.txtJob_One_Date.TabIndex = 4
        Me.txtJob_One_Date.Tag = "FD"
        Me.txtJob_One_Date.ValidatingType = GetType(Date)
        '
        'frmScheduleUpdate
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(608, 229)
        Me.Controls.Add(Me.txtJob_One_Date)
        Me.Controls.Add(Me.cmdPath)
        Me.Controls.Add(Me.TxtJob_One_Time)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtExecution_Parameter)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtExecution_Path)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtJob_Note)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.cmdOk)
        Me.Controls.Add(Me.cmdRecurring)
        Me.Controls.Add(Me.rdoRecurring)
        Me.Controls.Add(Me.rdoOne_Time)
        Me.Controls.Add(Me.chkJob_Enabled)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtJob_Name)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmScheduleUpdate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Tag = "L000"
        Me.Text = "ScheduleUpdate"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region
    Private clsLan As ClassLan

    Private Sub cmdRecurring_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdRecurring.Click
        Dim frmSchRecurring As New frmScheduleRecurring
        frmSchRecurring.txtJob_Name.Text = Me.txtJob_Name.Text
        frmSchRecurring.ShowDialog()
        Try
            If (IsDBNull(oDatarow("Job_type"))) Then oDatarow("Job_type") = "1"
        Catch ex As Exception
        End Try

        If (cAction = "New") Then
            If (frmSchRecurring.DialogResult = System.Windows.Forms.DialogResult.Cancel And oDatarow("Job_type") = "1") Then
                Me.rdoOne_Time.Checked = True
            End If
        Else
            If (frmSchRecurring.DialogResult = System.Windows.Forms.DialogResult.Cancel And oDatarowview("Job_type") = "1") Then
                Me.rdoOne_Time.Checked = True
            End If
        End If

    End Sub

    Private Sub frmScheduleUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        clsLan = New ClassLan(Me, "frmUpdate")

        If (cAction = "New") Then
            'xoa mot so truong
            txtJob_Name.Text = ""
            txtJob_Note.Text = ""
            chkJob_Enabled.Checked = True
            rdoOne_Time.Checked = True
            txtJob_One_Date.Text = System.DateTime.Now.ToString("dd/MM/yyyy")
            TxtJob_One_Time.Text = DateTime.Now.ToString("HH:mm")
        Else
            BindingData()
        End If
    End Sub

    Private Sub BindingData()
        For Each ictrl As Control In Me.Controls
            If InStr(ictrl.Tag, "FC") > 0 Then
                ictrl.Text = RTrim(IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), "", oDatarowview(Mid(ictrl.Name, 4))))
            End If
            If ictrl.GetType Is GetType(CheckBox) Then
                CType(ictrl, CheckBox).Checked = IIf(oDatarowview(Mid(ictrl.Name, 4)) = "1", True, False)
            End If

            If InStr(ictrl.Tag, "FD") > 0 Then
                ictrl.Text = RTrim(IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), "", oDatarowview(Mid(ictrl.Name, 4))))
            End If

            If InStr(ictrl.Tag, "FT") > 0 Then
                ictrl.Text = RTrim(IIf(IsDBNull(oDatarowview(Mid(ictrl.Name, 4))), "00:00", oDatarowview(Mid(ictrl.Name, 4))))
            End If
        Next

        If (oDatarowview("Job_Type") = "1") Then
            Me.rdoOne_Time.Checked = True
        Else
            Me.rdoRecurring.Checked = True
        End If

    End Sub

    Private Sub cmdOk_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
        If (cAction = "New") Then
            AddNewDR()
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Else
            UpdateDV()
        End If

        Me.Close()
    End Sub

    Private Sub AddNewDR()
        For Each ictrl As Control In Me.Controls
            If InStr(ictrl.Tag, "FC") > 0 Then
                oDatarow(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
            If ictrl.GetType Is GetType(CheckBox) Then
                oDatarow(Mid(ictrl.Name, 4)) = IIf(CType(ictrl, CheckBox).Checked, "1", "0")
            End If

            If InStr(ictrl.Tag, "FD") > 0 Then
                oDatarow(Mid(ictrl.Name, 4)) = ictrl.Text
            End If

            If InStr(ictrl.Tag, "FT") > 0 Then
                oDatarow(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next

        If (Me.rdoOne_Time.Checked) Then
            ' check null
            oDatarow("Job_Type") = "1"
            oDatarow("Job_From_Date") = oDatarow("Job_One_Date")
            oDatarow("Job_To_Date") = oDatarow("Job_One_Date")
            oDatarow("DF_IsOnce") = "0"
            oDatarow("Job_Is_EndDate") = "1"
            oDatarow("DF_IsOnce") = "1"
            oDatarow("DF_Once_Time") = "00:00"
            oDatarow("DF_Every_Minutes") = "0"
            oDatarow("DF_Start_Time") = "00:00"
            oDatarow("DF_End_Time") = "00:00"
            oDatarow("Daily_Frequency") = "0"
            oDatarow("Weekly_Frequency") = "0"
            oDatarow("Weekly_Days") = "0000000"
            oDatarow("Monthly_Day") = "0"
            oDatarow("Monthly_Frequency") = "0"
        End If
        SetLanJobType(1, oDatarow("Job_Type"))
        oDatarow("Job_Check") = "1"
        oDatarow("Job_ID") = "Job" + DateTime.Now.ToString("yyyyMMddHHmmss")
    End Sub

    Private Sub SetLanJobType(ByVal isAddNew As Boolean, ByVal Job_Type As String)
        Dim value As String = ""
        Select Case Job_Type
            Case "1"
                value = clsLan.oLan("012")
            Case "2"
                value = clsLan.oLan("013")
            Case "3"
                value = clsLan.oLan("014")
            Case "4"
                value = clsLan.oLan("015")
        End Select

        If (isAddNew) Then
            oDatarow("Job_Type_Name") = value
        Else
            oDatarowview("Job_Type_Name") = value
        End If
    End Sub

    Private Sub UpdateDV()
        For Each ictrl As Control In Me.Controls
            If InStr(ictrl.Tag, "FC") > 0 Then
                oDatarowview(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
            If ictrl.GetType Is GetType(CheckBox) Then
                oDatarowview(Mid(ictrl.Name, 4)) = IIf(CType(ictrl, CheckBox).Checked, "1", "0")
            End If

            If InStr(ictrl.Tag, "FD") > 0 Then
                oDatarowview(Mid(ictrl.Name, 4)) = ictrl.Text
            End If

            If InStr(ictrl.Tag, "FT") > 0 Then
                oDatarowview(Mid(ictrl.Name, 4)) = ictrl.Text
            End If
        Next

        If (Me.rdoOne_Time.Checked) Then
            oDatarowview("Job_Type") = "1"
            oDatarowview("Job_From_Date") = oDatarowview("Job_One_Date")
            oDatarowview("Job_To_Date") = oDatarowview("Job_One_Date")
        End If

        SetLanJobType(0, oDatarowview("Job_Type"))
    End Sub

    Private Sub cmdCancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCancel.Click
        Me.Close()
    End Sub

    Private Sub rdoOne_Time_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoOne_Time.CheckedChanged
        Me.cmdRecurring.Enabled = Not Me.rdoOne_Time.Checked
    End Sub

    Private Sub rdoRecurring_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rdoRecurring.CheckedChanged
        txtJob_One_Date.Enabled = Not rdoRecurring.Checked
        TxtJob_One_Time.Enabled = Not rdoRecurring.Checked
    End Sub

    Private Sub cmdPath_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPath.Click
        If (Me.OpenFileDialog1.ShowDialog = System.Windows.Forms.DialogResult.OK) Then
            Me.txtExecution_Path.Text = Me.OpenFileDialog1.FileName
        End If
    End Sub

End Class
