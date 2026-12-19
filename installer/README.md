# Build và phát hành Job Schedules Interface

Thư mục này chứa script đóng gói, tạo bộ cài và phát hành bản cập nhật cho **Job Schedules Interface**.

## Thành phần

| Tệp | Vai trò |
| --- | --- |
| `build-installer.ps1` | Build solution, gom `Resources\` vào `artifacts\publish`, tạo portable ZIP, biên dịch Inno Setup, ghi `update.json` và `SHA256SUMS.txt`. |
| `JobSchedules.iss` | Script Inno Setup (cài theo người dùng, shortcut, gỡ cài đặt, giữ `database\data.xml` khi nâng cấp). |
| `publish-release.ps1` | Commit `update.json`, tạo GitHub Release và upload các gói lên GitHub. |
| `Languages\Vietnamese.isl` | Gói ngôn ngữ tiếng Việt cho trình cài đặt. |

## Yêu cầu

- **MSBuild của .NET Framework 4.x** (có sẵn tại `C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe`).
- **Inno Setup 6.5+** nếu muốn tạo bộ cài (không cần nếu chỉ tạo portable ZIP):
  ```powershell
  winget install JRSoftware.InnoSetup
  ```
- Với `publish-release.ps1`: Git credential đã đăng nhập cho `github.com` (Git Credential Manager) hoặc biến môi trường `GITHUB_TOKEN`.

## Cách build

Từ thư mục gốc của repo:

```powershell
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

Kết quả nằm trong `artifacts\dist\`:

| Tệp | Mô tả |
| --- | --- |
| `JobSchedules-Setup-<version>.exe` | Bộ cài Inno Setup (English / Tiếng Việt), cài vào `%LOCALAPPDATA%\Programs\Job Schedules`, không cần quyền admin. |
| `JobSchedules-<version>-portable.zip` | Bản portable, giải nén và chạy `JobSchedulesInterface.exe`. |
| `update.json` | Manifest cho chức năng **About → Update** (version, URL, SHA-256, notes, gói portable). |
| `SHA256SUMS.txt` | Mã SHA-256 của các gói trên. |

Thư mục trung gian nằm ở `artifacts\build\` và `artifacts\publish\`; toàn bộ `artifacts\` không được commit.

### Tùy chọn

```powershell
# Ghi chú phát hành hiển thị trong hộp thoại cập nhật và update.json
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 `
  -UpdateNotes "Thêm menu Update; hỗ trợ cập nhật bản cài và bản portable."

# Chỉ định ISCC.exe nếu Inno Setup không nằm ở đường dẫn mặc định
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 `
  -IsccPath "C:\Program Files\Inno Setup 6\ISCC.exe"

# Chỉ tạo portable ZIP, không cần Inno Setup
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 -SkipInstaller

# Chỉ build installer (bỏ portable ZIP)
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 -SkipPortable

# Dùng server khác GitHub Releases làm nơi phục vụ gói cập nhật
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 `
  -UpdateBaseUrl "https://my-server.example.com/JobSchedules"
```

## Phát hành bản cập nhật

1. Tăng phiên bản trong `AssemblyInfo.vb` (`AssemblyVersion`, `AssemblyFileVersion`, `AssemblyInformationalVersion`), ví dụ `2.0.1` / `2.0.1.0`.
2. Commit thay đổi mã nguồn.
3. Chạy:

   ```powershell
   powershell -ExecutionPolicy Bypass -File installer\publish-release.ps1 `
     -Notes "Sửa lỗi ...; thêm ..."
   ```

   Script sẽ:
   - build lại bộ cài, portable ZIP và `update.json`;
   - copy `update.json` ra thư mục gốc repo, commit `Release v<version>` và push lên `main`;
   - tạo GitHub Release `v<version>` (trỏ tới commit vừa push) và upload:
     `JobSchedules-Setup-<version>.exe`, `JobSchedules-<version>-portable.zip`, `update.json`, `SHA256SUMS.txt`.

   Tùy chọn: `-SkipBuild` (dùng gói đã build trong `artifacts\dist`), `-SkipCommit` (không tự commit/push), `-Draft`, `-Prerelease`.

4. Người dùng bấm **About → Update**:
   - app tải `https://raw.githubusercontent.com/dongmt2-crypto/JobSchedules/main/update.json`;
   - so sánh phiên bản, hỏi đồng ý, tải gói, kiểm tra SHA-256;
   - bản cài: chạy installer im lặng rồi mở bản đã cài;
   - bản portable: giải nén đè gói portable vào thư mục hiện tại (giữ `database\data.xml`), rồi mở lại đúng file portable (đã là bản mới);
   - nếu thiếu gói portable hoặc thư mục không ghi được: dùng installer và mở bản đã cài.

## Cài đặt và gỡ cài đặt

- Bộ cài cài vào `%LOCALAPPDATA%\Programs\Job Schedules` (per-user, không UAC).
- Shortcut Start Menu + Desktop (có thể bỏ chọn khi cài).
- AppId cố định: `{4A0C6F52-9B7E-4D3A-8F61-7C2E5D9A1B34}`. **Không đổi AppId** vì updater dùng khóa Uninstall `{4A0C6F52-9B7E-4D3A-8F61-7C2E5D9A1B34}_is1` để tìm bản đã cài sau khi cập nhật.
- Khi nâng cấp, `database\data.xml` hiện có không bị ghi đè; các tệp chương trình, `database\message.xml`, `Images\` được cập nhật.

## Ghi chú

- Phiên bản lấy từ `AssemblyInformationalVersion` trong `AssemblyInfo.vb`.
- Bản portable không chứa `unins000.exe`; updater dựa vào đó để phân biệt bản portable với bản cài.
- Nếu muốn ký số, ký file setup sau khi build bằng `signtool` với chứng chỉ của bạn.
