Imports System
Imports System.Drawing
Imports System.Threading
Imports System.Windows.Forms

''' <summary>Progress context passed to work running on the background thread.</summary>
Public Class UpdateProgressContext
    Friend OwnerForm As frmUpdateProgress

    Public ReadOnly Property Token As CancellationToken
        Get
            Return OwnerForm.CancellationTokenSource.Token
        End Get
    End Property

    ''' <summary>Updates the status text and progress bar. Pass a negative percent for marquee.</summary>
    Public Sub Report(ByVal status As String, ByVal percent As Integer)
        OwnerForm.PostReport(status, percent)
    End Sub
End Class

''' <summary>
''' Small modal progress dialog that runs a long-running delegate on a background thread,
''' marshals progress updates to the UI thread and supports cancellation.
''' </summary>
Public Class frmUpdateProgress
    Inherits Form

    Public Delegate Function WorkHandler(ByVal context As UpdateProgressContext) As Object

    Private _work As WorkHandler
    Private _cts As New CancellationTokenSource()
    Private _context As UpdateProgressContext
    Private _thread As Thread
    Private _completed As Boolean
    Private _resultValue As Object
    Private _errorInfo As Exception
    Private _pendingStatus As String
    Private _pendingPercent As Integer
    Private _hasPendingReport As Boolean

    Private lblStatus As Label
    Private barProgress As ProgressBar
    Private btnCancel As Button

    Friend ReadOnly Property CancellationTokenSource As CancellationTokenSource
        Get
            Return _cts
        End Get
    End Property

    Public ReadOnly Property ResultValue As Object
        Get
            Return _resultValue
        End Get
    End Property

    Public ReadOnly Property ErrorInfo As Exception
        Get
            Return _errorInfo
        End Get
    End Property

    Public ReadOnly Property WasCancelled As Boolean
        Get
            Return _completed AndAlso _resultValue Is Nothing AndAlso _errorInfo Is Nothing
        End Get
    End Property

    Public Sub New(ByVal title As String, ByVal initialStatus As String, ByVal work As WorkHandler)
        If work Is Nothing Then
            Throw New ArgumentNullException("work")
        End If

        Me.Text = title
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ControlBox = False
        Me.ShowInTaskbar = False
        Me.ClientSize = New Size(440, 132)
        Me.Font = SystemFonts.MessageBoxFont
        Me.AutoScaleMode = AutoScaleMode.Font

        lblStatus = New Label()
        lblStatus.AutoSize = False
        lblStatus.Location = New Point(16, 14)
        lblStatus.Size = New Size(408, 46)
        lblStatus.Text = initialStatus
        lblStatus.AutoEllipsis = True
        Me.Controls.Add(lblStatus)

        barProgress = New ProgressBar()
        barProgress.Location = New Point(16, 66)
        barProgress.Size = New Size(408, 20)
        barProgress.Minimum = 0
        barProgress.Maximum = 100
        barProgress.Style = ProgressBarStyle.Marquee
        Me.Controls.Add(barProgress)

        btnCancel = New Button()
        btnCancel.Text = "Hủy"
        btnCancel.Size = New Size(90, 28)
        btnCancel.Location = New Point(334, 96)
        btnCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
        Me.Controls.Add(btnCancel)
        Me.CancelButton = btnCancel

        _work = work
    End Sub

    ''' <summary>
    ''' Shows the dialog modally, runs the work delegate and returns its result.
    ''' Returns Nothing when the user cancelled. Throws the work exception on failure.
    ''' </summary>
    Public Shared Function Execute(ByVal owner As IWin32Window, _
                                   ByVal title As String, _
                                   ByVal initialStatus As String, _
                                   ByVal work As WorkHandler, _
                                   ByRef cancelled As Boolean) As Object
        cancelled = False
        Using dlg As New frmUpdateProgress(title, initialStatus, work)
            dlg.ShowDialog(owner)
            cancelled = dlg.WasCancelled
            If dlg.ErrorInfo IsNot Nothing Then
                Throw dlg.ErrorInfo
            End If
            Return dlg.ResultValue
        End Using
    End Function

    Protected Overrides Sub OnShown(ByVal e As EventArgs)
        MyBase.OnShown(e)
        _context = New UpdateProgressContext()
        _context.OwnerForm = Me
        _thread = New Thread(AddressOf RunWork)
        _thread.IsBackground = True
        _thread.Name = "JobSchedulesUpdate"
        _thread.Start()
    End Sub

    Private Sub RunWork()
        Try
            _resultValue = _work(_context)
        Catch ex As OperationCanceledException
            ' User cancelled: leave result and error empty.
        Catch ex As Exception
            If _cts.IsCancellationRequested Then
                ' An abort caused by cancellation can surface as a WebException or IOException.
            Else
                _errorInfo = ex
            End If
        Finally
            _completed = True
            Try
                If Not Me.IsDisposed AndAlso Me.IsHandleCreated Then
                    Me.BeginInvoke(New MethodInvoker(AddressOf FinishWork))
                End If
            Catch
            End Try
        End Try
    End Sub

    Private Sub FinishWork()
        If Me.IsDisposed Then
            Return
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _completed OrElse _cts.IsCancellationRequested Then
            Return
        End If
        btnCancel.Enabled = False
        lblStatus.Text = "Đang hủy..."
        Try
            _cts.Cancel()
        Catch
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(ByVal e As FormClosingEventArgs)
        If Not _completed AndAlso e.CloseReason = CloseReason.UserClosing Then
            e.Cancel = True
            btnCancel_Click(btnCancel, EventArgs.Empty)
            Return
        End If
        If Not _completed AndAlso e.CloseReason <> CloseReason.UserClosing Then
            ' Windows is shutting down or the owner is closing: let the worker finish quickly.
            Try
                _cts.Cancel()
            Catch
            End Try
        End If
        MyBase.OnFormClosing(e)
    End Sub

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            Try
                _cts.Dispose()
            Catch
            End Try
        End If
        MyBase.Dispose(disposing)
    End Sub

    Friend Sub PostReport(ByVal status As String, ByVal percent As Integer)
        ' Called from the worker thread.
        SyncLock Me
            _pendingStatus = status
            _pendingPercent = percent
            _hasPendingReport = True
        End SyncLock

        If Me.IsDisposed OrElse Not Me.IsHandleCreated Then
            Return
        End If
        Try
            Me.BeginInvoke(New MethodInvoker(AddressOf ApplyPendingReport))
        Catch
        End Try
    End Sub

    Private Sub ApplyPendingReport()
        If Me.IsDisposed Then
            Return
        End If
        Dim status As String
        Dim percent As Integer
        Dim hasReport As Boolean
        SyncLock Me
            status = _pendingStatus
            percent = _pendingPercent
            hasReport = _hasPendingReport
            _hasPendingReport = False
        End SyncLock
        If Not hasReport Then
            Return
        End If

        If status IsNot Nothing Then
            lblStatus.Text = status
        End If
        If percent < 0 Then
            If barProgress.Style <> ProgressBarStyle.Marquee Then
                barProgress.Style = ProgressBarStyle.Marquee
            End If
        Else
            If barProgress.Style <> ProgressBarStyle.Continuous Then
                barProgress.Style = ProgressBarStyle.Continuous
            End If
            Dim value As Integer = Math.Max(0, Math.Min(100, percent))
            barProgress.Value = value
        End If
    End Sub
End Class
