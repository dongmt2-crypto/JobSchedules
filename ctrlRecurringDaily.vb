Public Class ctrlRecurringDaily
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
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents nmrDay As System.Windows.Forms.NumericUpDown
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.nmrDay = New System.Windows.Forms.NumericUpDown
        CType(Me.nmrDay, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(144, 16)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(36, 16)
        Me.Label3.TabIndex = 46
        Me.Label3.Tag = "L018"
        Me.Label3.Text = "day(s)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(16, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(33, 16)
        Me.Label4.TabIndex = 45
        Me.Label4.Tag = "L017"
        Me.Label4.Text = "Every"
        '
        'nmrDay
        '
        Me.nmrDay.Location = New System.Drawing.Point(72, 16)
        Me.nmrDay.Maximum = New Decimal(New Integer() {31, 0, 0, 0})
        Me.nmrDay.Name = "nmrDay"
        Me.nmrDay.Size = New System.Drawing.Size(64, 20)
        Me.nmrDay.TabIndex = 0
        Me.nmrDay.Tag = "FN"
        '
        'ctrlRecurringDaily
        '
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.nmrDay)
        Me.Name = "ctrlRecurringDaily"
        Me.Size = New System.Drawing.Size(384, 80)
        CType(Me.nmrDay, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    Public Property Daily_Frequency() As Integer
        Get
            Return Me.nmrDay.Value
        End Get
        Set(ByVal Value As Integer)
            Me.nmrDay.Value = IIf(IsDBNull(Value), 0, Value)
        End Set
    End Property
End Class
