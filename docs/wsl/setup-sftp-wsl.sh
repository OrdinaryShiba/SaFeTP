#!/usr/bin/env bash
# Dựng SFTP server (OpenSSH) trong Ubuntu/WSL để test SaFeTP.
# Cách chạy (trong Ubuntu WSL):
#   tr -d '\r' < /mnt/e/repos/WinForm/DoAnIT008Claude/docs/wsl/setup-sftp-wsl.sh | sudo bash
# Tuỳ chọn (đặt trước "bash"):
#   PORT=2222  USER_NAME=sftptest  USER_PASS=sftp123
#   PUBKEY=/mnt/c/Users/<TenWindows>/.ssh/safetp_ed25519.pub   (cài key để test đăng nhập bằng key)
#   BIG_MB=50   (dung lượng file lớn để test tiến độ / huỷ truyền)
set -euo pipefail

PORT="${PORT:-2222}"
USER_NAME="${USER_NAME:-sftptest}"
USER_PASS="${USER_PASS:-sftp123}"
PUBKEY="${PUBKEY:-}"
BIG_MB="${BIG_MB:-50}"

if [ "$(id -u)" -ne 0 ]; then echo "Hay chay bang sudo."; exit 1; fi

echo "==> Cai openssh-server"
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq
apt-get install -y -qq openssh-server >/dev/null

echo "==> Cau hinh sshd (port $PORT, cho phep mat khau + key)"
# Ten 00-... de doc truoc 50-cloud-init.conf (file nay hay tat PasswordAuthentication).
cat > /etc/ssh/sshd_config.d/00-safetp.conf <<CONF
Port $PORT
PasswordAuthentication yes
PubkeyAuthentication yes
PermitRootLogin no
CONF

# User chi duoc SFTP (bi nhot trong /srv/sftponly, khong chay duoc lenh shell).
# Match phai nam cuoi file chinh, nen them vao sshd_config mot lan.
if ! grep -q "BEGIN SAFETP" /etc/ssh/sshd_config; then
cat >> /etc/ssh/sshd_config <<'CONF'

# BEGIN SAFETP
Match User sftponly
    ChrootDirectory /srv/sftponly
    ForceCommand internal-sftp
    AllowTcpForwarding no
    X11Forwarding no
# END SAFETP
CONF
fi

echo "==> Tao user $USER_NAME (mat khau: $USER_PASS)"
id "$USER_NAME" >/dev/null 2>&1 || useradd -m -s /bin/bash "$USER_NAME"
echo "$USER_NAME:$USER_PASS" | chpasswd

echo "==> Tao user sftponly (mat khau: $USER_PASS, chi SFTP)"
id sftponly >/dev/null 2>&1 || useradd -M -d /upload -s /usr/sbin/nologin sftponly
echo "sftponly:$USER_PASS" | chpasswd
mkdir -p /srv/sftponly/upload
chown root:root /srv/sftponly && chmod 755 /srv/sftponly
chown sftponly:sftponly /srv/sftponly/upload

if [ -n "$PUBKEY" ]; then
  echo "==> Cai public key $PUBKEY cho $USER_NAME"
  H="/home/$USER_NAME"
  mkdir -p "$H/.ssh"
  tr -d '\r' < "$PUBKEY" >> "$H/.ssh/authorized_keys"
  sort -u -o "$H/.ssh/authorized_keys" "$H/.ssh/authorized_keys"
  chown -R "$USER_NAME:$USER_NAME" "$H/.ssh"
  chmod 700 "$H/.ssh" && chmod 600 "$H/.ssh/authorized_keys"
fi

echo "==> Tao du lieu test trong /home/$USER_NAME/test-data"
D="/home/$USER_NAME/test-data"
rm -rf "$D"
mkdir -p "$D/thu-muc-long/cap2/cap3" "/home/$USER_NAME/upload"
echo "Xin chao tu WSL" > "$D/hello.txt"
echo "ten co dau cach" > "$D/file co dau cach.txt"
echo "ten tieng Viet" > "$D/tài liệu.txt"
echo "file an" > "$D/.file-an"
for i in 1 2 3; do echo "file $i" > "$D/thu-muc-long/cap2/cap3/f$i.txt"; done
seq 1 2000 > "$D/thu-muc-long/so.txt"
dd if=/dev/urandom of="$D/file-lon-${BIG_MB}MB.bin" bs=1M count="$BIG_MB" status=none
ln -s hello.txt "$D/link-toi-hello"
chown -R "$USER_NAME:$USER_NAME" "$D" "/home/$USER_NAME/upload"
# Thu muc / file thuoc root de test loi "Permission denied"
mkdir -p "$D/khong-duoc-ghi" && echo "chi doc" > "$D/khong-duoc-ghi/readme.txt"
chown -R root:root "$D/khong-duoc-ghi" && chmod 755 "$D/khong-duoc-ghi"
echo "bi mat" > "$D/khong-doc-duoc.txt" && chown root:root "$D/khong-doc-duoc.txt" && chmod 600 "$D/khong-doc-duoc.txt"
(cd "$D" && sha256sum "file-lon-${BIG_MB}MB.bin" > checksums.sha256 && chown "$USER_NAME:$USER_NAME" checksums.sha256)

echo "==> Kiem tra cau hinh"
mkdir -p /run/sshd
sshd -t

echo "==> Khoi dong sshd"
if [ "$(ps -p 1 -o comm=)" = "systemd" ]; then
  # Ubuntu 22.10+ dung ssh.socket (luon nghe port 22) -> tat de Port trong config co hieu luc
  systemctl disable --now ssh.socket >/dev/null 2>&1 || true
  systemctl enable ssh.service >/dev/null 2>&1
  systemctl restart ssh.service
else
  echo "   (WSL chua bat systemd: sshd se tat khi WSL tat, chay lai: sudo service ssh start)"
  mkdir -p /run/sshd
  service ssh restart
fi

echo
echo "================ XONG ================"
echo "Host (tu Windows): localhost  hoac  $(hostname -I | awk '{print $1}')"
echo "Port:             $PORT"
echo "User/Pass:        $USER_NAME / $USER_PASS   (shell day du)"
echo "                  sftponly / $USER_PASS     (chi SFTP, khong Send Command)"
echo "Thu muc test:     /home/$USER_NAME/test-data , /home/$USER_NAME/upload"
echo "Host key fingerprint (so voi hop thoai cua app):"
for k in /etc/ssh/ssh_host_*_key.pub; do ssh-keygen -lf "$k"; done
