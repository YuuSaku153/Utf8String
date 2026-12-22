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
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Provides a set of initialization methods for instances of the <see cref="Utf8SearchValues"/> `1 class.
    /// </summary>
    public sealed class Utf8SearchValues
    {
        private readonly byte[] _bytesArray;
        private readonly int[] _lengthOfBytesArray;
        private SearchValues<byte> _searchValues;

        internal ReadOnlySpan<byte> BytesArray => _bytesArray;
        internal ReadOnlySpan<int> LengthOfBytesArray => _lengthOfBytesArray;
        internal SearchValues<byte> SearchBytes => _searchValues;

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
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(values.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateUtf8Strings(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new AllocBytes(lengthOfBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer3.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));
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
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(values.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new AllocBytes(lengthOfBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer3.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));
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
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(values.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(values, ref bytesArray, ref lengthOfBytesArray);
            _bytesArray = bytesArray.ToArray();
            _lengthOfBytesArray = lengthOfBytesArray.ToArray();

            using var buffer3 = new AllocBytes(lengthOfBytesArray.Length, stackalloc byte[128]);
            var startBytes = buffer3.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in _lengthOfBytesArray)
            {
                startBytes[startBytesLen] = _bytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            _searchValues = SearchValues.Create(startBytes.Slice(0, startBytesLen));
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

