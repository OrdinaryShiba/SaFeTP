using System;
using System.IO;

namespace SaFeTP.Services
{
    /// <summary>
    /// Decorator bọc một Stream và chạy thêm một hành động khi đóng
    /// (ví dụ: đóng FtpWebResponse sau khi đọc xong).
    /// </summary>
    internal sealed class CallbackStream : Stream
    {
        private readonly Stream _inner;
        private Action _onClose;

        public CallbackStream(Stream inner, Action onClose)
        {
            _inner = inner;
            _onClose = onClose;
        }

        public override bool CanRead { get { return _inner.CanRead; } }
        public override bool CanSeek { get { return _inner.CanSeek; } }
        public override bool CanWrite { get { return _inner.CanWrite; } }
        public override long Length { get { return _inner.Length; } }

        public override long Position
        {
            get { return _inner.Position; }
            set { _inner.Position = value; }
        }

        public override void Flush() { _inner.Flush(); }
        public override int Read(byte[] buffer, int offset, int count) { return _inner.Read(buffer, offset, count); }
        public override long Seek(long offset, SeekOrigin origin) { return _inner.Seek(offset, origin); }
        public override void SetLength(long value) { _inner.SetLength(value); }
        public override void Write(byte[] buffer, int offset, int count) { _inner.Write(buffer, offset, count); }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _inner.Dispose();
                var callback = _onClose;
                _onClose = null;
                callback?.Invoke();
            }
            base.Dispose(disposing);
        }
    }
}
