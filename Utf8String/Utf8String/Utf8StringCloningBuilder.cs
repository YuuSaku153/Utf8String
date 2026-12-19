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
        private const int StackLength = 13;

        [InlineArray(StackLength)]
        private struct StackBuffer
        {
            private byte[]? _element0;
        }

        private const int StartLength = 128;
        private int _nextLength;

        private StackBuffer _stackBuffer;
        private int _stackIndex;
        private int _stackPosition;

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
            _stackIndex = 0;
            _stackPosition = 0;
            for (int i = 0; i < StackLength; i++)
            {
                _stackBuffer[0] = null;
            }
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
                    var buffer = _stackBuffer[_stackIndex];
                    if (buffer == null)
                    {
                        buffer = ArrayPool<byte>.Shared.Rent(_nextLength);
                        _stackBuffer[_stackIndex] = buffer;
                        _nextLength = buffer.Length * 2;
                        _stackPosition = 0;
                    }

                    if (buffer.Length > _stackPosition)
                    {
                        var len = Math.Min(buffer.Length - _stackPosition, inSpan.Length);
                        inSpan.Slice(0, len).CopyTo(buffer.AsSpan(_stackPosition, len));
                        inSpan = inSpan.Slice(len);
                        _stackPosition += len;
                        Length += len;
                    }

                    if (buffer.Length <= _stackPosition)
                    {
                        if (_stackIndex < StackLength - 1)
                        {
                            _stackIndex++;
                            _stackPosition = 0;
                        }
                        else
                        {
                            var total = 0;
                            for (int i = 0; i < StackLength; i++)
                            {
                                total += _stackBuffer[i]?.Length ?? 0;
                            }

                            var position = 0;
                            var memory = new byte[total];
                            for (int i = 0; i < StackLength; i++)
                            {
                                var buf = _stackBuffer[i];
                                if (buf != null)
                                {
                                    buf.CopyTo(memory, position);
                                    position += buf.Length;
                                    ArrayPool<byte>.Shared.Return(buf);
                                    _stackBuffer[i] = null;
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
                for (int i = 0; i <= _stackIndex; i++)
                {
                    lastlength = _stackBuffer[i]?.Length ?? 0;
                    total += lastlength;
                }

                total -= lastlength - _stackPosition;

                if (total > 0)
                {
                    var position = 0;
                    var memory = new byte[total];
                    for (int i = 0; i <= _stackIndex; i++)
                    {
                        var buf = _stackBuffer[i];
                        if (buf != null)
                        {
                            var len = Math.Min(buf.Length, total - position);
                            buf.AsSpan().Slice(0, len).CopyTo(memory.AsSpan().Slice(position, len));
                            position += buf.Length;
                            ArrayPool<byte>.Shared.Return(buf);
                            _stackBuffer[i] = null;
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
                    for (int i = 0; i <= _stackIndex; i++)
                    {
                        var buf = _stackBuffer[i];
                        if (buf != null)
                        {
                            ArrayPool<byte>.Shared.Return(buf);
                            _stackBuffer[i] = null;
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
