Imports System
Imports System.Configuration
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Reflection
Imports System.Runtime.Serialization
Imports System.Runtime.Serialization.Json
Imports System.Security.Cryptography
Imports System.Text
Imports System.Threading

''' <summary>Manifest returned by the update server (update.json).</summary>
<DataContract()> _
Friend Class UpdateManifestDto
    <DataMember(Name:="version")> Public Version As String
    <DataMember(Name:="url")> Public Url As String
    <DataMember(Name:="downloadUrl")> Public DownloadUrl As String
    <DataMember(Name:="sha256")> Public Sha256 As String
    <DataMember(Name:="notes")> Public Notes As String
    <DataMember(Name:="portableUrl")> Public PortableUrl As String
    <DataMember(Name:="portable_url")> Public PortableUrlAlt As String
    <DataMember(Name:="portableSha256")> Public PortableSha256 As String
    <DataMember(Name:="portable_sha256")> Public PortableSha256Alt As String
End Class

''' <summary>Validated update manifest.</summary>
Public Class UpdateManifest
    Public Property VersionText As String
    Public Property ParsedVersion As Version
    Public Property DownloadUrl As Uri
    Public Property Sha256 As String
    Public Property Notes As String
    Public Property PortableUrl As Uri
    Public Property PortableSha256 As String
End Class

''' <summary>
''' Checks update.json on the server, downloads the installer or portable ZIP,
''' verifies its SHA-256 and hands off to a hidden helper that replaces the running app.
''' </summary>
''' <remarks>
''' The manifest is a small JSON document, for example:
''' <code>
''' {
'''   "version": "2.0.1",
'''   "url": "https://github.com/dongmt2-crypto/JobSchedules/releases/download/v2.0.1/JobSchedules-Setup-2.0.1.exe",
'''   "sha256": "…64 hex characters…",
'''   "notes": "What changed in this release.",
'''   "portableUrl": "https://github.com/dongmt2-crypto/JobSchedules/releases/download/v2.0.1/JobSchedules-2.0.1-portable.zip",
'''   "portableSha256": "…64 hex characters…"
''' }
''' </code>
''' A portable build (no unins000.exe next to the executable) updates in place from the
''' portable ZIP when the manifest provides one, keeping database\data.xml. Otherwise it
''' falls back to the installer and starts the newly installed copy.
''' The default manifest location can be overridden with the UpdateUrl appSetting in
''' MyJobSchedules.exe.config or the JOBSCHEDULES_UPDATE_URL environment variable.
''' </remarks>
Public Module UpdateService
    Public Const DefaultManifestUrl As String = _
        "https://raw.githubusercontent.com/dongmt2-crypto/JobSchedules/main/update.json"

    ' Must match AppId in installer\JobSchedules.iss (without the leading brace).
    Private Const UninstallKeyId As String = "{4A0C6F52-9B7E-4D3A-8F61-7C2E5D9A1B34}_is1"
    Private Const ExeName As String = "MyJobSchedules.exe"
    Private Const UpdateFolderName As String = "JobSchedulesUpdate"

    Public Function GetManifestUrl() As String
        Dim envUrl As String = Environment.GetEnvironmentVariable("JOBSCHEDULES_UPDATE_URL")
        If Not String.IsNullOrWhiteSpace(envUrl) Then
            Return envUrl.Trim()
        End If

        Try
            Dim configured As String = ConfigurationManager.AppSettings("UpdateUrl")
            If Not String.IsNullOrWhiteSpace(configured) Then
                Return configured.Trim()
            End If
        Catch
            ' Missing or broken config file: fall back to the built-in URL.
        End Try

        Return DefaultManifestUrl
    End Function

    Public Function GetCurrentVersion() As Version
        Dim assembly As Assembly = Assembly.GetExecutingAssembly()
        Try
            Dim info As AssemblyInformationalVersionAttribute = _
                TryCast(Attribute.GetCustomAttribute(assembly, GetType(AssemblyInformationalVersionAttribute)), _
                        AssemblyInformationalVersionAttribute)
            If info IsNot Nothing Then
                Dim parsed As Version = Nothing
                If TryParseVersion(info.InformationalVersion, parsed) Then
                    Return parsed
                End If
            End If
        Catch
        End Try

        Dim nameVersion As Version = assembly.GetName().Version
        If nameVersion Is Nothing Then
            Return New Version(1, 0, 0, 0)
        End If
        Return New Version(nameVersion.Major, nameVersion.Minor, Math.Max(0, nameVersion.Build), Math.Max(0, nameVersion.Revision))
    End Function

    ''' <summary>
    ''' Parses versions such as "2.0.0", "v2.0.1-beta" or "2.0.0+build" into a normalized
    ''' four-part Version, so "2.0" and "2.0.0.0" compare as equal.
    ''' </summary>
    Public Function TryParseVersion(ByVal text As String, ByRef version As Version) As Boolean
        version = Nothing
        If String.IsNullOrWhiteSpace(text) Then
            Return False
        End If

        Dim value As String = text.Trim()
        If value.StartsWith("v", StringComparison.OrdinalIgnoreCase) Then
            value = value.Substring(1)
        End If

        Dim suffix As Integer = value.IndexOfAny(New Char() {"-"c, "+"c, " "c})
        If suffix >= 0 Then
            value = value.Substring(0, suffix)
        End If

        Dim parts() As String = value.Split("."c)
        If parts.Length < 1 OrElse parts.Length > 4 Then
            Return False
        End If

        Dim numbers(3) As Integer
        For i As Integer = 0 To parts.Length - 1
            Dim number As Integer
            If Not Integer.TryParse(parts(i), NumberStyles.None, CultureInfo.InvariantCulture, number) OrElse number < 0 Then
                Return False
            End If
            numbers(i) = number
        Next

        version = New Version(numbers(0), numbers(1), numbers(2), numbers(3))
        Return True
    End Function

    Public Function IsNewer(ByVal candidate As Version, ByVal current As Version) As Boolean
        Return candidate IsNot Nothing AndAlso current IsNot Nothing AndAlso candidate > current
    End Function

    Public Function FormatVersion(ByVal version As Version) As String
        If version Is Nothing Then
            Return String.Empty
        End If
        If version.Revision > 0 Then
            Return version.ToString(4)
        End If
        Return version.ToString(3)
    End Function

    Public Function FetchManifest(ByVal manifestUrl As String, ByVal token As CancellationToken) As UpdateManifest
        EnsureTls()
        token.ThrowIfCancellationRequested()

        Dim manifestUri As Uri = Nothing
        If Not Uri.TryCreate(manifestUrl, UriKind.Absolute, manifestUri) OrElse _
           (manifestUri.Scheme <> Uri.UriSchemeHttps AndAlso manifestUri.Scheme <> Uri.UriSchemeHttp) Then
            Throw New InvalidOperationException("Địa chỉ cập nhật phải là URL http(s) tuyệt đối: " & manifestUrl)
        End If

        Dim request As HttpWebRequest = DirectCast(WebRequest.Create(manifestUri), HttpWebRequest)
        request.Method = "GET"
        request.UserAgent = "JobSchedules-Updater/1.0"
        request.Accept = "application/json"
        request.Timeout = 30000
        request.ReadWriteTimeout = 30000
        request.AllowAutoRedirect = True
        request.CachePolicy = New System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore)

        Using registration As CancellationTokenRegistration = token.Register(AddressOf AbortRequest, request)
            Try
                Using response As WebResponse = request.GetResponse()
                    Using reader As New StreamReader(response.GetResponseStream(), Encoding.UTF8)
                        Dim json As String = reader.ReadToEnd()
                        Return ParseManifest(json, manifestUri)
                    End Using
                End Using
            Catch ex As WebException
                If token.IsCancellationRequested Then
                    Throw New OperationCanceledException(token)
                End If
                Throw New InvalidOperationException(DescribeWebException(ex), ex)
            End Try
        End Using
    End Function

    Public Function ParseManifest(ByVal json As String, ByVal manifestUri As Uri) As UpdateManifest
        If manifestUri Is Nothing Then
            Throw New ArgumentNullException("manifestUri")
        End If
        If String.IsNullOrWhiteSpace(json) Then
            Throw New InvalidDataException("Tệp cập nhật (update.json) rỗng.")
        End If

        Dim dto As UpdateManifestDto
        Try
            Dim serializer As New DataContractJsonSerializer(GetType(UpdateManifestDto))
            Dim bytes() As Byte = Encoding.UTF8.GetBytes(json)
            Using stream As New MemoryStream(bytes)
                dto = TryCast(serializer.ReadObject(stream), UpdateManifestDto)
            End Using
        Catch ex As Exception
            Throw New InvalidDataException("Không đọc được tệp cập nhật (update.json): " & ex.Message, ex)
        End Try

        If dto Is Nothing Then
            Throw New InvalidDataException("Tệp cập nhật (update.json) không hợp lệ.")
        End If

        Dim parsedVersion As Version = Nothing
        If Not TryParseVersion(dto.Version, parsedVersion) Then
            Throw New InvalidDataException("Tệp cập nhật thiếu hoặc sai trường 'version'.")
        End If

        Dim rawUrl As String = FirstNonEmpty(dto.Url, dto.DownloadUrl)
        Dim downloadUri As Uri = Nothing
        If Not TryResolveHttpUri(manifestUri, rawUrl, downloadUri) Then
            Throw New InvalidDataException("Tệp cập nhật thiếu hoặc sai trường 'url'.")
        End If
        If manifestUri.Scheme = Uri.UriSchemeHttps AndAlso downloadUri.Scheme <> Uri.UriSchemeHttps Then
            Throw New InvalidDataException("Địa chỉ tải bản cập nhật phải dùng HTTPS.")
        End If

        Dim hash As String = NormalizeHash(dto.Sha256)
        If Not IsHexSha256(hash) Then
            Throw New InvalidDataException("Tệp cập nhật thiếu hoặc sai 'sha256' (cần 64 ký tự hex).")
        End If

        Dim portableUri As Uri = Nothing
        Dim portableHash As String = Nothing
        Dim rawPortableUrl As String = FirstNonEmpty(dto.PortableUrl, dto.PortableUrlAlt)
        If Not String.IsNullOrWhiteSpace(rawPortableUrl) Then
            If Not TryResolveHttpUri(manifestUri, rawPortableUrl, portableUri) Then
                Throw New InvalidDataException("Tệp cập nhật có 'portableUrl' không hợp lệ.")
            End If
            If manifestUri.Scheme = Uri.UriSchemeHttps AndAlso portableUri.Scheme <> Uri.UriSchemeHttps Then
                Throw New InvalidDataException("Địa chỉ tải bản portable phải dùng HTTPS.")
            End If
            portableHash = NormalizeHash(FirstNonEmpty(dto.PortableSha256, dto.PortableSha256Alt))
            If Not IsHexSha256(portableHash) Then
                Throw New InvalidDataException("Tệp cập nhật thiếu hoặc sai 'portableSha256' (cần 64 ký tự hex).")
            End If
        End If

        Return New UpdateManifest With {
            .VersionText = dto.Version.Trim(),
            .ParsedVersion = parsedVersion,
            .DownloadUrl = downloadUri,
            .Sha256 = hash,
            .Notes = If(dto.Notes, String.Empty).Trim(),
            .PortableUrl = portableUri,
            .PortableSha256 = portableHash
        }
    End Function

    ''' <summary>Returns a manifest describing only the portable ZIP package, or Nothing.</summary>
    Public Function SelectPortablePackage(ByVal manifest As UpdateManifest) As UpdateManifest
        If manifest Is Nothing Then
            Throw New ArgumentNullException("manifest")
        End If
        If manifest.PortableUrl Is Nothing Then
            Return Nothing
        End If
        Return New UpdateManifest With {
            .VersionText = manifest.VersionText,
            .ParsedVersion = manifest.ParsedVersion,
            .DownloadUrl = manifest.PortableUrl,
            .Sha256 = manifest.PortableSha256,
            .Notes = manifest.Notes
        }
    End Function

    Public Function GetWorkFolder() As String
        Dim folder As String = Path.Combine(Path.GetTempPath(), UpdateFolderName)
        Directory.CreateDirectory(folder)
        Return folder
    End Function

    Public Function GetInstallerDownloadPath(ByVal manifest As UpdateManifest) As String
        Return Path.Combine(GetWorkFolder(), "JobSchedules-Setup-" & FormatVersion(manifest.ParsedVersion) & ".exe")
    End Function

    Public Function GetPortableDownloadPath(ByVal manifest As UpdateManifest) As String
        Return Path.Combine(GetWorkFolder(), "JobSchedules-" & FormatVersion(manifest.ParsedVersion) & "-portable.zip")
    End Function

    ''' <summary>
    ''' True when the running executable is not next to an Inno Setup uninstaller, which means
    ''' it was unpacked from the portable ZIP rather than installed.
    ''' </summary>
    Public Function IsPortableInstall(ByVal appDirectory As String) As Boolean
        If String.IsNullOrWhiteSpace(appDirectory) OrElse Not Directory.Exists(appDirectory) Then
            Return False
        End If
        Return Not File.Exists(Path.Combine(appDirectory, "unins000.exe"))
    End Function

    ''' <summary>
    ''' Probes a directory by creating and deleting a small file. Portable updates need a
    ''' writable application folder; Program Files and read-only media do not qualify.
    ''' </summary>
    Public Function IsWritableDirectory(ByVal directoryPath As String) As Boolean
        If String.IsNullOrWhiteSpace(directoryPath) OrElse Not Directory.Exists(directoryPath) Then
            Return False
        End If

        Dim probe As String = Path.Combine(directoryPath, ".job-schedules-write-" & Guid.NewGuid().ToString("N") & ".tmp")
        Try
            Using stream As New FileStream(probe, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose)
            End Using
            Return True
        Catch
            Try
                If File.Exists(probe) Then
                    File.Delete(probe)
                End If
            Catch
                ' Best effort cleanup; the write probe already answered the question.
            End Try
            Return False
        End Try
    End Function

    ''' <summary>Downloads a package, reports progress and verifies its SHA-256 before keeping it.</summary>
    Public Sub DownloadAndVerify(ByVal manifest As UpdateManifest, _
                                 ByVal destinationPath As String, _
                                 ByVal onProgress As Action(Of Long, Long?), _
                                 ByVal token As CancellationToken)
        If manifest Is Nothing Then
            Throw New ArgumentNullException("manifest")
        End If
        If String.IsNullOrWhiteSpace(destinationPath) Then
            Throw New ArgumentException("Thiếu đường dẫn lưu bản cập nhật.", "destinationPath")
        End If
        EnsureTls()
        token.ThrowIfCancellationRequested()

        Dim targetDirectory As String = Path.GetDirectoryName(destinationPath)
        If Not String.IsNullOrEmpty(targetDirectory) Then
            Directory.CreateDirectory(targetDirectory)
        End If

        ' Reuse an already downloaded file that still matches the manifest hash.
        If File.Exists(destinationPath) Then
            Try
                If String.Equals(ComputeSha256(destinationPath), manifest.Sha256, StringComparison.OrdinalIgnoreCase) Then
                    Dim existingLength As Long = New FileInfo(destinationPath).Length
                    If onProgress IsNot Nothing Then
                        onProgress(existingLength, existingLength)
                    End If
                    Return
                End If
            Catch
                ' Re-download below.
            End Try
        End If

        Dim partPath As String = destinationPath & ".part"
        Try
            If File.Exists(partPath) Then
                File.Delete(partPath)
            End If

            Dim request As HttpWebRequest = DirectCast(WebRequest.Create(manifest.DownloadUrl), HttpWebRequest)
            request.Method = "GET"
            request.UserAgent = "JobSchedules-Updater/1.0"
            request.Timeout = 30000
            request.ReadWriteTimeout = 60000
            request.AllowAutoRedirect = True

            Using registration As CancellationTokenRegistration = token.Register(AddressOf AbortRequest, request)
                Using response As WebResponse = request.GetResponse()
                    Dim total As Long = response.ContentLength
                    Dim totalOrNothing As Long? = If(total > 0, CType(total, Long?), Nothing)

                    Using source As Stream = response.GetResponseStream()
                        Using destination As New FileStream(partPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920)
                            Dim buffer(81919) As Byte
                            Dim received As Long = 0
                            Dim read As Integer = source.Read(buffer, 0, buffer.Length)
                            While read > 0
                                token.ThrowIfCancellationRequested()
                                destination.Write(buffer, 0, read)
                                received += read
                                If onProgress IsNot Nothing Then
                                    onProgress(received, totalOrNothing)
                                End If
                                read = source.Read(buffer, 0, buffer.Length)
                            End While
                            destination.Flush()
                            token.ThrowIfCancellationRequested()
                            If onProgress IsNot Nothing Then
                                onProgress(received, If(totalOrNothing.HasValue, CType(received, Long?), Nothing))
                            End If
                        End Using
                    End Using
                End Using
            End Using

            Dim actual As String = ComputeSha256(partPath)
            If Not String.Equals(actual, manifest.Sha256, StringComparison.OrdinalIgnoreCase) Then
                Throw New InvalidDataException("Tệp tải về không khớp mã kiểm tra SHA-256.")
            End If
            File.Copy(partPath, destinationPath, True)
            Try
                File.Delete(partPath)
            Catch
            End Try
        Catch ex As WebException
            TryDelete(partPath)
            If token.IsCancellationRequested Then
                Throw New OperationCanceledException(token)
            End If
            Throw New InvalidOperationException(DescribeWebException(ex), ex)
        Catch
            TryDelete(partPath)
            Throw
        End Try
    End Sub

    Public Function ComputeSha256(ByVal filePath As String) As String
        Using stream As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920)
            Using sha As SHA256 = SHA256.Create()
                Dim hash() As Byte = sha.ComputeHash(stream)
                Return BitConverter.ToString(hash).Replace("-", String.Empty).ToLowerInvariant()
            End Using
        End Using
    End Function

    ''' <summary>
    ''' Starts a hidden helper that runs the downloaded installer silently, deletes the
    ''' temporary installer when it succeeds, and then launches the updated application.
    ''' The helper resolves the installed executable from the uninstall registry key so a
    ''' portable copy that was upgraded through the installer opens the newly installed
    ''' build instead of relaunching the old portable file. Pass an empty currentExePath
    ''' when the old portable executable must not be relaunched. The caller must close the
    ''' current app so its files are unlocked.
    ''' </summary>
    Public Sub StartInstallerAndRestart(ByVal installerPath As String, ByVal currentExePath As String)
        Dim logPath As String = Path.Combine(GetWorkFolder(), "update-error.log")
        Dim script As String = _
            "$ErrorActionPreference = 'SilentlyContinue'; " & _
            "$log = '" & EscapePowerShell(logPath) & "'; " & _
            "$installer = '" & EscapePowerShell(installerPath) & "'; " & _
            "$engineRunningBefore = @(Get-Process -Name 'MyJobSchedulesEngine' -ErrorAction SilentlyContinue).Count -gt 0; " & _
            "Start-Sleep -Milliseconds 1000; " & _
            "$p = Start-Process -FilePath $installer -ArgumentList '/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CLOSEAPPLICATIONS','/FORCECLOSEAPPLICATIONS' -Wait -PassThru; " & _
            "if ($p -and $p.ExitCode -eq 0) { " & _
            "Remove-Item -LiteralPath $installer -Force -ErrorAction SilentlyContinue; " & _
            "Start-Sleep -Milliseconds 500; " & _
            "$target = '" & EscapePowerShell(currentExePath) & "'; " & _
            "foreach ($key in @('HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\" & UninstallKeyId & "','HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\" & UninstallKeyId & "','HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\" & UninstallKeyId & "')) { " & _
            "if (-not $target -or -not (Test-Path -LiteralPath $target)) { " & _
            "$loc = (Get-ItemProperty -Path $key -ErrorAction SilentlyContinue).InstallLocation; " & _
            "if ($loc) { $candidate = Join-Path $loc '" & ExeName & "'; if (Test-Path -LiteralPath $candidate) { $target = $candidate } } } }; " & _
            "if (-not $target -or -not (Test-Path -LiteralPath $target)) { " & _
            "$candidate = Join-Path $env:LOCALAPPDATA 'Programs\Job Schedules\" & ExeName & "'; " & _
            "if (Test-Path -LiteralPath $candidate) { $target = $candidate } }; " & _
            "if ($target -and (Test-Path -LiteralPath $target)) { " & _
            "Start-Process -FilePath $target; " & _
            "$dir = Split-Path -Parent $target; " & _
            "if ($engineRunningBefore -and @(Get-Process -Name 'MyJobSchedulesEngine' -ErrorAction SilentlyContinue).Count -eq 0) { " & _
            "$engine = Join-Path $dir 'MyJobSchedulesEngine.exe'; if (Test-Path -LiteralPath $engine) { Start-Process -FilePath $engine } } " & _
            "} else { " & _
            "Add-Content -LiteralPath $log -Value ('Khong tim thay file sau khi cai dat: ' + $target) " & _
            "} " & _
            "} else { " & _
            "$code = if ($p) { $p.ExitCode } else { -1 }; " & _
            "Add-Content -LiteralPath $log -Value ('Bo cai dat tra ve ma loi ' + $code + ': ' + $installer); " & _
            "try { Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.MessageBox]::Show('Cập nhật không thành công (mã lỗi ' + $code + '). Vui lòng thử lại sau.', 'Cập nhật') } catch {} " & _
            "}"
        StartHiddenPowerShell(script)
    End Sub

    ''' <summary>
    ''' Starts a hidden helper that waits for the running portable app to exit, extracts the
    ''' verified portable ZIP over the app directory (never overwriting database\data.xml or
    ''' the error logs), removes the ZIP and relaunches the same executable, now the new
    ''' version. The caller must close the current app so its files are unlocked.
    ''' </summary>
    Public Sub StartPortableUpdateAndRestart(ByVal zipPath As String, ByVal appPath As String, ByVal processId As Integer)
        Dim logPath As String = Path.Combine(GetWorkFolder(), "update-error.log")
        Dim script As String = _
            "$ErrorActionPreference = 'Stop'; " & _
            "$log = '" & EscapePowerShell(logPath) & "'; " & _
            "try { " & _
            "for ($i = 0; $i -lt 120; $i++) { " & _
            "if (-not (Get-Process -Id " & processId.ToString(CultureInfo.InvariantCulture) & " -ErrorAction SilentlyContinue)) { break }; " & _
            "Start-Sleep -Milliseconds 500 }; " & _
            "Start-Sleep -Milliseconds 500; " & _
            "$zip = '" & EscapePowerShell(zipPath) & "'; " & _
            "$app = '" & EscapePowerShell(appPath) & "'; " & _
            "$dir = Split-Path -Parent $app; " & _
            "$dirPrefix = $dir.TrimEnd([char]'\') + '\'; " & _
            "$engineWasRunning = $false; " & _
            "foreach ($e in @(Get-Process -Name 'MyJobSchedulesEngine' -ErrorAction SilentlyContinue)) { " & _
            "try { $ep = $e.Path; if ($ep -and $ep.StartsWith($dirPrefix, [System.StringComparison]::OrdinalIgnoreCase)) { $engineWasRunning = $true; $e.Kill(); [void]$e.WaitForExit(3000) } } catch {} }; " & _
            "$stage = Join-Path (Split-Path -Parent $log) ('stage-' + [guid]::NewGuid().ToString('N')); " & _
            "try { " & _
            "Add-Type -AssemblyName System.IO.Compression.FileSystem; " & _
            "New-Item -ItemType Directory -Force -Path $stage | Out-Null; " & _
            "[System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $stage); " & _
            "foreach ($rel in @('database\data.xml','Errors_log.txt','update-error.log')) { " & _
            "$p = Join-Path $stage $rel; if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force } }; " & _
            "$ok = $true; " & _
            "Get-ChildItem -LiteralPath $stage -Recurse -Force | ForEach-Object { " & _
            "$rel = $_.FullName.Substring($stage.Length).TrimStart([char]'\'); " & _
            "$dest = Join-Path $dir $rel; " & _
            "if ($_.PSIsContainer) { " & _
            "New-Item -ItemType Directory -Force -Path $dest | Out-Null " & _
            "} else { " & _
            "$parent = Split-Path -Parent $dest; " & _
            "if (-not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Force -Path $parent | Out-Null }; " & _
            "$copied = $false; " & _
            "for ($try = 0; $try -lt 20 -and -not $copied; $try++) { " & _
            "try { Copy-Item -LiteralPath $_.FullName -Destination $dest -Force -ErrorAction Stop; $copied = $true } " & _
            "catch { Start-Sleep -Milliseconds 500 } }; " & _
            "if (-not $copied) { $ok = $false; Add-Content -LiteralPath (Join-Path $dir 'update-error.log') -Value ('Khong the ghi de: ' + $rel) } } }; " & _
            "if ($ok) { Remove-Item -LiteralPath $zip -Force -ErrorAction SilentlyContinue } " & _
            "} catch { " & _
            "$ok = $false; Add-Content -LiteralPath (Join-Path $dir 'update-error.log') -Value ('Cap nhat portable that bai: ' + $_.Exception.Message + ' (' + $zip + ')') " & _
            "} finally { " & _
            "Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue; " & _
            "if ($engineWasRunning) { $engine = Join-Path $dir 'MyJobSchedulesEngine.exe'; if (Test-Path -LiteralPath $engine) { Start-Process -FilePath $engine } }; " & _
            "Start-Process -FilePath $app " & _
            "} " & _
            "} catch { " & _
            "Add-Content -LiteralPath $log -Value ('Cap nhat portable that bai: ' + $_.Exception.Message); " & _
            "try { Start-Process -FilePath '" & EscapePowerShell(appPath) & "' } catch {} " & _
            "}"
        StartHiddenPowerShell(script)
    End Sub

    Private Sub StartHiddenPowerShell(ByVal script As String)
        Dim encoded As String = Convert.ToBase64String(Encoding.Unicode.GetBytes(script))
        Dim startInfo As New ProcessStartInfo()
        startInfo.FileName = "powershell.exe"
        startInfo.Arguments = "-NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -EncodedCommand " & encoded
        startInfo.UseShellExecute = False
        startInfo.CreateNoWindow = True
        startInfo.WindowStyle = ProcessWindowStyle.Hidden
        Process.Start(startInfo)
    End Sub

    Private Sub EnsureTls()
        ' GitHub requires TLS 1.2. The project targets .NET 4.0, whose reference
        ' assemblies do not define Tls12, so use the numeric value (3072 = Tls12).
        Try
            ServicePointManager.SecurityProtocol = CType(3072 Or 768 Or 192, SecurityProtocolType)
        Catch
            Try
                ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Catch
                ' Keep the runtime default (TLS 1.0 on very old systems).
            End Try
        End Try
    End Sub

    Private Sub AbortRequest(ByVal state As Object)
        Try
            DirectCast(state, HttpWebRequest).Abort()
        Catch
        End Try
    End Sub

    Private Function DescribeWebException(ByVal ex As WebException) As String
        If ex.Response IsNot Nothing Then
            Dim httpResponse As HttpWebResponse = TryCast(ex.Response, HttpWebResponse)
            If httpResponse IsNot Nothing Then
                Return "Máy chủ cập nhật trả về HTTP " & CInt(httpResponse.StatusCode).ToString(CultureInfo.InvariantCulture) & " (" & httpResponse.StatusDescription & ")."
            End If
        End If
        If ex.Status = WebExceptionStatus.NameResolutionFailure OrElse ex.Status = WebExceptionStatus.ConnectFailure Then
            Return "Không kết nối được tới máy chủ cập nhật. Vui lòng kiểm tra mạng và thử lại."
        End If
        If ex.Status = WebExceptionStatus.Timeout Then
            Return "Kết nối tới máy chủ cập nhật quá thời gian chờ."
        End If
        Return ex.Message
    End Function

    Private Function TryResolveHttpUri(ByVal baseUri As Uri, ByVal value As String, ByRef result As Uri) As Boolean
        result = Nothing
        If String.IsNullOrWhiteSpace(value) Then
            Return False
        End If
        If Not Uri.TryCreate(baseUri, value.Trim(), result) Then
            Return False
        End If
        Return result.Scheme = Uri.UriSchemeHttps OrElse result.Scheme = Uri.UriSchemeHttp
    End Function

    Private Function FirstNonEmpty(ByVal first As String, ByVal second As String) As String
        If Not String.IsNullOrWhiteSpace(first) Then
            Return first
        End If
        Return second
    End Function

    Private Function NormalizeHash(ByVal value As String) As String
        If value Is Nothing Then
            Return String.Empty
        End If
        Return value.Trim().ToLowerInvariant()
    End Function

    Private Function IsHexSha256(ByVal value As String) As Boolean
        If value Is Nothing OrElse value.Length <> 64 Then
            Return False
        End If
        For Each c As Char In value
            Dim isHex As Boolean = (c >= "0"c AndAlso c <= "9"c) OrElse (c >= "a"c AndAlso c <= "f"c) OrElse (c >= "A"c AndAlso c <= "F"c)
            If Not isHex Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub TryDelete(ByVal path As String)
        Try
            If File.Exists(path) Then
                File.Delete(path)
            End If
        Catch
        End Try
    End Sub

    Private Function EscapePowerShell(ByVal value As String) As String
        Return (If(value, String.Empty)).Replace("'", "''")
    End Function
End Module
