Public Class ctrlRecurringMonthly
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
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents nmrMonthly_Day As System.Windows.Forms.NumericUpDown
    Friend WithEvents nmrMonthly_Frequency As System.Windows.Forms.NumericUpDown
    Friend WithEvents Label2 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label
        Me.nmrMonthly_Day = New System.Windows.Forms.NumericUpDown
        Me.nmrMonthly_Frequency = New System.Windows.Forms.NumericUpDown
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        CType(Me.nmrMonthly_Day, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nmrMonthly_Frequency, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(144, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(44, 16)
        Me.Label1.TabIndex = 43
        Me.Label1.Tag = "L020"
        Me.Label1.Text = "of every"
        '
        'nmrMonthly_Day
        '
        Me.nmrMonthly_Day.Location = New System.Drawing.Point(72, 18)
        Me.nmrMonthly_Day.Maximum = New Decimal(New Integer() {31, 0, 0, 0})
        Me.nmrMonthly_Day.Name = "nmrMonthly_Day"
        Me.nmrMonthly_Day.Size = New System.Drawing.Size(64, 20)
        Me.nmrMonthly_Day.TabIndex = 0
        Me.nmrMonthly_Day.Tag = "FN"
        '
        'nmrMonthly_Frequency
        '
        Me.nmrMonthly_Frequency.Location = New System.Drawing.Point(208, 18)
        Me.nmrMonthly_Frequency.Maximum = New Decimal(New Integer() {12, 0, 0, 0})
        Me.nmrMonthly_Frequency.Name = "nmrMonthly_Frequency"
        Me.nmrMonthly_Frequency.Size = New System.Drawing.Size(64, 20)
        Me.nmrMonthly_Frequency.TabIndex = 1
        Me.nmrMonthly_Frequency.Tag = "FN"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(288, 20)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(49, 16)
        Me.Label3.TabIndex = 45
        Me.Label3.Tag = "L021"
        Me.Label3.Text = "month(s)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 20)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(24, 16)
        Me.Label2.TabIndex = 46
        Me.Label2.Tag = "L019"
        Me.Label2.Text = "Day"
        '
        'ctrlRecurringMonthly
        '
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.nmrMonthly_Frequency)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.nmrMonthly_Day)
        Me.Name = "ctrlRecurringMonthly"
        Me.Size = New System.Drawing.Size(416, 72)
        CType(Me.nmrMonthly_Day, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nmrMonthly_Frequency, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub ctrlRecurringMonthly_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
