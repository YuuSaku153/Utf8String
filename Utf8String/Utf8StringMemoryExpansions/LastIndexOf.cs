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
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Finds the zero-based index of the first occurrence of the specified byte value in the Utf8StringMemory.<br/>
        /// Utf8StringMemory 内で指定されたバイト値の最後の出現位置のゼロベースのインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory instance to search. / 検索対象の Utf8StringMemory インスタンス。</param>
        /// <param name="value">The byte value to locate. / 検索するバイト値。</param>
        /// <returns>The zero-based index of the first occurrence, or -1 if not found. <br/>
        /// 最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringMemory self, byte value)
        {
            return self._source.Span.LastIndexOf(value);
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified character in the Utf8StringMemory.<br/>
        /// Utf8StringMemory 内の指定された文字の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to search. / 検索する Utf8StringMemory。</param>
        /// <param name="value">The character to search for. / 検索する文字。</param>
        /// <returns>The zero-based index of the first occurrence of the character, or -1 if not found. <br/>
        /// 文字の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static int LastIndexOf(in this Utf8StringMemory self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.Span.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Finds the index of the first occurrence of the specified Rune in the Utf8StringMemory.<br/>
        /// Utf8StringMemory 内の指定された Rune の最後の出現位置のインデックスを検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to search. / 検索する Utf8StringMemory。</param>
        /// <param name="value">The Rune to search for. / 検索する Rune。</param>
        /// <returns>The zero-based index of the first occurrence of the Rune, or -1 if not found. <br/>
        /// Rune の最後の出現位置のゼロベースのインデックス。見つからない場合は -1 を返します。</returns>
        public static int LastIndexOf(in this Utf8StringMemory self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.Span.LastIndexOf(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSequence within this Utf8StringMemory using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringMemory 内の指定された Utf8StringSequence の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to search. / 検索する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to locate. / 検索する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringMemory, or -1 if value is not found. <br/>
        /// Utf8StringMemory 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringMemory self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.LastIndexOf(value);
            }
            else
            {
                return self.Span.LastIndexOf(value, comparisonType);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified Utf8StringSpan within this Utf8StringMemory using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringMemory 内の指定された Utf8StringSpan の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to search. / 検索する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringMemory, or -1 if value is not found. <br/>
        /// Utf8StringMemory 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringMemory self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.LastIndexOf(value);
            }
            else
            {
                return self.Span.LastIndexOf(value, comparisonType);
            }
        }

        /// <summary>
        /// Searches for the first occurrence of the specified MethodImplOptions within this Utf8StringMemory using the specified comparison type.<br/>
        /// 指定された比較タイプを使用して、この Utf8StringMemory 内の指定された MethodImplOptions の最後の出現位置を検索します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to search. / 検索する Utf8StringMemory。</param>
        /// <param name="value">The MethodImplOptions to locate. / 検索する MethodImplOptions。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the search. / 検索のルールを指定する列挙値のいずれか。</param>
        /// <returns>The zero-based byte index of the first occurrence of value within this Utf8StringMemory, or -1 if value is not found. <br/>
        /// Utf8StringMemory 内の value の最後の出現位置の 0 開始バイトインデックス、または value が見つからない場合は -1。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static int LastIndexOf(in this Utf8StringMemory self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.LastIndexOf(value.Span);
            }
            else
            {
                return self.Span.LastIndexOf(value.Span, comparisonType);
            }
        }

    }
}
