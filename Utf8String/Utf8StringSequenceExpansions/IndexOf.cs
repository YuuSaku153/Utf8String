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
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Finds the zero-based index of the first occurrence of the specified byte value in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内で指定されたバイト値の最初の出現位置のゼロベースのインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence instance to search. / 検索対象の Utf8StringSequence インスタンス。</param>
        /// <param name="value">The byte value to locate. / 検索するバイト値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found. <br/>
        /// 最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static long IndexOf(in this Utf8StringSequence self, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return self.IndexOf(buffer);
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified character in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内の指定された文字の最初の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The character to search for. / 検索する文字。</param>
        /// <returns>The zero-based index of the first occurrence of the character, or -1 if not found. <br/>
        /// 文字の最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static long IndexOf(in this Utf8StringSequence self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.IndexOf(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified Rune in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内の指定された Rune の最初の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Rune to search for. / 検索する Rune。</param>
        /// <returns>The zero-based index of the first occurrence of the Rune, or -1 if not found. <br/>
        /// Rune の最初の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        public static long IndexOf(in this Utf8StringSequence self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.IndexOf(buffer.Slice(0, bytesWritten));
        }

        internal static long IndexOf(in this Utf8StringSequence self, Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return 0;
            }
            if (self.Length < value.Length)
            {
                return -1;
            }

            value = value.Slice(0);
            var target = value.FirstSpan[0];
            var length = value.Length;
            var reader = new SequenceReader<byte>(self);

            while (reader.TryAdvanceTo(target, advancePastDelimiter: false))
            {
                if (length == 1)
                {
                    return reader.Consumed;
                }
                if (reader.Remaining < length)
                {
                    return -1;
                }
                if (reader.UnreadSequence.Slice(0, length).SequenceEqual(value))
                {
                    return reader.Consumed;
                }
                reader.Advance(1);
            }
            return -1;
        }

        internal static long IndexOf(in this Utf8StringSequence self, in Utf8StringSpan value)
        {
            if (value.IsEmpty)
            {
                return 0;
            }
            if (self.Length < value.Length)
            {
                return -1;
            }

            var length = value.Length;
            var reader = new SequenceReader<byte>(self);

            while (reader.TryAdvanceTo(value[0], advancePastDelimiter: false))
            {
                if (length == 1)
                {
                    return reader.Consumed;
                }
                if (reader.Remaining < length)
                {
                    return -1;
                }
                if (reader.IsNext(value))
                {
                    return reader.Consumed;
                }
                reader.Advance(1);
            }
            return -1;
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringMemory within this Utf8StringSequence using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSequence 内の指定された Utf8StringMemory の最初の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSequence, or -1 if value is not found. <br/>
        /// Utf8StringSequence 内の value の最初の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static long IndexOf(in this Utf8StringSequence self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.IndexOf(value.Span);
            }
            else
            {
                return self.IndexOf(value.Span, comparisonType);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringSequence using the specified comparison type.
        /// 指定された比較タイプを使用して、この Utf8StringSequence 内の指定された Utf8StringSequence の最初の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to locate. / 検索する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSequence, or -1 if value is not found. /
        /// Utf8StringSequence 内の value の最初の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static long IndexOf(in this Utf8StringSequence self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.IndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return 0;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).IndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return Encoding.UTF8.GetByteCount(charsA.Span.Slice(0, index));
                }
                return -1;
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringSequence using the specified comparison type.
        /// 指定された比較タイプを使用して、この Utf8StringSequence 内の指定された Utf8StringSpan の最初の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSequence, or -1 if value is not found. /
        /// Utf8StringSequence 内の value の最初の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static long IndexOf(in this Utf8StringSequence self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.IndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return 0;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).IndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return Encoding.UTF8.GetByteCount(charsA.Span.Slice(0, index));
                }
                return -1;
            }
        }

    }
}
