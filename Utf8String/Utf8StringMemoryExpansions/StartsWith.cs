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
        /// Determines whether the specified byte value matches the first byte of the Utf8StringMemory.<br/>
        /// Utf8StringMemory の最初のバイトが指定されたバイト値と一致するかを確認します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the first byte matches the specified value; otherwise, false.<br/>
        /// 最初のバイトが指定された値と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool StartsWith(in this Utf8StringMemory self, byte value)
        {
            return self._source.Span.StartsWith(value);
        }

        /// <summary>
        /// Determines whether the Utf8StringMemory starts with the specified character.<br/>
        /// Utf8StringMemory が指定された文字で始まるかどうかを確認します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The character to compare. / 比較する文字。</param>
        /// <returns>
        /// true if the Utf8StringMemory starts with the specified character; otherwise, false.<br/>
        /// Utf8StringMemory が指定された文字で始まる場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool StartsWith(in this Utf8StringMemory self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.Span.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory starts with the specified Unicode character (Rune).<br/>
        /// 指定された Utf8StringMemory が指定された Unicode 文字 (Rune) で始まるかどうかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Rune to compare. / 比較する Rune。</param>
        /// <returns>
        /// true if the Utf8StringMemory starts with the specified Rune; otherwise, false.<br/>
        /// Utf8StringMemory が指定された Rune で始まる場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringMemory self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.Span.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較するUtf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.StartsWith(value);
            }
            else
            {
                return self.Span.StartsWith(value, comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.StartsWith(value);
            }
            else
            {
                return self.Span.StartsWith(value, comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringMemory.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringMemory の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringMemory to check. / 確認する Utf8StringMemory。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringMemory; otherwise, false.<br/>
        /// Utf8StringMemory の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringMemory self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.Span.StartsWith(value.Span);
            }
            else
            {
                return self.Span.StartsWith(value.Span, comparisonType);
            }
        }

    }
}
