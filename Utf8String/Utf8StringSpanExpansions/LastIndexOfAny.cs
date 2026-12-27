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
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定されたバイト値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOfAny(this Utf8StringSpan source, SearchValues<byte> anyOf)
        {
            return source._source.LastIndexOfAny(anyOf);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定されたバイト値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<byte> anyOf)
        {
            return source._source.LastIndexOfAny(anyOf);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified character values in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された文字値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">The character values to search for. / 検索する文字値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified character values, or -1 if not found.<br/>
        /// 指定された文字値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static int LastIndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<char> anyOf)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(anyOf.Length);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(anyOf.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified Unicode code points (Runes) in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された Unicode コードポイント（Rune）のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">A span of Unicode code points (Runes) to search for. / 検索する Unicode コードポイント（Rune）のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最後の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        public static int LastIndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<Rune> anyOf)
        {
            var maxByteCount = checked(anyOf.Length * 4);
            using var buffer1 = new BytesAllocator(maxByteCount, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            using var buffer2 = new IntsAllocator(anyOf.Length, stackalloc int[IntsAllocator.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified Utf8StringMemory in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で、指定された Utf8StringMemoryのいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to search. / 検索対象の Utf8StringSpan。</param>
        /// <param name="anyOf">A span of Utf8StringMemory to search for. / 検索する Utf8StringMemory のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最後の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        public static int LastIndexOfAny(this Utf8StringSpan source, params ReadOnlySpan<Utf8StringMemory> anyOf)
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
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        internal static int LastIndexOfAny(this Utf8StringSpan source, scoped in ReadOnlySpan<byte> anyBytesArray, scoped in ReadOnlySpan<int> bytesArrayLength, out int hitIndex)
        {
            if (bytesArrayLength.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            using var buffer = new BytesAllocator(bytesArrayLength.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;

            foreach (var length in bytesArrayLength)
            {
                if (length <= 0)
                {
                    hitIndex = startBytesLen;
                    return source.Length;
                }

                startBytes[startBytesLen] = anyBytesArray[trimBytesPos];
                trimBytesPos += length;
                startBytesLen++;
            }

            startBytes = startBytes.Slice(0, startBytesLen);

            var index = 0;
            var sliced = source._source;
            var limit = sliced.Length;

            while (limit > 0)
            {
                index = sliced.Slice(0, limit).LastIndexOfAny(startBytes);
                if (index < 0)
                {
                    break;
                }

                var candidate = sliced.Slice(index);
                trimBytesPos = 0;
                hitIndex = -1;

                foreach (var length in bytesArrayLength)
                {
                    if (candidate.Length >= length && candidate.Slice(0, length).SequenceEqual(anyBytesArray.Slice(trimBytesPos, length)))
                    {
                        return index;
                    }
                    trimBytesPos += length;
                    hitIndex++;
                }

                limit = index;
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches for the last occurrence of any of the specified search values within the <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> の中に、指定された検索値のいずれかが最後に出現する位置を検索します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSpan"/> instance to search.<br/><see cref="Utf8StringSpan"/> インスタンス。</param>
        /// <param name="searchValues">The set of values to search for.<br/>検索対象の値のセット。</param>
        /// <returns>The index of the last occurrence, or -1 if not found.<br/>最後の出現位置。見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOfAny(this Utf8StringSpan source, Utf8SearchValues searchValues)
        {
            return source.LastIndexOfAny(searchValues, out _);
        }

        internal static int LastIndexOfAny(this Utf8StringSpan source, Utf8SearchValues searchValues, out int hitIndex)
        {
            var searchBytes = searchValues.SearchBytes;
            var bytesArray = searchValues.BytesArray;
            var lengthOfBytesArray = searchValues.LengthOfBytesArray;
            var trimBytesPos = 0;
            var index = 0;
            var sliced = source._source;
            var limit = sliced.Length;

            while (limit > 0)
            {
                index = sliced.Slice(0, limit).LastIndexOfAny(searchBytes);
                if (index < 0)
                {
                    break;
                }

                var candidate = sliced.Slice(index);
                trimBytesPos = 0;
                hitIndex = -1;

                foreach (var length in lengthOfBytesArray)
                {
                    if (candidate.Length >= length && candidate.Slice(0, length).SequenceEqual(bytesArray.Slice(trimBytesPos, length)))
                    {
                        return index;
                    }
                    trimBytesPos += length;
                    hitIndex++;
                }

                limit = index;
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Searches for the last occurrence of any of the specified search values within the <see cref="Utf8StringSpan"/>.<br/>
        /// <see cref="Utf8StringSpan"/> の中に、指定された検索値のいずれかが最後に出現する位置を検索します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSpan"/> instance to search.<br/><see cref="Utf8StringSpan"/> インスタンス。</param>
        /// <param name="searchValues">The set of values to search for.<br/>検索対象の値のセット。</param>
        /// <returns>The index of the last occurrence, or -1 if not found.<br/>最後の出現位置。見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int LastIndexOfAny(this Utf8StringSpan source, Utf8StringMultiSpan searchValues)
        {
            return source.LastIndexOfAny(searchValues, out _);
        }

        internal static int LastIndexOfAny(this Utf8StringSpan source, Utf8StringMultiSpan searchValues, out int hitIndex)
        {
            if (searchValues.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            var startBytes = searchValues.StartBytes;
            var sliced = source._source;
            var limit = sliced.Length;

            while (limit > 0)
            {
                var index = sliced.Slice(0, limit).LastIndexOfAny(startBytes);
                if (index < 0)
                {
                    break;
                }

                var candidate = sliced.Slice(index);
                hitIndex = -1;

                for (int i = 0; i < searchValues.Length; i++)
                {
                    var length = searchValues[i].Length;
                    if (candidate.Length >= length && candidate.Slice(0, length).SequenceEqual(searchValues[i]))
                    {
                        hitIndex = i;
                        return index;
                    }
                }

                limit = index;
            }
            hitIndex = -1;
            return -1;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use LastIndexOfAny(ReadOnlySpan<char> anyOf) instead.", true)]
        public static int LastIndexOfAny(this Utf8StringSpan source, string anyOf)
        {
            throw new NotSupportedException();
        }

    }
}
