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
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Finds the zero-based index of the first occurrence of the specified byte value in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内で指定されたバイト値の最後の出現位置のゼロベースのインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan instance to search. / 検索対象の Utf8StringSpan インスタンス。</param>
        /// <param name="value">The byte value to locate. / 検索するバイト値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found. <br/>
        /// 最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringSpan self, byte value)
        {
            return self._source.LastIndexOf(value);
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified character in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内の指定された文字の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The character to search for. / 検索する文字。</param>
        /// <returns>The zero-based index of the first occurrence of the character, or -1 if not found. <br/>
        /// 文字の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static int LastIndexOf(in this Utf8StringSpan self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified Rune in the Utf8StringSpan.<br/>
        /// Utf8StringSpan 内の指定された Rune の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Rune to search for. / 検索する Rune。</param>
        /// <returns>The zero-based index of the first occurrence of the Rune, or -1 if not found. <br/>
        /// Rune の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        public static int LastIndexOf(in this Utf8StringSpan self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        internal static int LastIndexOf(in this Utf8StringSpan self, Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return self.Length;
            }
            if (self.Length < value.Length)
            {
                return -1;
            }

            value = value.Slice(0);
            var target = value.FirstSpan[0];
            var length = (int)value.Length;
            var index = 0;
            var span = self._source;

            while ((index = span.LastIndexOf<byte>(target)) >= 0)
            {
                if (length == 1)
                {
                    return index;
                }
                if (index + length <= self._source.Length)
                {
                    if (self._source.Slice(index, length).SequenceEqual(value))
                    {
                        return index;
                    }
                }
                span = span.Slice(0, index);
            }
            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        internal static int LastIndexOf(in this Utf8StringSpan self, in Utf8StringSpan value)
        {
            return self._source.LastIndexOf(value);
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringMemory within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringMemory の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringSpan self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.LastIndexOf(value.Span);
            }
            else
            {
                return self.LastIndexOf(value.Span, comparisonType);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSequence の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to search. / 検索する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(in this Utf8StringSpan self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.LastIndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return self.Length;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(self.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).LastIndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return self.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                }
                return -1;
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringSpan using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringSpan 内の指定された Utf8StringSpan の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to search. / 検索する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringSpan, or -1 if value is not found. <br/>
        /// Utf8StringSpan 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        public static int LastIndexOf(in this Utf8StringSpan self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.LastIndexOf(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return self.Length;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(self.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                var index = charsA.Span.Slice(0, lenA).LastIndexOf(charsB.Span.Slice(0, lenB), comparisonType);
                if (index >= 0)
                {
                    return self.Length - Encoding.UTF8.GetByteCount(charsA.Span.Slice(index, lenA - index));
                }
                return -1;
            }
        }

    }
}
