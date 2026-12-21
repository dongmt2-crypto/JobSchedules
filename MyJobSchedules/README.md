# Job Schedules Interface

**Job Schedules Interface** là ứng dụng Windows viết bằng VB.NET / WinForms (.NET Framework 4.0) để quản lý danh sách công việc chạy theo lịch (một lần hoặc lặp lại hằng ngày / hằng tuần / hằng tháng) và điều khiển tiến trình `MyJobSchedulesEngine.exe` chạy nền.

- **Phiên bản hiện tại:** 2.0.0
- **Nền tảng:** Windows 7 SP1 trở lên (Windows 10/11 được khuyến nghị), .NET Framework 4.0 trở lên
- **Tác giả:** DongMT
- **Repository:** <https://github.com/dongmt2-crypto/JobSchedules>
- **Bản phát hành:** <https://github.com/dongmt2-crypto/JobSchedules/releases>

## Tính năng chính

- Xem, thêm, sửa, xóa công việc trong lưới.
- Lịch chạy một lần hoặc lặp lại (hằng ngày, hằng tuần, hằng tháng).
- Lưu / đọc danh sách công việc tại `database\data.xml`.
- Khởi động / dừng `MyJobSchedulesEngine.exe` và đăng ký chạy cùng Windows qua khóa `HKCU\...\Run\EngineURL`.
- Giao diện tiếng Việt qua `database\message.xml`.
- **About → Update:** kiểm tra phiên bản mới trên máy chủ, hỏi người dùng đồng ý, tải về, kiểm tra SHA-256 và tự cập nhật.

## Cài đặt

### 1. Bộ cài đặt (khuyến nghị)

1. Mở trang [Releases](https://github.com/dongmt2-crypto/JobSchedules/releases/latest).
2. Tải tệp `JobSchedules-Setup-<version>.exe`.
3. Chạy bộ cài và làm theo hướng dẫn (chọn tiếng Việt hoặc English).

Bộ cài:

- Cài theo người dùng vào `%LOCALAPPDATA%\Programs\Job Schedules`, **không cần quyền quản trị**.
- Tạo shortcut trong Start Menu và Desktop (bật sẵn; có thể bỏ chọn hoặc dùng `/NOICONS`) cùng mục gỡ cài đặt trong **Apps & features**.
- Khi nâng cấp, giữ nguyên `database\data.xml` (danh sách công việc) hiện có.
- Có sẵn `MyJobSchedulesEngine.exe`, `database\message.xml`, `database\data.xml` mặc định và thư mục `Images\`.

### 2. Bản portable

1. Tải `JobSchedules-<version>-portable.zip` từ trang Releases.
2. Giải nén vào một thư mục mà tài khoản của bạn có quyền ghi (không đặt trong `Program Files`).
3. Chạy `MyJobSchedules.exe`.

Bản portable không có `unins000.exe` cạnh file `.exe`; ứng dụng dùng đặc điểm này để nhận biết và cập nhật theo cách riêng.

### 3. Yêu cầu hệ thống

- Windows 7 SP1 trở lên (khuyến nghị Windows 10/11), đã có .NET Framework 4.0 trở lên.
- Nếu tự build từ mã nguồn: MSBuild của .NET Framework 4.x (có sẵn trong Windows) và Inno Setup 6.5+ nếu muốn tạo bộ cài.

## Cập nhật ứng dụng

Menu **About → Update** (trước đây là "Version for Phuong Thuy") thực hiện:

1. Hiển thị hộp thoại tiến trình và tải tệp manifest `update.json` từ máy chủ.
2. So sánh phiên bản trong manifest với phiên bản đang chạy (lấy từ `AssemblyInformationalVersion`).
3. Nếu đã là bản mới nhất: thông báo và dừng.
4. Nếu có bản mới: hỏi người dùng có muốn tải và cập nhật hay không (hiển thị phiên bản hiện tại, phiên bản mới, cách cập nhật và ghi chú phát hành).
5. Tải gói phù hợp, hiển thị tiến trình và cho phép **Hủy** giữa chừng.
6. Kiểm tra mã SHA-256 của tệp tải về trước khi sử dụng.
7. Cập nhật và mở lại đúng bản mới:
   - **Bản cài (installer)** — thư mục có `unins000.exe`: tải `JobSchedules-Setup-<version>.exe`, chạy bộ cài ở chế độ im lặng (`/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /FORCECLOSEAPPLICATIONS`), xóa tệp cài tạm và mở bản vừa cài (lấy từ khóa Uninstall trong registry, dự phòng `%LOCALAPPDATA%\Programs\Job Schedules\MyJobSchedules.exe`).
   - **Bản portable** — thư mục không có `unins000.exe`: tải `JobSchedules-<version>-portable.zip`, giải nén và ghi đè lên thư mục ứng dụng hiện tại, **giữ nguyên `database\data.xml`** và các tệp log, rồi mở lại đúng file portable đó (nay đã là bản mới).
   - Nếu manifest không có gói portable hoặc thư mục portable không ghi được: chuyển sang dùng bộ cài và mở bản đã cài (không mở lại file portable cũ).
   - Nếu `MyJobSchedulesEngine.exe` đang chạy, trình cập nhật tạm dừng và khởi động lại engine sau khi cập nhật xong.

### Địa chỉ manifest

Thứ tự ưu tiên để lấy URL của `update.json`:

1. Biến môi trường `JOBSCHEDULES_UPDATE_URL`.
2. Khóa `UpdateUrl` trong `<appSettings>` của `MyJobSchedules.exe.config`.
3. URL mặc định trong `UpdateService.vb`:
   `https://raw.githubusercontent.com/dongmt2-crypto/JobSchedules/main/update.json`

Manifest và các gói cập nhật nên được phục vụ qua HTTPS.

### Định dạng `update.json`

```json
{
  "version": "2.0.0",
  "url": "https://github.com/dongmt2-crypto/JobSchedules/releases/download/v2.0.0/JobSchedules-Setup-2.0.0.exe",
  "sha256": "<64 ký tự hex>",
  "size": 2090897,
  "notes": "Ghi chú phát hành",
  "portableUrl": "https://github.com/dongmt2-crypto/JobSchedules/releases/download/v2.0.0/JobSchedules-2.0.0-portable.zip",
  "portableSha256": "<64 ký tự hex>",
  "portableSize": 77923
}
```

- `url`, `sha256` là bắt buộc (gói cài đặt).
- `portableUrl`, `portableSha256` là tùy chọn nhưng cần có để cập nhật trực tiếp bản portable.
- `url` và `portableUrl` có thể là đường dẫn tương đối so với URL của manifest.

Chi tiết build và phát hành xem tại [`installer/README.md`](installer/README.md).

## Tệp dữ liệu

Các tệp sau nằm **cạnh file `MyJobSchedules.exe`**:

| Tệp / thư mục | Vai trò |
| --- | --- |
| `database\data.xml` | Danh sách công việc (dữ liệu người dùng, được giữ nguyên khi cập nhật). |
| `database\message.xml` | Chuỗi giao diện tiếng Việt; được cập nhật cùng bản mới. |
| `Images\*.bmp` | Biểu tượng thanh công cụ. |
| `MyJobSchedulesEngine.exe` | Tiến trình chạy nền thực thi công việc. |
| `Errors_log.txt`, `update-error.log` | Log lỗi (nếu có). |
| `MyJobSchedules.exe.config` | Cấu hình .NET và `UpdateUrl`. |

- Khi nâng cấp bằng bộ cài hoặc bản portable, `database\data.xml` **không bị ghi đè**.
- Nếu helper cập nhật portable không ghi đè được tệp nào, chi tiết được ghi tại `update-error.log` trong thư mục ứng dụng.
- Log lỗi của helper cài đặt nằm tại `%TEMP%\JobSchedulesUpdate\update-error.log`.

## Build từ mã nguồn

```powershell
# Build Debug/Release bằng MSBuild của .NET Framework 4.x
C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe MyJobSchedules.sln /p:Configuration=Release

# Tạo portable ZIP + bộ cài + update.json + SHA256SUMS.txt
powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1
```

Kết quả nằm trong `artifacts\dist\`:

- `JobSchedules-Setup-<version>.exe` — bộ cài Inno Setup.
- `JobSchedules-<version>-portable.zip` — bản portable.
- `update.json` — manifest cập nhật.
- `SHA256SUMS.txt` — mã SHA-256 của các gói.

Phiên bản được lấy từ `AssemblyInformationalVersion` trong `AssemblyInfo.vb` (hiện tại `2.0.0`). Khi phát hành bản mới, tăng số phiên bản trong `AssemblyInfo.vb` (ví dụ `2.0.1`), build lại rồi chạy:

```powershell
powershell -ExecutionPolicy Bypass -File installer\publish-release.ps1 -Notes "Mô tả thay đổi"
```

Script sẽ commit `update.json` lên nhánh `main`, tạo GitHub Release `v<version>` và upload bộ cài, bản portable, `update.json`, `SHA256SUMS.txt`.

## Cấu trúc dự án

```text
.
├─ DirMain.vb                  # Điểm khởi chạy
├─ frmMain.vb                  # Form chính, menu About → Update
├─ frmScheduleUpdate.vb        # Thêm/sửa công việc
├─ frmScheduleRecurring.vb     # Cấu hình lịch lặp lại
├─ ctrlRecurring*.vb           # Điều khiển lặp lại theo ngày/tuần/tháng
├─ ClassLan.vb                 # Đa ngôn ngữ giao diện từ database\message.xml
├─ UpdateService.vb            # Đọc manifest, tải, kiểm tra SHA-256, helper cập nhật
├─ UpdateManager.vb            # Luồng giao diện kiểm tra → hỏi → tải → cập nhật
├─ frmUpdateProgress.vb        # Hộp thoại tiến trình có nút Hủy
├─ Resources\                  # database\, Images\, MyJobSchedulesEngine.exe để đóng gói
├─ installer\                  # Script build, Inno Setup, publish release
├─ update.json                 # Manifest cập nhật đang phát hành (nhánh main)
└─ artifacts\                  # Kết quả build (không commit)
```
