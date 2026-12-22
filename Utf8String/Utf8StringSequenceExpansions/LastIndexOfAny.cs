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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        public static long LastIndexOfAny(in this Utf8StringSequence source, SearchValues<byte> anyOf)
        {
            var reader = new SequenceReader<byte>(source);
            long lastIndex = -1;

            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var index = span.LastIndexOfAny(anyOf);

                if (index >= 0)
                {
                    lastIndex = reader.Consumed + index;
                }

                reader.Advance(span.Length);
            }
            return lastIndex;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified byte values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定されたバイト値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="anyOf">The byte values to search for. / 検索するバイト値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified byte values, or -1 if not found.<br/>
        /// 指定されたバイト値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        public static long LastIndexOfAny(in this Utf8StringSequence source, params ReadOnlySpan<byte> anyOf)
        {
            var reader = new SequenceReader<byte>(source);
            long lastIndex = -1;

            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                var index = span.LastIndexOfAny(anyOf);

                if (index >= 0)
                {
                    lastIndex = reader.Consumed + index;
                }

                reader.Advance(span.Length);
            }
            return lastIndex;
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified character values in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定された文字値のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="anyOf">The character values to search for. / 検索する文字値。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified character values, or -1 if not found.<br/>
        /// 指定された文字値のいずれかの最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static long LastIndexOfAny(in this Utf8StringSequence source, params ReadOnlySpan<char> anyOf)
        {
            var maxByteCount = Encoding.UTF8.GetMaxByteCount(anyOf.Length);
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(anyOf.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateCharsToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified Unicode code points (Runes) in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定された Unicode コードポイント（Rune）のいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="anyOf">A span of Unicode code points (Runes) to search for. / 検索する Unicode コードポイント（Rune）のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最後の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        [SkipLocalsInit]
        public static long LastIndexOfAny(in this Utf8StringSequence source, params ReadOnlySpan<Rune> anyOf)
        {
            var maxByteCount = checked(anyOf.Length * 4);
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(anyOf.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateRunesToUtf8(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        /// <summary>
        /// Searches for the first occurrence of any of the specified Utf8StringMemory in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で、指定された Utf8StringMemoryのいずれかの最後の出現位置を検索します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="anyOf">A span of Utf8StringMemory to search for. / 検索する Utf8StringMemory のスパン。</param>
        /// <returns>
        /// The zero-based index of the first occurrence of any of the specified Runes, if found; otherwise, -1.<br/>
        /// 指定された Rune のいずれかが見つかった場合は、その最後の出現位置のゼロベースのインデックス。見つからない場合は -1。
        /// </returns>
        [SkipLocalsInit]
        public static long LastIndexOfAny(in this Utf8StringSequence source, params ReadOnlySpan<Utf8StringMemory> anyOf)
        {
            long maxByteCountLong = 0;
            for (int i = 0; i < anyOf.Length; i++)
            {
                maxByteCountLong += anyOf[i].Length;
            }
            var maxByteCount = checked((int)maxByteCountLong);
            using var buffer1 = new AllocBytes(maxByteCount, stackalloc byte[AllocBytes.BytesStackAllocLength]);
            using var buffer2 = new AllocInts(anyOf.Length, stackalloc int[AllocInts.IntsStackAllocLength]);
            var bytesArray = buffer1.Span;
            var lengthOfBytesArray = buffer2.Span;
            Utf8String.ConcatenateUtf8Strings(anyOf, ref bytesArray, ref lengthOfBytesArray);
            return source.LastIndexOfAny(bytesArray, lengthOfBytesArray, out _);
        }

        [SkipLocalsInit]
        private static long LastIndexOfAny(in this Utf8StringSequence source, scoped in ReadOnlySpan<byte> anyBytesArray, scoped in ReadOnlySpan<int> bytesArrayLength, out int hitIndex)
        {
            if (bytesArrayLength.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            using var buffer = new AllocBytes(bytesArrayLength.Length, stackalloc byte[128]);
            var startBytes = buffer.Span;
            var startBytesLen = 0;
            var trimBytesPos = 0;
            var reader = new SequenceReader<byte>(source);
            var found = true;
            var lastHitIndex = -1;
            long lastIndex = -1;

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

            while (reader.TryAdvanceToAny(startBytes, advancePastDelimiter: false))
            {
                hitIndex = -1;
                trimBytesPos = 0;
                found = false;

                foreach (var length in bytesArrayLength)
                {
                    hitIndex++;
                    if (reader.Length >= length)
                    {
                        var charcter = anyBytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (reader.IsNext(charcter))
                        {
                            lastHitIndex = hitIndex;
                            lastIndex = reader.Consumed;
                            reader.Advance(length);
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    reader.Advance(1);
                }
            }
            hitIndex = lastHitIndex;
            return lastIndex;
        }

        /// <summary>
        /// Searches for the last occurrence of any of the specified search values within the <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="Utf8StringSequence"/> の中に、指定された検索値のいずれかが最後に出現する位置を検索します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> instance to search.<br/><see cref="Utf8StringSequence"/> インスタンス。</param>
        /// <param name="searchValues">The set of values to search for.<br/>検索対象の値のセット。</param>
        /// <returns>The index of the last occurrence, or -1 if not found.<br/>最後の出現位置。見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long LastIndexOfAny(in this Utf8StringSequence source, Utf8SearchValues searchValues)
        {
            return source.LastIndexOfAny(searchValues, out _);
        }

        private static long LastIndexOfAny(in this Utf8StringSequence source, Utf8SearchValues searchValues, out int hitIndex)
        {
            var trimBytesPos = 0;
            var searchBytes = searchValues.SearchBytes;
            var bytesArray = searchValues.BytesArray;
            var lengthOfBytesArray = searchValues.LengthOfBytesArray;
            var reader = new SequenceReader<byte>(source);
            var found = true;
            var lastHitIndex = -1;
            long lastIndex = -1;

            while (reader.TryAdvanceToAny(searchBytes, advancePastDelimiter: false))
            {
                hitIndex = -1;
                trimBytesPos = 0;
                found = false;

                foreach (var length in lengthOfBytesArray)
                {
                    hitIndex++;
                    if (reader.Length >= length)
                    {
                        var charcter = bytesArray.Slice(trimBytesPos, length);
                        trimBytesPos += length;

                        if (reader.IsNext(charcter))
                        {
                            lastHitIndex = hitIndex;
                            lastIndex = reader.Consumed;
                            reader.Advance(length);
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    reader.Advance(1);
                }
            }
            hitIndex = lastHitIndex;
            return lastIndex;
        }

        /// <summary>
        /// Searches for the last occurrence of any of the specified search values within the <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="Utf8StringSequence"/> の中に、指定された検索値のいずれかが最後に出現する位置を検索します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> instance to search.<br/><see cref="Utf8StringSequence"/> インスタンス。</param>
        /// <param name="searchValues">The set of values to search for.<br/>検索対象の値のセット。</param>
        /// <returns>The index of the last occurrence, or -1 if not found.<br/>最後の出現位置。見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static long LastIndexOfAny(in this Utf8StringSequence source, Utf8StringMultiSpan searchValues)
        {
            return source.LastIndexOfAny(searchValues, out _);
        }

        private static long LastIndexOfAny(in this Utf8StringSequence source, Utf8StringMultiSpan searchValues, out int hitIndex)
        {
            if (searchValues.Length <= 0)
            {
                hitIndex = -1;
                return -1;
            }

            var startBytes = searchValues.StartBytes;
            var reader = new SequenceReader<byte>(source);
            var found = true;
            var lastHitIndex = -1;
            long lastIndex = -1;

            while (reader.TryAdvanceToAny(startBytes, advancePastDelimiter: false))
            {
                hitIndex = -1;
                found = false;

                for (int i = 0; i < searchValues.Length; i++)
                {
                    var length = searchValues[i].Length;
                    hitIndex++;
                    if (reader.Length >= length)
                    {
                        if (reader.IsNext(searchValues[i]))
                        {
                            lastHitIndex = hitIndex;
                            lastIndex = reader.Consumed;
                            reader.Advance(length);
                            found = true;
                            break;
                        }
                    }
                }

                if (!found)
                {
                    reader.Advance(1);
                }
            }
            hitIndex = lastHitIndex;
            return lastIndex;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use LastIndexOfAny(ReadOnlySpan<char> anyOf) instead.", true)]
        public static long LastIndexOfAny(this Utf8StringSequence source, string anyOf)
        {
            throw new NotSupportedException();
        }

    }
}
