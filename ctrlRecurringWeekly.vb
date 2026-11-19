Public Class ctrlRecurringWeekly
    Inherits System.Windows.Forms.UserControl

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'UserControl overrides dispose to clean up the component list.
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
    Friend WithEvents nmrWeekly_Frequency As System.Windows.Forms.NumericUpDown
    Friend WithEvents chkMon As System.Windows.Forms.CheckBox
    Friend WithEvents chkTue As System.Windows.Forms.CheckBox
    Friend WithEvents chkWed As System.Windows.Forms.CheckBox
    Friend WithEvents chkThur As System.Windows.Forms.CheckBox
    Friend WithEvents chkFri As System.Windows.Forms.CheckBox
    Friend WithEvents ChkSat As System.Windows.Forms.CheckBox
    Friend WithEvents chkSun As System.Windows.Forms.CheckBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.nmrWeekly_Frequency = New System.Windows.Forms.NumericUpDown
        Me.chkMon = New System.Windows.Forms.CheckBox
        Me.chkTue = New System.Windows.Forms.CheckBox
        Me.chkWed = New System.Windows.Forms.CheckBox
        Me.chkThur = New System.Windows.Forms.CheckBox
        Me.chkFri = New System.Windows.Forms.CheckBox
        Me.ChkSat = New System.Windows.Forms.CheckBox
        Me.chkSun = New System.Windows.Forms.CheckBox
        CType(Me.nmrWeekly_Frequency, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(144, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 16)
        Me.Label1.TabIndex = 43
        Me.Label1.Tag = "L023"
        Me.Label1.Text = "week(s) on:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 16)
        Me.Label2.TabIndex = 42
        Me.Label2.Tag = "L022"
        Me.Label2.Text = "Every"
        '
        'nmrWeekly_Frequency
        '
        Me.nmrWeekly_Frequency.Location = New System.Drawing.Point(72, 14)
        Me.nmrWeekly_Frequency.Maximum = New Decimal(New Integer() {55, 0, 0, 0})
        Me.nmrWeekly_Frequency.Name = "nmrWeekly_Frequency"
        Me.nmrWeekly_Frequency.Size = New System.Drawing.Size(64, 20)
        Me.nmrWeekly_Frequency.TabIndex = 0
        '
        'chkMon
        '
        Me.chkMon.Location = New System.Drawing.Point(72, 40)
        Me.chkMon.Name = "chkMon"
        Me.chkMon.Size = New System.Drawing.Size(52, 24)
        Me.chkMon.TabIndex = 1
        Me.chkMon.Tag = "L024"
        Me.chkMon.Text = "Mon"
        '
        'chkTue
        '
        Me.chkTue.Location = New System.Drawing.Point(152, 40)
        Me.chkTue.Name = "chkTue"
        Me.chkTue.Size = New System.Drawing.Size(52, 24)
        Me.chkTue.TabIndex = 2
        Me.chkTue.Tag = "L025"
        Me.chkTue.Text = "Tue"
        '
        'chkWed
        '
        Me.chkWed.Location = New System.Drawing.Point(240, 40)
        Me.chkWed.Name = "chkWed"
        Me.chkWed.Size = New System.Drawing.Size(52, 24)
        Me.chkWed.TabIndex = 3
        Me.chkWed.Tag = "L026"
        Me.chkWed.Text = "Wed"
        '
        'chkThur
        '
        Me.chkThur.Location = New System.Drawing.Point(320, 40)
        Me.chkThur.Name = "chkThur"
        Me.chkThur.Size = New System.Drawing.Size(52, 24)
        Me.chkThur.TabIndex = 4
        Me.chkThur.Tag = "L027"
        Me.chkThur.Text = "Thur"
        '
        'chkFri
        '
        Me.chkFri.Location = New System.Drawing.Point(72, 64)
        Me.chkFri.Name = "chkFri"
        Me.chkFri.Size = New System.Drawing.Size(52, 24)
        Me.chkFri.TabIndex = 5
        Me.chkFri.Tag = "L028"
        Me.chkFri.Text = "Fri"
        '
        'ChkSat
        '
        Me.ChkSat.Location = New System.Drawing.Point(152, 64)
        Me.ChkSat.Name = "ChkSat"
        Me.ChkSat.Size = New System.Drawing.Size(52, 24)
        Me.ChkSat.TabIndex = 6
        Me.ChkSat.Tag = "L029"
        Me.ChkSat.Text = "Sat"
        '
        'chkSun
        '
        Me.chkSun.Location = New System.Drawing.Point(240, 64)
        Me.chkSun.Name = "chkSun"
        Me.chkSun.Size = New System.Drawing.Size(52, 24)
        Me.chkSun.TabIndex = 7
        Me.chkSun.Tag = "L030"
        Me.chkSun.Text = "Sun"
        '
        'ctrlRecurringWeekly
        '
        Me.Controls.Add(Me.chkSun)
        Me.Controls.Add(Me.ChkSat)
        Me.Controls.Add(Me.chkFri)
        Me.Controls.Add(Me.chkThur)
        Me.Controls.Add(Me.chkWed)
        Me.Controls.Add(Me.chkTue)
        Me.Controls.Add(Me.chkMon)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.nmrWeekly_Frequency)
        Me.Name = "ctrlRecurringWeekly"
        Me.Size = New System.Drawing.Size(424, 88)
        CType(Me.nmrWeekly_Frequency, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Public Property Weekly_Frequency() As Decimal
        Get
            Return Me.nmrWeekly_Frequency.Value
        End Get
        Set(ByVal Value As Decimal)
            Me.nmrWeekly_Frequency.Value = IIf(IsDBNull(Value), 0, Value)
        End Set
    End Property

    Public Property Weekly_Days() As String
        Get
            Return GetWeekly_Days()
        End Get
        Set(ByVal Value As String)
            SetWeekly_Days(IIf(IsDBNull(Value), "0000000", Value))
        End Set
    End Property

    Private Function GetWeekly_Days() As String
        Dim result As String = ""
        result += IIf(Me.chkMon.Checked, "1", "0")
        result += IIf(Me.chkTue.Checked, "1", "0")
        result += IIf(Me.chkWed.Checked, "1", "0")
        result += IIf(Me.chkThur.Checked, "1", "0")
        result += IIf(Me.chkFri.Checked, "1", "0")
        result += IIf(Me.ChkSat.Checked, "1", "0")
        result += IIf(Me.chkSun.Checked, "1", "0")
        Return result
    End Function

    Private Sub SetWeekly_Days(ByVal input As String)
        Me.chkMon.Checked = IIf(input.Chars(0) = "1", True, False)
        Me.chkTue.Checked = IIf(input.Chars(1) = "1", True, False)
        Me.chkWed.Checked = IIf(input.Chars(2) = "1", True, False)
        Me.chkThur.Checked = IIf(input.Chars(3) = "1", True, False)
        Me.chkFri.Checked = IIf(input.Chars(4) = "1", True, False)
        Me.ChkSat.Checked = IIf(input.Chars(5) = "1", True, False)
        Me.chkSun.Checked = IIf(input.Chars(6) = "1", True, False)
    End Sub

    Private Sub ctrlRecurringWeekly_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
