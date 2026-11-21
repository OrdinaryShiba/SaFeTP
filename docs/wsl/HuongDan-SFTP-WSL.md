# Dựng SFTP server trên WSL để test SaFeTP

Mục tiêu: chạy OpenSSH (sshd) trong Ubuntu trên WSL, cho SaFeTP kết nối vào `localhost:2222` và test hết các chức năng của `IRemoteFileService`.

> Dùng port **2222** thay vì 22 để không đụng với "OpenSSH Server" của Windows (nếu máy có bật).

---

## 1. Cài WSL + Ubuntu (bỏ qua nếu đã có)

PowerShell (Run as Administrator):

```powershell
wsl --install -d Ubuntu
```

Khởi động lại máy nếu được hỏi, mở **Ubuntu** từ Start Menu, tạo user Linux của bạn.

Kiểm tra WSL có bật systemd chưa (bản mới thường bật sẵn):

```bash
cat /etc/wsl.conf
```

Nếu chưa có dòng `systemd=true`, thêm vào rồi khởi động lại WSL:

```bash
printf '[boot]\nsystemd=true\n' | sudo tee -a /etc/wsl.conf
```

```powershell
wsl --shutdown     # chạy ở PowerShell, rồi mở lại Ubuntu
```

## 2. (Nên làm) Tạo SSH key trên Windows để test đăng nhập bằng key

PowerShell (không cần admin):

```powershell
# Tạo thư mục .ssh nếu chưa có (không có thì ssh-keygen báo "No such file or directory")
mkdir -Force $env:USERPROFILE\.ssh

# Key ed25519 KHÔNG passphrase (nhấn Enter 2 lần khi hỏi passphrase)
ssh-keygen -t ed25519 -f $env:USERPROFILE\.ssh\safetp_ed25519

# Key RSA CÓ passphrase (để test ô passphrase của app)
ssh-keygen -t rsa -b 3072 -f $env:USERPROFILE\.ssh\safetp_rsa
```

Ra 4 file trong `C:\Users\<TenWindows>\.ssh\`: `safetp_ed25519`, `safetp_ed25519.pub`, `safetp_rsa`, `safetp_rsa.pub`.
File **không có .pub** là private key, chọn file đó trong app. SSH.NET 2026 đọc được định dạng OpenSSH mới, không cần convert sang PEM.

## 3. Chạy script cài đặt (1 lệnh)

Trong Ubuntu (WSL), ổ `E:` nằm ở `/mnt/e`. Thay `<TenWindows>` bằng tên user Windows của bạn:

```bash
tr -d '\r' < /mnt/e/repos/WinForm/DoAnIT008Claude/docs/wsl/setup-sftp-wsl.sh \
  | sudo PUBKEY=/mnt/c/Users/<TenWindows>/.ssh/safetp_ed25519.pub bash
```

(`tr -d '\r'` để bỏ ký tự xuống dòng kiểu Windows nếu git đổi file sang CRLF.)

Muốn cài thêm key RSA sau này:

```bash
cat /mnt/c/Users/<TenWindows>/.ssh/safetp_rsa.pub | tr -d '\r' | sudo tee -a /home/sftptest/.ssh/authorized_keys
```

Script làm những việc sau:

| Việc | Chi tiết |
|---|---|
| Cài `openssh-server` | |
| Cấu hình | `/etc/ssh/sshd_config.d/00-safetp.conf`: `Port 2222`, bật mật khẩu + public key, cấm root |
| Tắt `ssh.socket` | Ubuntu 22.10+ dùng socket luôn nghe port 22, phải tắt thì `Port 2222` mới có tác dụng |
| User `sftptest` / `sftp123` | User đầy đủ, chạy được lệnh shell (test **Send Command**) |
| User `sftponly` / `sftp123` | Chỉ SFTP, bị nhốt trong `/srv/sftponly`, không chạy được lệnh (test app xử lý khi server không cho shell) |
| Dữ liệu test | `/home/sftptest/test-data` và `/home/sftptest/upload` (xem mục 5) |
| In ra | Host, port, user và **fingerprint host key** để so với hộp thoại xác nhận host key của app |

Chạy lại script lúc nào cũng được, nó sẽ tạo lại `test-data` sạch.

## 4. Kết nối từ Windows

### Thông số nhập vào app (hộp thoại "Mở kết nối")

| Trường | Giá trị |
|---|---|
| Giao thức | SFTP |
| Server | `localhost` (hoặc `127.0.0.1`) |
| Cổng | `2222` (mặc định là 22, nhớ đổi) |
| Tài khoản | `sftptest` |
| Xác thực = Mật khẩu | Mật khẩu: `sftp123` |
| Xác thực = Private key | Private key: `C:\Users\<TenWindows>\.ssh\safetp_ed25519`, ô Mật khẩu để trống. Với key RSA có passphrase thì nhập passphrase vào ô **Mật khẩu** |
| Thư mục | để trống (vào home) hoặc `/home/sftptest/test-data` |
| Mã ký tự | utf-8 |

URL tương ứng: `sftp://sftptest@localhost:2222/`

WSL2 tự chuyển `localhost` của Windows vào WSL, nên thường không cần IP. Nếu `localhost` không vào được:

```bash
hostname -I      # trong Ubuntu, lấy IP dạng 172.x.x.x và nhập IP đó vào ô Host
```

IP này đổi sau mỗi lần khởi động lại, nên ưu tiên `localhost`.

### Thử bằng lệnh trước khi thử bằng app

PowerShell:

```powershell
sftp -P 2222 sftptest@localhost
sftp -P 2222 -i $env:USERPROFILE\.ssh\safetp_ed25519 sftptest@localhost
```

Nếu lệnh này vào được mà app không vào được thì lỗi nằm ở app, không phải server.

### Tường lửa

- Chỉ test trên cùng máy (`localhost`): **không cần** mở firewall.
- Muốn máy khác trong LAN (máy bạn cùng nhóm) kết nối vào WSL của bạn, PowerShell **admin**:

```powershell
$ip = (wsl hostname -I).Trim().Split(" ")[0]
netsh interface portproxy add v4tov4 listenport=2222 listenaddress=0.0.0.0 connectport=2222 connectaddress=$ip
New-NetFirewallRule -DisplayName "SaFeTP WSL SFTP" -Direction Inbound -Protocol TCP -LocalPort 2222 -Action Allow
```

  Máy kia nhập IP Windows của bạn (`ipconfig`), port 2222. Gỡ khi xong:

```powershell
netsh interface portproxy delete v4tov4 listenport=2222 listenaddress=0.0.0.0
Remove-NetFirewallRule -DisplayName "SaFeTP WSL SFTP"
```

### Lưu ý khi test

- **Để mở một cửa sổ Ubuntu** trong lúc test. Nếu đóng hết, WSL có thể tự tắt sau một lúc và sshd tắt theo.
- Xem log server theo thời gian thực (rất có ích khi app báo lỗi khó hiểu):

```bash
sudo journalctl -u ssh -f
```

- Xem sshd có đang nghe port 2222 không: `sudo ss -ltnp | grep 2222`
- Khởi động lại sshd: `sudo systemctl restart ssh` (nếu không có systemd: `sudo service ssh start`)

## 5. Dữ liệu test có sẵn (`/home/sftptest/test-data`)

| Tệp / thư mục | Để test |
|---|---|
| `hello.txt` | Download, Info, xem nội dung |
| `file co dau cach.txt` | Tên có dấu cách |
| `tài liệu.txt` | Tên tiếng Việt (UTF-8) |
| `.file-an` | Show Hidden Files |
| `link-toi-hello` → `hello.txt` | Hiển thị symlink |
| `thu-muc-long/cap2/cap3/…` | Duyệt sâu, Back/Forward/Enclosing Folder, xoá đệ quy |
| `file-lon-50MB.bin` + `checksums.sha256` | Tiến độ, huỷ giữa chừng, so checksum sau khi tải |
| `khong-duoc-ghi/` (của root) | Upload/xoá/đổi tên bị **Permission denied** |
| `khong-doc-duoc.txt` (của root, 600) | Download bị **Permission denied** |
| `/home/sftptest/upload/` | Thư mục trống để upload thoải mái |

## 6. Checklist test các chức năng chính

Cột "Kiểm tra trên server" là lệnh chạy trong Ubuntu để xác nhận app làm đúng.

### Kết nối (`Connect`, `Disconnect`, `HomeDirectory`)

- [ ] Đúng user/pass → vào được, thư mục đầu tiên là `/home/sftptest`
- [ ] Sai mật khẩu → app báo lỗi xác thực rõ ràng, không treo
- [ ] Sai port (vd 2223) → báo "không kết nối được / bị từ chối"
- [ ] Sai host (vd `khongtontai.local`) → báo "Không tìm thấy server" (`ErrorMessages`)
- [ ] Tắt server (`sudo systemctl stop ssh`) rồi kết nối → báo lỗi, không treo UI
- [ ] Lần đầu kết nối → hiện hộp thoại host key (`HostKeyPrompt`), fingerprint **khớp** với dòng script in ra
- [ ] Đổi host key để test cảnh báo "host key thay đổi":
  `sudo rm /etc/ssh/ssh_host_* && sudo ssh-keygen -A && sudo systemctl restart ssh`
- [ ] Disconnect → các nút thao tác bị tắt
- [ ] Tick "Lưu mật khẩu" + "Thêm vào Bookmark" → mở lại app, kết nối từ Bookmark không phải gõ lại mật khẩu
- [ ] Đăng nhập bằng key ed25519 (không passphrase)
- [ ] Đăng nhập bằng key RSA có passphrase: đúng passphrase / sai passphrase
- [ ] Chọn key không có trong `authorized_keys` → báo lỗi xác thực

### Duyệt thư mục (`ListDirectory`, `GetItem`, `Exists`)

- [ ] Liệt kê `test-data`: đủ tên, size, ngày sửa, owner, permissions — so với `ls -la ~sftptest/test-data`
- [ ] `tài liệu.txt` và `file co dau cach.txt` hiển thị đúng tên
- [ ] Show Hidden Files bật/tắt → `.file-an` hiện/ẩn
- [ ] `link-toi-hello` hiện là symlink
- [ ] Go to Folder `/home/sftptest/test-data/thu-muc-long/cap2` → vào đúng; nhập đường dẫn không tồn tại → báo lỗi
- [ ] Refresh sau khi tạo file bằng tay trên server (`touch ~sftptest/upload/moi.txt`) → file mới xuất hiện

### Tạo / đổi tên / xoá (`CreateDirectory`, `CreateFile`, `Rename`, `Delete`)

| Thao tác trong app | Kiểm tra trên server |
|---|---|
| New Folder `upload/thu-muc-moi` | `ls -la ~sftptest/upload` |
| New File `upload/trong.txt` | `stat ~sftptest/upload/trong.txt` (size 0) |
| Rename `trong.txt` → `doi-ten.txt` | `ls ~sftptest/upload` |
| Rename trùng tên với file đã có | App phải báo hoặc hỏi ghi đè |
| Delete 1 file | file biến mất |
| Delete `thu-muc-long` (có thư mục con) | `ls ~sftptest/test-data` (xoá đệ quy) |
| New Folder / Delete trong `khong-duoc-ghi` | App báo Permission denied, không crash |

### Truyền tệp (`UploadFile`, `DownloadFile`, hàng đợi Transfers)

- [ ] Download `hello.txt` → nội dung đúng
- [ ] Download `file-lon-50MB.bin` → thanh tiến độ chạy, so checksum:
  PowerShell `Get-FileHash .\file-lon-50MB.bin -Algorithm SHA256` vs `cat ~sftptest/test-data/checksums.sha256`
- [ ] Upload một file lớn (vd 100MB) vào `upload/` → `sha256sum ~sftptest/upload/<file>` khớp với Windows
- [ ] Huỷ (Stop) giữa chừng → transfer dừng, UI không treo
- [ ] Upload/Download nhiều file cùng lúc → hàng đợi xử lý hết
- [ ] Download `khong-doc-duoc.txt` → báo Permission denied
- [ ] Upload vào `khong-duoc-ghi/` → báo Permission denied
- [ ] Mất kết nối giữa lúc truyền: trong Ubuntu `sudo pkill -u sftptest` → app báo lỗi, cho phép kết nối lại

### Tính năng nâng cao (`SetPermissions`, `CreateSymbolicLink`, `ExecuteCommand`)

| Thao tác | Kiểm tra |
|---|---|
| Đổi quyền `hello.txt` thành 600 | `stat -c '%a %n' ~sftptest/test-data/hello.txt` → `600` |
| New Symbolic Link `upload/link` → `/home/sftptest/test-data/hello.txt` | `ls -l ~sftptest/upload` |
| Send Command `uname -a` (user `sftptest`) | App hiện kết quả Linux |
| Send Command với user `sftponly` | App báo server không cho chạy lệnh (chỉ SFTP), không crash |

### User `sftponly` (server chỉ SFTP)

- [ ] Đăng nhập `sftponly` / `sftp123` → thấy `/upload`, không ra ngoài được `/`
- [ ] Upload / download / tạo thư mục trong `/upload` vẫn chạy bình thường

## 7. Dọn dẹp

```bash
sudo systemctl disable --now ssh        # tắt server
sudo userdel -r sftptest; sudo userdel sftponly; sudo rm -rf /srv/sftponly
sudo rm /etc/ssh/sshd_config.d/00-safetp.conf
```

Khối `# BEGIN SAFETP … # END SAFETP` ở cuối `/etc/ssh/sshd_config` có thể xoá bằng tay.

## Lỗi hay gặp

| Triệu chứng | Cách xử lý |
|---|---|
| `Connection refused` ở `localhost:2222` | sshd chưa chạy hoặc WSL đã tắt: mở Ubuntu, `sudo systemctl restart ssh` |
| sshd vẫn nghe port 22, không phải 2222 | `ssh.socket` còn bật: `sudo systemctl disable --now ssh.socket && sudo systemctl restart ssh` |
| `Permission denied (publickey)` dù đúng mật khẩu | `PasswordAuthentication` bị file khác tắt: `sudo sshd -T \| grep -i passwordauth` phải ra `yes` |
| Key bị từ chối | Quyền thư mục: `~/.ssh` phải 700, `authorized_keys` 600, chủ sở hữu là `sftptest`. Xem `journalctl -u ssh -f` |
| Script báo `$'\r': command not found` | Quên `tr -d '\r'` khi chạy script |
| `localhost` không vào nhưng IP WSL vào được | Dùng IP từ `hostname -I`, hoặc thêm `localhostForwarding=true` dưới `[wsl2]` trong `C:\Users\<TenWindows>\.wslconfig` rồi `wsl --shutdown` |
