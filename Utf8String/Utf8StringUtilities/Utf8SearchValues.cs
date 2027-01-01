// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Provides a set of initialization methods for instances of the <see cref="Utf8SearchValues"/> `1 class.
    /// </summary>
    public unsafe sealed class Utf8SearchValues
    {
        private readonly ReadOnlyMemory<byte> _buffer;
        private readonly int _rengesLength;
        private readonly ReadOnlyMemory<byte> _concatenated;
        private readonly ReadOnlyMemory<byte> _startBytes;
        private readonly ReadOnlyMemory<byte> _endBytes;
        private readonly SearchValues<byte> _searchValues;

        private readonly ReadOnlyMemory<byte> _nibbleTable;
        private readonly Range _highNibbleTableSta;
        private readonly Range _lowNibbleTableSta;
        private readonly Range _highNibbleTableEnd;
        private readonly Range _lowNibbleTableEnd;

        internal ReadOnlySpan<byte> Concatenated => _concatenated.Span;
        internal ReadOnlySpan<Range> Ranges => MemoryMarshal.Cast<byte, Range>(_buffer.Span).Slice(0, _startBytes.Length);
        internal ReadOnlySpan<byte> StartBytes => _startBytes.Span;
        internal ReadOnlySpan<byte> EndBytes => _endBytes.Span;
        internal readonly int Count;
        internal readonly int MaxLength;
        internal SearchValues<byte> SearchBytes => _searchValues;
        internal ReadOnlySpan<Vector128<byte>> HighNibbleTableSta => MemoryMarshal.Cast<byte, Vector128<byte>>(_nibbleTable.Span[_highNibbleTableSta]);
        internal ReadOnlySpan<Vector128<byte>> LowNibbleTableSta => MemoryMarshal.Cast<byte, Vector128<byte>>(_nibbleTable.Span[_lowNibbleTableSta]);
        internal ReadOnlySpan<Vector128<byte>> HighNibbleTableEnd => MemoryMarshal.Cast<byte, Vector128<byte>>(_nibbleTable.Span[_highNibbleTableEnd]);
        internal ReadOnlySpan<Vector128<byte>> LowNibbleTableEnd => MemoryMarshal.Cast<byte, Vector128<byte>>(_nibbleTable.Span[_lowNibbleTableEnd]);

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8SearchValues"/> class with the specified values.<br/>
        /// 指定された値を使用して、<see cref="Utf8SearchValues"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="values">The set of values to search.<br/>
        /// 検索対象の値のセット。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value has a length of zero or less.<br/>
        /// 値の長さが 0 以下である場合、スローされます。</exception>
        [SkipLocalsInit]
        public Utf8SearchValues(IEnumerable<Utf8StringMemory> values) : this(values.ToArray())
        {
            
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8SearchValues"/> class with the specified values.<br/>
        /// 指定された値を使用して、<see cref="Utf8SearchValues"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="values">The set of values to search.<br/>
        /// 検索対象の値のセット。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value has a length of zero or less.<br/>
        /// 値の長さが 0 以下である場合、スローされます。</exception>
        [SkipLocalsInit]
        public Utf8SearchValues(params scoped ReadOnlySpan<Utf8StringMemory> values)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values.Length, nameof(values));

            var chunkCount = (values.Length + 7) / 8;
            long length = sizeof(Vector128<byte>) + (sizeof(Vector128<byte>) * chunkCount * 4) + 8;

            foreach (var s in values)
            {
                if (s.Length <= 0)
                {
                    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(s.Length, nameof(values));
                }

                length += (long)s.Length + 2 + sizeof(Range);
            }

            var buffer = new Memory<byte>(new byte[checked((int)length)]);
            var ranges = MemoryMarshal.Cast<byte, Range>(buffer.Span).Slice(0, values.Length);
            var endBytes = buffer.Slice(ranges.Length * sizeof(Range), values.Length);
            var startBytes = buffer.Slice(ranges.Length * sizeof(Range) + values.Length, values.Length);
            var connected = buffer.Slice(ranges.Length * sizeof(Range) + values.Length + values.Length);
            var startBytesSpan = startBytes.Span;
            var endBytesSpan = endBytes.Span;
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < values.Length; i++)
            {
                var slice = connected.Slice(position, values[i].Length).Span;
                values[i].CopyTo(slice);
                ranges[i] = new Range(position, position + slice.Length);
                startBytesSpan[i] = slice[0];
                endBytesSpan[i] = slice[^1];
                position += slice.Length;
                maxLength = Math.Max(maxLength, slice.Length);
            }

            connected = connected.Slice(0, position);

            _buffer = buffer;
            _rengesLength = ranges.Length;
            _concatenated = connected;
            _endBytes = endBytes;
            _startBytes = startBytes;
            Count = startBytes.Length;
            MaxLength = maxLength;
            _searchValues = SearchValues.Create(startBytes.Span.Slice(0, values.Length));

            var nibbleTable = buffer.Slice(ranges.Length * sizeof(Range) + startBytes.Length + endBytes.Length + connected.Length);
            var nibbleTableSpan = nibbleTable.Span;
            int alignment = sizeof(Vector128<byte>) - (int)((nint)Unsafe.AsPointer(ref nibbleTableSpan[0]) & (sizeof(Vector128<byte>) - 1));

            _nibbleTable = nibbleTable.Slice(alignment);
            nibbleTableSpan = nibbleTableSpan.Slice(alignment);

            _highNibbleTableSta = new Range(0, sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableSta = new Range(_highNibbleTableSta.End.Value, _highNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _highNibbleTableEnd = new Range(_lowNibbleTableSta.End.Value, _lowNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableEnd = new Range(_highNibbleTableEnd.End.Value, _highNibbleTableEnd.End.Value + sizeof(Vector128<byte>) * chunkCount);
            var highNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableSta]);
            var lowNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableSta]);
            var highNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableEnd]);
            var lowNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableEnd]);

            CreateNibbleTable(highNibbleTableStaSpan, lowNibbleTableStaSpan, startBytesSpan);
            CreateNibbleTable(highNibbleTableEndSpan, lowNibbleTableEndSpan, endBytesSpan);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8SearchValues"/> class with the specified values.<br/>
        /// 指定された値を使用して、<see cref="Utf8SearchValues"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="values">The set of values to search.<br/>
        /// 検索対象の値のセット。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value has a length of zero or less.<br/>
        /// 値の長さが 0 以下である場合、スローされます。</exception>
        [SkipLocalsInit]
        public Utf8SearchValues(scoped in Utf8StringMultiSpan values)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values.Count, nameof(values));

            var chunkCount = (values.Count + 7) / 8;
            long length = sizeof(Vector128<byte>) + (sizeof(Vector128<byte>) * chunkCount * 4) + 8;

            for (int i = 0; i < values.Count; i++)
            {
                length += (long)values[i].Length + 2 + sizeof(Range);
            }

            var buffer = new Memory<byte>(new byte[checked((int)length)]);
            var ranges = MemoryMarshal.Cast<byte, Range>(buffer.Span).Slice(0, values.Count);
            var endBytes = buffer.Slice(ranges.Length * sizeof(Range), values.Count);
            var startBytes = buffer.Slice(ranges.Length * sizeof(Range) + values.Count, values.Count);
            var connected = buffer.Slice(ranges.Length * sizeof(Range) + values.Count + values.Count);
            var startBytesSpan = startBytes.Span;
            var endBytesSpan = endBytes.Span;
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < values.Count; i++)
            {
                var slice = connected.Slice(position, values[i].Length).Span;
                values[i].CopyTo(slice);
                ranges[i] = new Range(position, position + slice.Length);
                startBytesSpan[i] = slice[0];
                endBytesSpan[i] = slice[^1];
                position += slice.Length;
                maxLength = Math.Max(maxLength, slice.Length);
            }

            connected = connected.Slice(0, position);

            _buffer = buffer;
            _rengesLength = ranges.Length;
            _concatenated = connected;
            _endBytes = endBytes;
            _startBytes = startBytes;
            Count = startBytes.Length;
            MaxLength = maxLength;
            _searchValues = SearchValues.Create(startBytes.Span.Slice(0, values.Count));

            var nibbleTable = buffer.Slice(ranges.Length * sizeof(Range) + startBytes.Length + endBytes.Length + connected.Length);
            var nibbleTableSpan = nibbleTable.Span;
            int alignment = sizeof(Vector128<byte>) - (int)((nint)Unsafe.AsPointer(ref nibbleTableSpan[0]) & (sizeof(Vector128<byte>) - 1));

            _nibbleTable = nibbleTable.Slice(alignment);
            nibbleTableSpan = nibbleTableSpan.Slice(alignment);

            _highNibbleTableSta = new Range(0, sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableSta = new Range(_highNibbleTableSta.End.Value, _highNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _highNibbleTableEnd = new Range(_lowNibbleTableSta.End.Value, _lowNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableEnd = new Range(_highNibbleTableEnd.End.Value, _highNibbleTableEnd.End.Value + sizeof(Vector128<byte>) * chunkCount);
            var highNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableSta]);
            var lowNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableSta]);
            var highNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableEnd]);
            var lowNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableEnd]);

            CreateNibbleTable(highNibbleTableStaSpan, lowNibbleTableStaSpan, startBytesSpan);
            CreateNibbleTable(highNibbleTableEndSpan, lowNibbleTableEndSpan, endBytesSpan);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8SearchValues"/> class with the specified values.<br/>
        /// 指定された値を使用して、<see cref="Utf8SearchValues"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="values">The set of values to search.<br/>
        /// 検索対象の値のセット。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value has a length of zero or less.<br/>
        /// 値の長さが 0 以下である場合、スローされます。</exception>
        [SkipLocalsInit]
        public Utf8SearchValues(params scoped ReadOnlySpan<char> values)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values.Length, nameof(values));

            var tmp = (stackalloc byte[4]);
            var chunkCount = (values.Length + 7) / 8;
            long length = sizeof(Vector128<byte>) + (sizeof(Vector128<byte>) * chunkCount * 4) + 8;

            for (int i = 0; i < values.Length; i++)
            {
                var bytesWritten = GetUtf8Bytes(new ReadOnlySpan<char>(in values[i]), tmp);
                length += (long)bytesWritten + 2 + sizeof(Range);
            }

            var buffer = new Memory<byte>(new byte[checked((int)length)]);
            var ranges = MemoryMarshal.Cast<byte, Range>(buffer.Span).Slice(0, values.Length);
            var endBytes = buffer.Slice(ranges.Length * sizeof(Range), values.Length);
            var startBytes = buffer.Slice(ranges.Length * sizeof(Range) + values.Length, values.Length);
            var connected = buffer.Slice(ranges.Length * sizeof(Range) + values.Length + values.Length);
            var startBytesSpan = startBytes.Span;
            var endBytesSpan = endBytes.Span;
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < values.Length; i++)
            {
                var slice = connected.Slice(position).Span;
                var bytesWritten = GetUtf8Bytes(new ReadOnlySpan<char>(in values[i]), slice);
                ranges[i] = new Range(position, position + bytesWritten);
                startBytesSpan[i] = slice[0];
                endBytesSpan[i] = slice[bytesWritten - 1];
                position += bytesWritten;
                maxLength = Math.Max(maxLength, bytesWritten);
            }

            connected = connected.Slice(0, position);

            _buffer = buffer;
            _rengesLength = ranges.Length;
            _concatenated = connected;
            _endBytes = endBytes;
            _startBytes = startBytes;
            Count = startBytes.Length;
            MaxLength = maxLength;
            _searchValues = SearchValues.Create(startBytes.Span.Slice(0, values.Length));

            var nibbleTable = buffer.Slice(ranges.Length * sizeof(Range) + startBytes.Length + endBytes.Length + connected.Length);
            var nibbleTableSpan = nibbleTable.Span;
            int alignment = sizeof(Vector128<byte>) - (int)((nint)Unsafe.AsPointer(ref nibbleTableSpan[0]) & (sizeof(Vector128<byte>) - 1));

            _nibbleTable = nibbleTable.Slice(alignment);
            nibbleTableSpan = nibbleTableSpan.Slice(alignment);

            _highNibbleTableSta = new Range(0, sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableSta = new Range(_highNibbleTableSta.End.Value, _highNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _highNibbleTableEnd = new Range(_lowNibbleTableSta.End.Value, _lowNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableEnd = new Range(_highNibbleTableEnd.End.Value, _highNibbleTableEnd.End.Value + sizeof(Vector128<byte>) * chunkCount);
            var highNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableSta]);
            var lowNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableSta]);
            var highNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableEnd]);
            var lowNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableEnd]);

            CreateNibbleTable(highNibbleTableStaSpan, lowNibbleTableStaSpan, startBytesSpan);
            CreateNibbleTable(highNibbleTableEndSpan, lowNibbleTableEndSpan, endBytesSpan);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8SearchValues"/> class with the specified values.<br/>
        /// 指定された値を使用して、<see cref="Utf8SearchValues"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="values">The set of values to search.<br/>
        /// 検索対象の値のセット。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value has a length of zero or less.<br/>
        /// 値の長さが 0 以下である場合、スローされます。</exception>
        [SkipLocalsInit]
        public Utf8SearchValues(params scoped ReadOnlySpan<Rune> values)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values.Length, nameof(values));

            var tmp = (stackalloc byte[4]);
            var chunkCount = (values.Length + 7) / 8;
            long length = sizeof(Vector128<byte>) + (sizeof(Vector128<byte>) * chunkCount * 4) + 8;

            for (int i = 0; i < values.Length; i++)
            {
                var bytesWritten = values[i].EncodeToUtf8(tmp);
                length += (long)bytesWritten + 2 + sizeof(Range);
            }

            var buffer = new Memory<byte>(new byte[checked((int)length)]);
            var ranges = MemoryMarshal.Cast<byte, Range>(buffer.Span).Slice(0, values.Length);
            var endBytes = buffer.Slice(ranges.Length * sizeof(Range), values.Length);
            var startBytes = buffer.Slice(ranges.Length * sizeof(Range) + values.Length, values.Length);
            var connected = buffer.Slice(ranges.Length * sizeof(Range) + values.Length + values.Length);
            var startBytesSpan = startBytes.Span;
            var endBytesSpan = endBytes.Span;
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < values.Length; i++)
            {
                var slice = connected.Slice(position).Span;
                var bytesWritten = values[i].EncodeToUtf8(slice);
                ranges[i] = new Range(position, position + bytesWritten);
                startBytesSpan[i] = slice[0];
                endBytesSpan[i] = slice[bytesWritten - 1];
                position += bytesWritten;
                maxLength = Math.Max(maxLength, bytesWritten);
            }

            connected = connected.Slice(0, position);

            _buffer = buffer;
            _rengesLength = ranges.Length;
            _concatenated = connected;
            _endBytes = endBytes;
            _startBytes = startBytes;
            Count = startBytes.Length;
            MaxLength = maxLength;
            _searchValues = SearchValues.Create(startBytes.Span.Slice(0, values.Length));

            var nibbleTable = buffer.Slice(ranges.Length * sizeof(Range) + startBytes.Length + endBytes.Length + connected.Length);
            var nibbleTableSpan = nibbleTable.Span;
            int alignment = sizeof(Vector128<byte>) - (int)((nint)Unsafe.AsPointer(ref nibbleTableSpan[0]) & (sizeof(Vector128<byte>) - 1));

            _nibbleTable = nibbleTable.Slice(alignment);
            nibbleTableSpan = nibbleTableSpan.Slice(alignment);

            _highNibbleTableSta = new Range(0, sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableSta = new Range(_highNibbleTableSta.End.Value, _highNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _highNibbleTableEnd = new Range(_lowNibbleTableSta.End.Value, _lowNibbleTableSta.End.Value + sizeof(Vector128<byte>) * chunkCount);
            _lowNibbleTableEnd = new Range(_highNibbleTableEnd.End.Value, _highNibbleTableEnd.End.Value + sizeof(Vector128<byte>) * chunkCount);
            var highNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableSta]);
            var lowNibbleTableStaSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableSta]);
            var highNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_highNibbleTableEnd]);
            var lowNibbleTableEndSpan = MemoryMarshal.Cast<byte, Vector128<byte>>(nibbleTableSpan[_lowNibbleTableEnd]);

            CreateNibbleTable(highNibbleTableStaSpan, lowNibbleTableStaSpan, startBytesSpan);
            CreateNibbleTable(highNibbleTableEndSpan, lowNibbleTableEndSpan, endBytesSpan);
        }

        [SkipLocalsInit]
        private unsafe void CreateNibbleTable(Span<Vector128<byte>> highNibbleTable, Span<Vector128<byte>> lowNibbleTable, ReadOnlySpan<byte> startBytes)
        {
            var tableSpan = stackalloc byte[32];
            var highTableSpan = &tableSpan[0];
            var lowTableSpan = &tableSpan[16];

            for (int chunkIndex = 0; chunkIndex < highNibbleTable.Length; chunkIndex++)
            {
                var remainingCount = Math.Min(8, startBytes.Length - chunkIndex * 8);
                var values = startBytes.Slice(chunkIndex * 8, remainingCount);

                Unsafe.InitBlock(tableSpan, 0, 32);
                byte flag = 1;
                for (int i = 0; i < remainingCount; i++)
                {
                    highTableSpan[(values[i] & 0xF0) >> 4] |= flag;
                    lowTableSpan[values[i] & 0x0F] |= flag;
                    flag <<= 1;
                }

                highNibbleTable[chunkIndex] = Vector128.LoadUnsafe(in highTableSpan[0]);
                lowNibbleTable[chunkIndex] = Vector128.LoadUnsafe(in lowTableSpan[0]);
            }
        }

        /// <summary>
        /// Converts UTF-16 characters to UTF-8 bytes and returns the number of bytes written.<br/>
        /// UTF-16 文字を UTF-8 バイトに変換し、書き込まれたバイト数を返します。
        /// </summary>
        /// <param name="source">The source UTF-16 character span to convert.<br/>
        /// 変換する UTF-16 文字のスパン。</param>
        /// <param name="destination">The destination byte buffer for UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータの宛先バイトバッファ。</param>
        /// <param name="replaceInvalidSequences">Whether to replace invalid character sequences.<br/>
        /// 無効な文字シーケンスを置換するかどうか。</param>
        /// <returns>The number of bytes written to the destination buffer.<br/>
        /// 宛先バッファに書き込まれたバイト数。</returns>
        /// <exception cref="InternalBufferOverflowException">Thrown when the destination buffer is too small to hold the UTF-8 encoded data.<br/>
        /// 宛先バッファが UTF-8 エンコードされたデータを保持するのに小さすぎる場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        private static int GetUtf8Bytes(scoped in ReadOnlySpan<char> source, scoped in Span<byte> destination, bool replaceInvalidSequences = false)
        {
            var result = System.Text.Unicode.Utf8.FromUtf16(source, destination, out int charsRead, out int bytesWritten, replaceInvalidSequences);
            if (result == System.Buffers.OperationStatus.Done)
            {
                return bytesWritten;
            }
            else if (result == System.Buffers.OperationStatus.DestinationTooSmall)
            {
                throw new InternalBufferOverflowException();
            }
            else
            {
                throw new EncoderFallbackException("char is invalid.");
            }
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use Utf8SearchValues(params scoped ReadOnlySpan<Utf8StringMemory> values) instead.", true)]
        public Utf8SearchValues(string values)
        {
            throw new NotSupportedException();
        }

    }
}

