// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAny(this Utf8StringSpan source, SearchValues<byte> anyOf)
        {
            return source._source.IndexOfAny(anyOf);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定されたバイト値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<byte> anyOf)
        {
            return source._source.IndexOfAny(anyOf);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified character values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された文字値のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The character values to search for. / 検索する文字値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified character values, or -1 if not found.<br/>
        /// 指定された文字値のいずれかの最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static int IndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<char> anyOf)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(anyOf.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(anyOf.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.IndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified Unicode code points (Runes) in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された Unicode コードポイント（Rune）のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">A span of Unicode code points (Runes) to search for. / 検索する Unicode コードポイント（Rune）のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最初の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        [SkipLocalsInit]
        public static int IndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<Rune> anyOf)
        {
            var maxByteCount = checked(anyOf.Length * 4);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(anyOf.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.IndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }


        /// <summary>
        /// Searches for the first occurrence of any of the specified Utf8StringMemory in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された Utf8StringMemory のいずれかの最初の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">A span of Utf8StringMemory to search for. / 検索する Utf8StringMemory のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最初の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        [SkipLocalsInit]
        public static int IndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<Utf8StringMemory> anyOf)
        {
            long maxByteCountLong = 0;
            for (int i = 0; i < anyOf.Length; i++)
            {
                maxByteCountLong += anyOf[i].Length;
            }
            var maxByteCount = checked((int)maxByteCountLong);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(anyOf.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateUtf8Strings(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.IndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        [SkipLocalsInit]
        internal static int IndexOfAny(this Utf8StringSpan source, scoped in ReadOnlySpan<byte> anyBytesArray, scoped in ReadOnlySpan<int> lengthOfBytesArray, out int hitIndex)
        {
            if (lengthOfBytesArray.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            using var buffer2 = new IntsAllocator(lengthOfBytesArray.Length, stackalloc int[128]);
            using var buffer = new BytesAllocator(lengthOfBytesArray.Length, stackalloc byte[128]);
            var positionOfBytesArray = buffer2.Span;
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in lengthOfBytesArray)
            {
                if (length <= 0)
                {
                    hitIndex = startBytesLen;
                    return 0;
                }

                positionOfBytesArray[startBytesLen] = trimBytesPos;
                startBytes[startBytesLen] = anyBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);

            var workLength = SpanAdvanceToAnyHelper.GetWorkMemoryLength(startBytes);
            using var workmem = new BytesAllocator(workLength + ((startBytes.Length + 7) >> 3), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var reader = new SpanAdvanceToAnyHelper(source, startBytes, workmem.Span);
            var result = workmem.Span.Slice(workLength);

            while (reader.TryAdvanceToAny(result))
            {
                for (int i = 0; i < result.Length; i++)
                {
                    uint valueFlags = result[i];

                    while (valueFlags != 0)
                    {
                        int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + (i << 3);
                        var length = lengthOfBytesArray[valueIndex];
                        
                        if (length == 1)
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        var charcter = anyBytesArray.Slice(positionOfBytesArray[valueIndex], length);
                        if (reader.IsNext(charcter))
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        valueFlags &= valueFlags - 1;
                    }
                }
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any value in the specified search values within the UTF-8 string span.<br/>
        /// 指定された検索値内の任意の値の最初の出現を UTF-8 文字列スパン内で検索します。
        /// </summary>
        /// <param name="source">The UTF-8 string span to search.<br/>
        /// 検索対象の UTF-8 文字列スパン。</param>
        /// <param name="searchValues">The values to search for.<br/>
        /// 検索対象の値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found.<br/>
        /// 最初の出現のゼロベースのインデックス、または見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAny(this Utf8StringSpan source, Utf8SearchValues searchValues)
        {
            return source.IndexOfAny(searchValues, out _);
        }

        [SkipLocalsInit]
        internal static int IndexOfAny(in this Utf8StringSpan source, Utf8SearchValues searchValues, out int hitIndex)
        {
            var startBytes = searchValues.StartBytes;
            var workLength = SpanAdvanceToAnyHelper.GetWorkMemoryLength(startBytes);
            using var workmem = new BytesAllocator(workLength + ((startBytes.Length + 7) >> 3), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var reader = new SpanAdvanceToAnyHelper(source, searchValues, workmem.Span);
            var result = workmem.Span.Slice(workLength);

            var bytesArray = searchValues.BytesArray;
            var positionOfBytesArray = searchValues.PositionOfBytesArray;
            var lengthOfBytesArray = searchValues.LengthOfBytesArray;

            while (reader.TryAdvanceToAny(result))
            {
                for (int i = 0; i < result.Length; i++)
                {
                    uint valueFlags = result[i];

                    while (valueFlags != 0)
                    {
                        int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + (i << 3);
                        var length = lengthOfBytesArray[valueIndex];

                        if (length == 1)
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        var charcter = bytesArray.Slice(positionOfBytesArray[valueIndex], length);
                        if (reader.IsNext(charcter))
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        valueFlags &= valueFlags - 1;
                    }
                }
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of any value in the specified search values within the UTF-8 string span.<br/>
        /// 指定された検索値内の任意の値の最初の出現を UTF-8 文字列スパン内で検索します。
        /// </summary>
        /// <param name="source">The UTF-8 string span to search.<br/>
        /// 検索対象の UTF-8 文字列スパン。</param>
        /// <param name="searchValues">The values to search for.<br/>
        /// 検索対象の値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found.<br/>
        /// 最初の出現のゼロベースのインデックス、または見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int IndexOfAny(this Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues)
        {
            return source.IndexOfAny(searchValues, out _);
        }

        [SkipLocalsInit]
        internal static int IndexOfAny(this Utf8StringSpan source, scoped in Utf8StringMultiSpan searchValues, out int hitIndex)
        {
            if (searchValues.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            var startBytes = searchValues.StartBytes;
            var workLength = SpanAdvanceToAnyHelper.GetWorkMemoryLength(startBytes);
            using var workmem = new BytesAllocator(workLength + ((startBytes.Length + 7) >> 3), stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var reader = new SpanAdvanceToAnyHelper(source, startBytes, workmem.Span);
            var result = workmem.Span.Slice(workLength);

            while (reader.TryAdvanceToAny(result))
            {
                for (int i = 0; i < result.Length; i++)
                {
                    uint valueFlags = result[i];

                    while (valueFlags != 0)
                    {
                        int valueIndex = BitOperations.TrailingZeroCount(valueFlags) + (i << 3);
                        var length = searchValues[valueIndex].Length;

                        if (length == 1)
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        if (reader.IsNext(searchValues[valueIndex]))
                        {
                            hitIndex = valueIndex;
                            return reader.Position;
                        }

                        valueFlags &= valueFlags - 1;
                    }
                }
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use IndexOfAny(ReadOnlySpan<char> anyOf) instead.", true)]
        public static int IndexOfAny(this Utf8StringSpan self, string anyOf)
        {
            throw new NotSupportedException();
        }

    }
}
