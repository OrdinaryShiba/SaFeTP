# SaFeTP: kiến trúc và hướng dẫn code

SaFeTP là ứng dụng SFTP/FTP client viết bằng C# WinForms (.NET Framework 4.7.2), lấy cảm hứng từ cách làm việc của CyberDuck (Bookmark, Browser, Transfers, Log) nhưng dùng tên và giao diện riêng.

## 1. Cấu trúc thư mục

```
DoAnIT008/
├── Program.cs                 Điểm vào + WindowManager (nhiều cửa sổ Browser)
├── FormMain.cs                Khởi tạo form chính, xử lý lỗi chung
├── FormMain.Commands.cs       Nối từng mục MenuStrip/ToolStrip với một Command
├── FormMain.Actions.cs        Thân của từng Command (mở hộp thoại, gọi Controller)
├── FormMain.View.cs           Lưới tệp, cây Bookmark/History, thanh trạng thái
├── FormMain.Designer.cs       (của bạn, không sửa)
├── Models/                    Dữ liệu thuần, không phụ thuộc UI hay thư viện
├── Core/                      Interface + tiện ích dùng chung
├── Services/                  Nghiệp vụ: kết nối, truyền tệp, log, lưu trữ
│   └── Storage/               Lưu XML trong %AppData%\SaFeTP
├── Commands/                  Command pattern cho các nút
├── Forms/                     Các form phụ
└── docs/KienTruc.md           Tài liệu này
```

Luồng phụ thuộc chỉ đi một chiều: **Forms → Services → Core/Models**. Models và Core không biết gì về WinForms.

## 2. Các lớp cần có

### Models (dữ liệu)
| Lớp | Vai trò |
|---|---|
| `Protocol`, `AuthMethod` (enum) | SFTP / FTP / FTPS; xác thực bằng mật khẩu, private key hoặc ẩn danh |
| `ConnectionProfile` | Một kết nối: host, port, user, mật khẩu, thư mục, bảng mã. Dùng chung cho Bookmark, History và Quick Connect. Mật khẩu được mã hoá DPAPI khi lưu |
| `RemoteItem` | Một tệp/thư mục trên server (tên, kích thước, ngày sửa, quyền...) |
| `TransferItem` | Một tác vụ upload/download: tiến độ, tốc độ, trạng thái, huỷ |
| `AppSettings` | Tuỳ chọn người dùng (thư mục tải về, editor, PuTTY, hiện tệp ẩn...) |

### Core (interface và tiện ích)
| Kiểu | Vai trò |
|---|---|
| `IRemoteFileService` | **Interface trung tâm**: Connect, ListDirectory, CreateDirectory, Rename, Delete, Upload, Download, SetPermissions, ExecuteCommand... Form chỉ làm việc qua interface này |
| `RemoteCapabilities` (flags) | Giao thức có hỗ trợ chmod, symlink, lệnh shell hay không, để UI tự bật/tắt nút |
| `IRemoteFileServiceFactory` | Tạo đúng service theo giao thức |
| `IProfileRepository` | Kho Bookmark / History |
| `ISettingsStore`, `IActivityLog`, `IHostKeyVerifier`, `ITransferManager` | Tuỳ chọn, nhật ký, xác minh host key, hàng đợi truyền tệp |
| `RemotePath`, `SizeFormatter`, `ErrorMessages` | Xử lý đường dẫn Unix, định dạng dung lượng, đổi exception thành câu dễ hiểu |

### Services (nghiệp vụ)
| Lớp | Vai trò |
|---|---|
| `RemoteFileServiceBase` (abstract) | Phần chung của mọi giao thức: log, kiểm tra kết nối, xoá đệ quy, copy stream có tiến độ và huỷ |
| `SftpFileService` | Kế thừa lớp trên, dùng SSH.NET (`SftpClient`, `SshClient`) |
| `FtpFileService` | Kế thừa lớp trên, dùng `FtpWebRequest` (FTP và FTPS explicit) |
| `RemoteFileServiceFactory` | `Create(profile)` trả về Sftp hoặc Ftp service |
| `BrowserController` | "Bộ não" của một cửa sổ: giữ phiên, thư mục hiện tại, Back/Forward, thực hiện mọi thao tác trên server bằng `Task.Run` (UI không bị treo) |
| `TransferManager` | Hàng đợi chạy nền, mỗi tác vụ mở kết nối riêng, giới hạn số tác vụ song song |
| `NavigationHistory` | Hai ngăn xếp cho Back / Forward |
| `RemoteClipboard` | Cut / Copy / Paste giữa các thư mục trên server |
| `RemoteEditor` | Edit: tải về tệp tạm, mở editor, tự upload khi bạn bấm Save |
| `ActivityLog` | Nhật ký trong bộ nhớ, an toàn đa luồng |
| `AppServices` | Composition root: nơi duy nhất tạo và nối các service. Mọi cửa sổ dùng chung |
| `Storage/XmlFileStore<T>` | Đọc/ghi XML generic |
| `Storage/ProfileRepository`, `HistoryRepository` | Bookmark (bookmarks.xml) và History (history.xml, kế thừa, tự giới hạn số mục) |
| `Storage/SettingsStore`, `KnownHostsStore`, `SecretProtector` | settings.xml, known_hosts.xml, mã hoá mật khẩu bằng DPAPI |

### Commands
| Lớp | Vai trò |
|---|---|
| `UiCommand` | Đóng gói một hành động: tên, điều kiện `CanExecute`, việc cần làm (sync hoặc async) |
| `NotImplementedCommand` | Kế thừa `UiCommand`, báo "chưa hỗ trợ" cho tính năng cloud/Cryptomator |
| `CommandBinder` | Gắn command vào nhiều nút một lúc, tự bật/tắt nút, gom lỗi về một chỗ |

## 3. Các form cần thêm

| Form | Mở từ | Chức năng |
|---|---|---|
| `FormConnection` | File > Open Connection, Bookmark > New/Edit Bookmark, Quick Connect | Nhập giao thức, host, port, user, mật khẩu/private key, thư mục, bảng mã |
| `FormTransfers` | Window > Transfers, nút Transfers | Danh sách upload/download, tiến độ, tốc độ, Dừng / Xoá đã xong / Mở thư mục |
| `FormActivityLog` | Window > Activity, View > Toggle Log Drawer, nút Log | Nhật ký lệnh và phản hồi, có màu theo mức độ |
| `FormFileInfo` | File > Info, nút Get Info | Xem thông tin tệp và đổi quyền (chmod) |
| `FormPreferences` | Edit > Preferences | Tuỳ chọn |
| `FormInputText` | New Folder, New File, Rename, Go to Folder, Send Command... | Hộp thoại nhập một dòng, dùng lại nhiều nơi |
| `FormTextViewer` | Go > Send Command | Hiển thị kết quả lệnh |
| `HostKeyPrompt` (không phải form) | Lần đầu kết nối SSH | Hỏi có tin fingerprint của server không, ghi nhớ vào known_hosts |

Các form phụ đều có file `.Designer.cs` chuẩn nên mở được bằng Visual Studio Designer để chỉnh giao diện.

## 4. Nguyên tắc OOP đã áp dụng

| Nguyên tắc / mẫu | Ở đâu |
|---|---|
| **Trừu tượng (Abstraction)** | `IRemoteFileService`: form không biết bên dưới là SSH.NET hay FtpWebRequest |
| **Kế thừa (Inheritance)** | `SftpFileService`, `FtpFileService` kế thừa `RemoteFileServiceBase`; `HistoryRepository` kế thừa `ProfileRepository`; `NotImplementedCommand` kế thừa `UiCommand` |
| **Đa hình (Polymorphism)** | `BrowserController` gọi `service.ListDirectory()` mà không cần biết là SFTP hay FTP; `HistoryRepository.Add` override để chèn lên đầu và cắt bớt |
| **Đóng gói (Encapsulation)** | `TransferItem` chỉ cho cộng tiến độ qua `AddProgress` (Interlocked), `NavigationHistory` giấu hai stack bên trong |
| Template Method | `RemoteFileServiceBase.Delete/Upload/Download` gọi các bước `...Core` do lớp con cài đặt |
| Factory | `RemoteFileServiceFactory.Create(profile)` |
| Repository | `IProfileRepository` cho Bookmark/History |
| Command | `UiCommand` + `CommandBinder`: một command gắn cho menu, toolbar và menu Action |
| Singleton | `AppServices.Current`, cửa sổ Transfers và Log chỉ có một |
| Decorator | `CallbackStream` bọc stream FTP để đóng response khi xong |
| Prototype | `ConnectionProfile.Clone()` cho Duplicate Bookmark |
| Tách UI và nghiệp vụ (giống MVP) | `FormMain` chỉ hiển thị, `BrowserController` xử lý |

## 5. Menu nào làm gì

Mỗi mục được nối trong `FormMain.Commands.cs`. Những mục trùng chức năng (ví dụ New Folder có ở menu File, menu Action và toolbar) dùng chung một command.

| Menu | Mục | Hoạt động |
|---|---|---|
| File | New Browser | Mở thêm một cửa sổ (dùng chung Bookmark/Transfers) |
| | Open Connection | `FormConnection`, tuỳ chọn thêm vào Bookmark |
| | New Download | Tải một URL http/https/ftp về thư mục Downloads |
| | New Folder / New File / New Symbolic Link | Tạo trên server (symlink chỉ SFTP) |
| | Rename / Duplicate | Đổi tên; nhân bản bằng `cp -rp` (SFTP) |
| | Open URL | Mở `http://host/đường-dẫn` trong trình duyệt |
| | File With (Edit With) | Chọn chương trình, sửa tệp và tự upload khi lưu |
| | Info | `FormFileInfo`, đổi quyền |
| | Download / Download As / Download To | Đưa vào hàng đợi Transfers |
| | Upload | Chọn nhiều tệp, hoặc kéo thả từ Explorer vào lưới |
| | Delete | Xoá đệ quy, hỏi lại nếu bật trong Preferences |
| | Create / Expand Archive | `tar -czf` / `tar -x`, `unzip` qua SSH |
| | Exit | Hỏi nếu còn tệp đang truyền |
| Edit | Cut / Copy / Paste | Di chuyển (rename) hoặc copy trên cùng server |
| | Copy URL / Select All / Preferences | |
| View | Hide Toolbar, Customize Toolbar | Ẩn/hiện cả thanh hoặc từng nút |
| | Column | Ẩn/hiện cột của lưới (được lưu lại) |
| | Show Hidden Files | Hiện tệp bắt đầu bằng dấu chấm |
| | Text Encoding | Đổi bảng mã tên tệp và kết nối lại |
| | Toggle Log Drawer | Bật/tắt cửa sổ Log |
| Go | Refresh, Go to Folder, Back, Forward, Enclosing Folder, Inside | Điều hướng |
| | Search | Đưa con trỏ vào ô lọc |
| | Send Command | Chạy lệnh shell trong thư mục hiện tại (SFTP) |
| | Open in PuTTY | Mở PuTTY tới server hiện tại |
| | Stop / Disconnect | Huỷ mọi tác vụ truyền / ngắt kết nối |
| Bookmark | Toggle Bookmarks, Sort By, New/Edit/Delete/Duplicate, History | Quản lý panel bên trái |
| Window | Minimize, Transfers, Activity | |
| Help | (bấm trực tiếp) | Hộp thoại About |

Phím tắt trong lưới: Enter (mở), Backspace (lên), Delete, F2 (đổi tên), Ctrl+C/X/V/A. Chuột phải trên lưới mở menu Action.

**Chưa hỗ trợ** (báo bằng hộp thoại, vì thuộc dịch vụ cloud hoặc Cryptomator): New Encrypted Vault, Unlock Vault, Cryptomator, Share, Request Files, Synchronize, Revert, Restore. Các cột Storage Class, Version, Region, Checksum bị làm mờ vì SFTP/FTP không có.

## 6. Ghi chú kỹ thuật

- **Không treo giao diện:** mọi thao tác mạng chạy trong `Task.Run`; `BrowserController` dùng `SemaphoreSlim` để không gọi một `SftpClient` từ hai luồng cùng lúc.
- **Transfers dùng kết nối riêng** cho từng tác vụ, nên vẫn duyệt thư mục được khi đang tải tệp lớn.
- **Bảo mật:** mật khẩu chỉ được lưu khi bạn tích "Lưu mật khẩu" và được mã hoá bằng DPAPI (chỉ đúng tài khoản Windows đó giải mã được). Host key SSH được xác minh và ghi nhớ; nếu fingerprint đổi, app cảnh báo nguy cơ man-in-the-middle.
- **Dữ liệu** nằm ở `%AppData%\SaFeTP\`: `bookmarks.xml`, `history.xml`, `settings.xml`, `known_hosts.xml`.
- Đã thêm tham chiếu `System.Security` vào `SaFeTP.csproj` (cần cho DPAPI).

## 7. Thử nhanh

1. Mở `SaFeTP.slnx` trong Visual Studio, Build (Ctrl+Shift+B).
2. Nếu chưa có server: bật OpenSSH Server trên Windows (Settings > Optional features > OpenSSH Server, rồi `Start-Service sshd`) và kết nối `localhost`, cổng 22, bằng tài khoản Windows của bạn. Hoặc dùng server công khai chỉ đọc `test.rebex.net` (user `demo`, mật khẩu `password`).
3. File > Open Connection, tích "Thêm vào Bookmark", Kết nối. Thử New Folder, Upload (kéo thả), Download, Info, Window > Transfers và Window > Activity.

## 8. Hướng phát triển thêm

- Biểu tượng tệp/thư mục trong lưới bằng `ImageList` (lấy icon hệ thống qua `SHGetFileInfo`).
- Synchronize: so sánh ngày sửa/kích thước giữa thư mục local và remote.
- Resume khi tải dở (SFTP hỗ trợ mở tệp ở vị trí offset).
- Thêm giao thức mới (WebDAV, S3) chỉ cần viết lớp con của `RemoteFileServiceBase` và thêm một nhánh trong `RemoteFileServiceFactory`.
