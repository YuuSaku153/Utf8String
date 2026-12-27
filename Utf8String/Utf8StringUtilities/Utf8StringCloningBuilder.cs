// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// A builder for efficiently constructing UTF-8 strings by cloning and accumulating byte data.<br/>
    /// バイトデータをクローンして蓄積することで、効率的に UTF-8 文字列を構築するためのビルダー。
    /// </summary>
    public class Utf8StringCloningBuilder : IDisposable
    {
        private const int QueueLength = 13;

        [InlineArray(QueueLength)]
        private struct QueueBuffer
        {
            private byte[]? _element0;
        }

        private const int StartLength = 128;
        private int _nextLength;

        private QueueBuffer _queueBuffer;
        private int _queueIndex;
        private int _queuePosition;

        private bool _largeFlag;
        private byte[] _largeBuffer;
        private int _largePosition;

        private Utf8StringBuilder _builder;
        private bool disposedValue;

        /// <summary>
        /// Length.
        /// </summary>
        public long Length { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringCloningBuilder"/> struct.<br/>
        /// <see cref="Utf8StringCloningBuilder"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        public Utf8StringCloningBuilder()
        {
            disposedValue = false;
            _builder = new();
            Length = 0;
            _largeFlag = false;
            _largeBuffer = Array.Empty<byte>();
            _largePosition = 0;
            _nextLength = StartLength;
            _queueIndex = 0;
            _queuePosition = 0;
            for (int i = 0; i < QueueLength; i++)
            {
                _queueBuffer[i] = null;
            }
        }

        /// <summary>
        /// Removes all appended bytes so the builder can be reused.<br/>
        /// 追加されたすべてのバイトを削除し、ビルダーを再利用できるようにします。
        /// </summary>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public void Clear()
        {
            if (disposedValue)
            {
                throw new ObjectDisposedException(nameof(Utf8StringCloningBuilder));
            }

            for (int i = 0; i < QueueLength; i++)
            {
                var buf = _queueBuffer[i];
                if (buf != null)
                {
                    ArrayPool<byte>.Shared.Return(buf);
                    _queueBuffer[i] = null;
                }
            }

            if (_largeBuffer != null && _largeBuffer.Length > 0)
            {
                ArrayPool<byte>.Shared.Return(_largeBuffer);
            }

            _builder = new Utf8StringBuilder();
            _largeFlag = false;
            _largeBuffer = Array.Empty<byte>();
            _largePosition = 0;
            _nextLength = StartLength;
            _queueIndex = 0;
            _queuePosition = 0;
            Length = 0;
        }

        /// <summary>
        /// Appends a single byte value to the builder.<br/>
        /// ビルダーに単一の byte 値を付加します。
        /// </summary>
        /// <param name="value">The byte value to append.<br/>付加するバイト値。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public void Append(byte value)
        {
            Append(new ReadOnlySpan<byte>(in value));
        }

        /// <summary>
        /// Appends a single char value to the builder.<br/>
        /// ビルダーに単一の char 値を付加します。
        /// </summary>
        /// <param name="value">The byte value to append.<br/>付加するバイト値。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        [SkipLocalsInit]
        public void Append(char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            Append(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Appends a single Rune value to the builder.<br/>
        /// ビルダーに単一の Rune 値を付加します。
        /// </summary>
        /// <param name="value">The byte value to append.<br/>付加するバイト値。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        [SkipLocalsInit]
        public void Append(Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            Append(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Appends the UTF-8 encoding of the specified string to the builder.<br/>
        /// 指定された文字列の UTF-8 エンコードをビルダーに付加します。
        /// </summary>
        /// <param name="value">The string to encode and append. <see langword="null" /> or an empty string appends nothing.<br/>
        /// エンコードして追加する文字列。<see langword="null" /> または空文字列の場合は何も追加されません。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public void Append(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            int maxByteCount = Encoding.UTF8.GetMaxByteCount(value.Length);
            using var bytes = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            int bytesWriten = Encoding.UTF8.GetBytes(value, bytes.Span);
            Append(bytes.Span.Slice(0, bytesWriten));
        }

        /// <summary>
        /// Appends the contents of a Utf8StringSpan to the builder.<br/>
        /// Utf8StringSpan の内容をビルダーに付加します。
        /// </summary>
        /// <param name="span">The Utf8StringSpan containing UTF-8 data to append.<br/>
        /// 
        /// 付加する UTF-8 データを含む Utf8StringSpan。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public void Append(scoped Utf8StringSpan span)
        {
            if (disposedValue)
            {
                throw new ObjectDisposedException(nameof(Utf8StringCloningBuilder));
            }

            var inSpan = span.AsSpan();

            if (!_largeFlag)
            {
                while (inSpan.Length > 0)
                {
                    var buffer = _queueBuffer[_queueIndex];
                    if (buffer == null)
                    {
                        buffer = ArrayPool<byte>.Shared.Rent(_nextLength);
                        _queueBuffer[_queueIndex] = buffer;
                        _nextLength = buffer.Length * 2;
                        _queuePosition = 0;
                    }

                    if (buffer.Length > _queuePosition)
                    {
                        var len = Math.Min(buffer.Length - _queuePosition, inSpan.Length);
                        inSpan.Slice(0, len).CopyTo(buffer.AsSpan(_queuePosition, len));
                        inSpan = inSpan.Slice(len);
                        _queuePosition += len;
                        Length += len;
                    }

                    if (buffer.Length <= _queuePosition)
                    {
                        if (_queueIndex < QueueLength - 1)
                        {
                            _queueIndex++;
                            _queuePosition = 0;
                        }
                        else
                        {
                            var total = 0;
                            for (int i = 0; i < QueueLength; i++)
                            {
                                total += _queueBuffer[i]?.Length ?? 0;
                            }

                            var position = 0;
                            var memory = new byte[total];
                            for (int i = 0; i < QueueLength; i++)
                            {
                                var buf = _queueBuffer[i];
                                if (buf != null)
                                {
                                    buf.CopyTo(memory, position);
                                    position += buf.Length;
                                    ArrayPool<byte>.Shared.Return(buf);
                                    _queueBuffer[i] = null;
                                }
                            }

                            _builder.Append(memory);
                            _largeFlag = true;
                            _largePosition = 0;
                            _largeBuffer = ArrayPool<byte>.Shared.Rent(1024 * 1024);
                            break;
                        }
                    }
                }
            }

            if (_largeFlag)
            {
                while (inSpan.Length > 0)
                {
                    if (_largeBuffer.Length <= _largePosition)
                    {
                        var memory = new byte[_largePosition];
                        _largeBuffer.AsSpan(0, _largePosition).CopyTo(memory);
                        _builder.Append(memory);
                        _largePosition = 0;
                    }

                    if (_largeBuffer.Length > _largePosition)
                    {
                        var len = Math.Min(_largeBuffer.Length - _largePosition, inSpan.Length);
                        inSpan.Slice(0, len).CopyTo(_largeBuffer.AsSpan(_largePosition, len));
                        inSpan = inSpan.Slice(len);
                        _largePosition += len;
                        Length += len;
                    }
                }
            }
        }

        /// <summary>
        /// Appends the contents of a Utf8StringSequence to the builder.<br/>
        /// Utf8StringSequence の内容をビルダーに付加します。
        /// </summary>
        /// <param name="sequence">The Utf8StringSequence containing UTF-8 data to append.<br/>
        /// 付加する UTF-8 データを含む Utf8StringSequence。</param>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public void Append(in Utf8StringSequence sequence)
        {
            if (sequence.Length > 0)
            {
                var sequencesl = sequence.Slice(0);

                if (sequencesl.IsSingleSegment)
                {
                    Append(sequencesl.FirstSpan);
                }
                else
                {
                    foreach (var segment in sequencesl.AsSequence())
                    {
                        Append(segment.Span);
                    }
                }
            }
        }

        /// <summary>
        /// Creates a Utf8StringSequence from the accumulated bytes and disposes the builder.<br/>
        /// 蓄積されたバイトから Utf8StringSequence を作成し、ビルダーを破棄します。
        /// </summary>
        /// <returns>A Utf8StringSequence containing all appended bytes.<br/>
        /// 付加されたすべてのバイトを含む Utf8StringSequence。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public Utf8StringSequence ToStringSequence()
        {
            if (disposedValue)
            {
                throw new ObjectDisposedException(nameof(Utf8StringCloningBuilder));
            }

            disposedValue = true;

            if (!_largeFlag)
            {
                var lastlength = 0;
                var total = 0;
                for (int i = 0; i <= _queueIndex; i++)
                {
                    lastlength = _queueBuffer[i]?.Length ?? 0;
                    total += lastlength;
                }

                total -= lastlength - _queuePosition;

                if (total > 0)
                {
                    var position = 0;
                    var memory = new byte[total];
                    for (int i = 0; i <= _queueIndex; i++)
                    {
                        var buf = _queueBuffer[i];
                        if (buf != null)
                        {
                            var len = Math.Min(buf.Length, total - position);
                            buf.AsSpan().Slice(0, len).CopyTo(memory.AsSpan().Slice(position, len));
                            position += buf.Length;
                            ArrayPool<byte>.Shared.Return(buf);
                            _queueBuffer[i] = null;
                        }
                    }

                    _builder.Append(memory);
                }
            }
            else
            {
                if (_largePosition > 0)
                {
                    var memory = new byte[_largePosition];
                    _largeBuffer.AsSpan(0, _largePosition).CopyTo(memory);
                    _builder.Append(memory);
                    _largePosition = 0;
                }

                ArrayPool<byte>.Shared.Return(_largeBuffer);
                _largeBuffer = null!;
            }

            return _builder.AsStringSequence();
        }

        /// <summary>
        /// Copies the accumulated bytes into the destination without consuming the builder.<br/>
        /// ビルダーを消費せずに、蓄積されたバイトをコピー先にコピーします。
        /// </summary>
        /// <param name="destination">The destination buffer, which must be at least <see cref="Length"/> bytes long.<br/>
        /// <see cref="Length"/> 以上の長さを持つコピー先バッファ。</param>
        /// <returns>The number of bytes copied.<br/>コピーされたバイト数。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="destination"/> is too short.<br/>
        /// <paramref name="destination"/> が短すぎる場合にスローされます。</exception>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public int CopyTo(Span<byte> destination)
        {
            if (disposedValue)
            {
                throw new ObjectDisposedException(nameof(Utf8StringCloningBuilder));
            }

            if (destination.Length < Length)
            {
                throw new ArgumentException($"Destination is shorter than the accumulated length ({Length}).", nameof(destination));
            }

            int position = 0;
            if (!_largeFlag)
            {
                for (int i = 0; i <= _queueIndex; i++)
                {
                    var buf = _queueBuffer[i];
                    if (buf == null)
                    {
                        break;
                    }

                    var len = i == _queueIndex ? _queuePosition : buf.Length;
                    buf.AsSpan(0, len).CopyTo(destination.Slice(position, len));
                    position += len;
                }
            }
            else
            {
                foreach (var segment in _builder.AsStringSequence().AsSequence())
                {
                    segment.Span.CopyTo(destination.Slice(position, segment.Length));
                    position += segment.Length;
                }

                _largeBuffer.AsSpan(0, _largePosition).CopyTo(destination.Slice(position, _largePosition));
                position += _largePosition;
            }

            return position;
        }

        /// <summary>
        /// Decodes the accumulated bytes as UTF-8 without consuming the builder.<br/>
        /// ビルダーを消費せずに、蓄積されたバイトを UTF-8 としてデコードします。
        /// </summary>
        /// <returns>The decoded string.<br/>デコードされた文字列。</returns>
        /// <exception cref="ObjectDisposedException">Thrown when the builder has already been disposed.<br/>
        /// ビルダーが既に破棄されている場合にスローされます。</exception>
        public override string ToString()
        {
            if (disposedValue)
            {
                throw new ObjectDisposedException(nameof(Utf8StringCloningBuilder));
            }

            if (Length == 0)
            {
                return string.Empty;
            }

            var buffer = ArrayPool<byte>.Shared.Rent((int)Length);
            try
            {
                CopyTo(buffer);
                return Encoding.UTF8.GetString(buffer, 0, (int)Length);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        /// <summary>
        /// Dispose
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                disposedValue = true;

                if (disposing)
                {
                    for (int i = 0; i <= _queueIndex; i++)
                    {
                        var buf = _queueBuffer[i];
                        if (buf != null)
                        {
                            ArrayPool<byte>.Shared.Return(buf);
                            _queueBuffer[i] = null;
                        }
                    }

                    if (_largeBuffer != null)
                    {
                        ArrayPool<byte>.Shared.Return(_largeBuffer);
                        _largeBuffer = null!;
                    }
                }
            }
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
