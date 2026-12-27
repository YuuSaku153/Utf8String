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
    public sealed class Utf8SearchValues
    {
        private readonly byte[] _bytesArray;
        private readonly int[] _positionOfBytesArray;
        private readonly int[] _lengthOfBytesArray;
        private readonly byte[] _startBytes;
        private SearchValues<byte> _searchValues;
        private Vector128<byte>[] _highNibbleTable;
        private Vector128<byte>[] _lowNibbleTable;

        internal ReadOnlySpan<byte> BytesArray => _bytesArray;
        internal ReadOnlySpan<int> PositionOfBytesArray => _positionOfBytesArray;
        internal ReadOnlySpan<int> LengthOfBytesArray => _lengthOfBytesArray;
        internal ReadOnlySpan<byte> StartBytes => _startBytes;
        internal SearchValues<byte> SearchBytes => _searchValues;
        internal ReadOnlySpan<Vector128<byte>> HighNibbleTable => _highNibbleTable;
        internal ReadOnlySpan<Vector128<byte>> LowNibbleTable => _lowNibbleTable;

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

            long maxByteCountLong = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i].Length <= 0)
                {
                    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values[i].Length, nameof(values));
                }

                maxByteCountLong += values[i].Length;
            }

            var maxByteCount = checked((int)maxByteCountLong);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(values.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
           
            Utf8String.ConcatenateUtf8Strings(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new IntsAllocator(lengthOfBytesArray.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            using var buffer4 = new BytesAllocator(lengthOfBytesArray.Length, stackalloc byte[IntsAllocator.IntsStackAllocLength]);
            var positionOfBytesArray = buffer3.Span;
            var startBytes = buffer4.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                positionOfBytesArray[startBytesLen] = trimBytesPos;
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _positionOfBytesArray = positionOfBytesArray.ToArray();
            _startBytes = startBytes.ToArray();
            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));

            var chunkCount = (_startBytes.Length + 7) / 8;
            _highNibbleTable = new Vector128<byte>[chunkCount];
            _lowNibbleTable = new Vector128<byte>[chunkCount];

            CreateNibbleTable(chunkCount, startBytes);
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
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(values.Length, nameof(values));

            int maxByteCountLong = 0;
            for (int i = 0; i < values.Length; i++)
            {
                maxByteCountLong += values[i].Length;
            }

            var maxByteCount = maxByteCountLong;
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(values.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
           
            Utf8String.ConcatenateUtf8Strings(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new IntsAllocator(lengthOfBytesArray.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            using var buffer4 = new BytesAllocator(lengthOfBytesArray.Length, stackalloc byte[IntsAllocator.IntsStackAllocLength]);
            var positionOfBytesArray = buffer3.Span;
            var startBytes = buffer4.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                positionOfBytesArray[startBytesLen] = trimBytesPos;
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _positionOfBytesArray = positionOfBytesArray.ToArray();
            _startBytes = startBytes.ToArray();
            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));

            var chunkCount = (_startBytes.Length + 7) / 8;
            _highNibbleTable = new Vector128<byte>[chunkCount];
            _lowNibbleTable = new Vector128<byte>[chunkCount];

            CreateNibbleTable(chunkCount, startBytes);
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

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(values.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(values.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new IntsAllocator(lengthOfBytesArray.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            using var buffer4 = new BytesAllocator(lengthOfBytesArray.Length, stackalloc byte[IntsAllocator.IntsStackAllocLength]);
            var positionOfBytesArray = buffer3.Span;
            var startBytes = buffer4.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                positionOfBytesArray[startBytesLen] = trimBytesPos;
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _positionOfBytesArray = positionOfBytesArray.ToArray();
            _startBytes = startBytes.ToArray();
            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));

            var chunkCount = (_startBytes.Length + 7) / 8;
            _highNibbleTable = new Vector128<byte>[chunkCount];
            _lowNibbleTable = new Vector128<byte>[chunkCount];

            CreateNibbleTable(chunkCount, startBytes);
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

            var maxByteCount = values.Length * 4;
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(values.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new IntsAllocator(lengthOfBytesArray.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            using var buffer4 = new BytesAllocator(lengthOfBytesArray.Length, stackalloc byte[IntsAllocator.IntsStackAllocLength]);
            var positionOfBytesArray = buffer3.Span;
            var startBytes = buffer4.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                positionOfBytesArray[startBytesLen] = trimBytesPos;
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _positionOfBytesArray = positionOfBytesArray.ToArray();
            _startBytes = startBytes.ToArray();
            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));

            var chunkCount = (_startBytes.Length + 7) / 8;
            _highNibbleTable = new Vector128<byte>[chunkCount];
            _lowNibbleTable = new Vector128<byte>[chunkCount];

            CreateNibbleTable(chunkCount, startBytes);
        }

        [SkipLocalsInit]
        private unsafe void CreateNibbleTable(int chunkCount, ReadOnlySpan<byte> startBytes)
        {
            var tableSpan = stackalloc byte[32];
            var highTableSpan = &tableSpan[0];
            var lowTableSpan = &tableSpan[16];

            for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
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

                _highNibbleTable[chunkIndex] = Vector128.LoadUnsafe(in highTableSpan[0]);
                _lowNibbleTable[chunkIndex] = Vector128.LoadUnsafe(in lowTableSpan[0]);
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

