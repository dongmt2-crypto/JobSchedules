Imports System
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Threading
Imports System.Windows.Forms

''' <summary>
''' User-facing update workflow: check manifest, ask for consent, download with progress,
''' verify and hand off to the installer or portable updater.
''' </summary>
Public Module UpdateManager
    Private Const UpdateTitle As String = "Cập nhật"

    Public Sub Run(ByVal owner As Form)
        Dim currentVersion As Version = UpdateService.GetCurrentVersion()
        Dim manifestUrl As String = UpdateService.GetManifestUrl()
        Dim manifest As UpdateManifest = Nothing
        Dim cancelled As Boolean = False
        Dim checkError As Exception = Nothing

        Try
            Dim result As Object = frmUpdateProgress.Execute( _
                owner, _
                "Kiểm tra cập nhật", _
                "Đang kiểm tra phiên bản mới trên máy chủ...", _
                Function(ctx As UpdateProgressContext) As Object
                    ctx.Report("Đang kiểm tra phiên bản mới trên máy chủ...", -1)
                    Return UpdateService.FetchManifest(manifestUrl, ctx.Token)
                End Function, _
                cancelled)
            manifest = TryCast(result, UpdateManifest)
        Catch ex As Exception
            checkError = ex
        End Try

        If cancelled Then
            Return
        End If
        If checkError IsNot Nothing Then
            MessageBox.Show(owner, _
                "Không thể kiểm tra cập nhật." & Environment.NewLine & Environment.NewLine & checkError.Message, _
                UpdateTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If manifest Is Nothing Then
            Return
        End If

        If Not UpdateService.IsNewer(manifest.ParsedVersion, currentVersion) Then
            MessageBox.Show(owner, _
                "Bạn đang sử dụng phiên bản mới nhất (" & UpdateService.FormatVersion(currentVersion) & ").", _
                UpdateTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim appDir As String = Application.StartupPath
        Dim appPath As String = Application.ExecutablePath
        Dim isPortable As Boolean = UpdateService.IsPortableInstall(appDir)
        Dim usePortable As Boolean = isPortable
        Dim portableFallback As Boolean = False
        If isPortable AndAlso (manifest.PortableUrl Is Nothing OrElse Not UpdateService.IsWritableDirectory(appDir)) Then
            usePortable = False
            portableFallback = True
        End If

        Dim newVersionText As String = UpdateService.FormatVersion(manifest.ParsedVersion)
        Dim currentVersionText As String = UpdateService.FormatVersion(currentVersion)
        Dim prompt As New StringBuilder()
        prompt.AppendLine("Đã có phiên bản mới " & newVersionText & " (phiên bản hiện tại " & currentVersionText & ").")
        prompt.AppendLine()
        If usePortable Then
            prompt.AppendLine("Cách cập nhật: bản portable (tải gói ZIP, cập nhật tại thư mục hiện tại và mở lại đúng bản mới).")
        Else
            prompt.AppendLine("Cách cập nhật: bộ cài đặt (tải và cài bản mới, sau đó mở bản đã cài).")
        End If
        If portableFallback Then
            prompt.AppendLine("Thư mục portable hiện tại không ghi được hoặc gói portable không có sẵn, nên sẽ dùng bộ cài đặt.")
        End If
        If Not String.IsNullOrEmpty(manifest.Notes) Then
            prompt.AppendLine()
            prompt.AppendLine("Thông tin bản mới:")
            prompt.AppendLine(manifest.Notes)
        End If
        prompt.AppendLine()
        prompt.Append("Bạn có muốn tải và cập nhật ngay không?")

        Dim answer As DialogResult = MessageBox.Show(owner, prompt.ToString(), UpdateTitle, _
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
        If answer <> DialogResult.Yes Then
            Return
        End If

        Dim package As UpdateManifest
        Dim destination As String
        If usePortable Then
            package = UpdateService.SelectPortablePackage(manifest)
            destination = UpdateService.GetPortableDownloadPath(manifest)
        Else
            package = manifest
            destination = UpdateService.GetInstallerDownloadPath(manifest)
        End If
        If package Is Nothing Then
            MessageBox.Show(owner, "Tệp cập nhật không có gói phù hợp để cài đặt.", UpdateTitle, _
                MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim downloadError As Exception = Nothing
        cancelled = False
        Try
            frmUpdateProgress.Execute( _
                owner, _
                "Tải bản cập nhật", _
                "Đang tải bản cập nhật " & newVersionText & "...", _
                Function(ctx As UpdateProgressContext) As Object
                    Dim lastPercent As Integer = -1
                    Dim lastTick As Integer = Environment.TickCount
                    ctx.Report("Đang tải bản cập nhật " & newVersionText & "...", 0)
                    UpdateService.DownloadAndVerify(package, destination, _
                        Sub(received As Long, total As Long?)
                            Dim percent As Integer = -1
                            If total.HasValue AndAlso total.Value > 0 Then
                                percent = CInt(Math.Floor(received * 100.0 / CDbl(total.Value)))
                                If percent > 100 Then
                                    percent = 100
                                End If
                            End If
                            Dim now As Integer = Environment.TickCount
                            Dim shouldReport As Boolean
                            If percent >= 0 Then
                                shouldReport = (percent = 100) OrElse (percent <> lastPercent AndAlso (now - lastTick) >= 100)
                            Else
                                shouldReport = (now - lastTick) >= 250
                            End If
                            If shouldReport Then
                                lastPercent = percent
                                lastTick = now
                                If percent >= 0 Then
                                    ctx.Report("Đang tải bản cập nhật " & newVersionText & "... " & percent.ToString(CultureInfo.InvariantCulture) & "% (" & FormatSize(received) & " / " & FormatSize(total.Value) & ")", percent)
                                Else
                                    ctx.Report("Đang tải bản cập nhật " & newVersionText & "... " & FormatSize(received), -1)
                                End If
                            End If
                        End Sub, ctx.Token)
                    ctx.Report("Đã tải xong, đang kiểm tra tệp...", 100)
                    Return True
                End Function, _
                cancelled)
        Catch ex As Exception
            downloadError = ex
        End Try

        If cancelled Then
            Return
        End If
        If downloadError IsNot Nothing Then
            MessageBox.Show(owner, _
                "Tải bản cập nhật thất bại." & Environment.NewLine & Environment.NewLine & downloadError.Message, _
                UpdateTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If usePortable Then
                UpdateService.StartPortableUpdateAndRestart(destination, appPath, Process.GetCurrentProcess().Id)
            Else
                Dim relaunchPath As String = If(portableFallback, String.Empty, appPath)
                UpdateService.StartInstallerAndRestart(destination, relaunchPath)
            End If
        Catch ex As Exception
            MessageBox.Show(owner, _
                "Không thể bắt đầu cài đặt bản cập nhật." & Environment.NewLine & Environment.NewLine & ex.Message, _
                UpdateTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End Try

        MessageBox.Show(owner, _
            "Ứng dụng sẽ đóng để hoàn tất cập nhật lên phiên bản " & newVersionText & " và tự khởi động lại.", _
            UpdateTitle, MessageBoxButtons.OK, MessageBoxIcon.Information)
        owner.Close()
    End Sub

    Private Function FormatSize(ByVal bytes As Long) As String
        If bytes >= 1073741824L Then
            Return (bytes / 1073741824.0).ToString("0.00", CultureInfo.InvariantCulture) & " GB"
        End If
        If bytes >= 1048576L Then
            Return (bytes / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) & " MB"
        End If
        If bytes >= 1024L Then
            Return (bytes / 1024.0).ToString("0.0", CultureInfo.InvariantCulture) & " KB"
        End If
        Return bytes.ToString(CultureInfo.InvariantCulture) & " B"
    End Function
End Module
