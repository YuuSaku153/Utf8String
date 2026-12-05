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
        /// Determines whether the specified byte value matches the first byte of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の最初のバイトが指定されたバイト値と一致するかを確認します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the first byte matches the specified value; otherwise, false.<br/>
        /// 最初のバイトが指定された値と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool StartsWith(in this Utf8StringSequence self, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return self.StartsWith(buffer);
        }

        /// <summary>
        /// Determines whether the Utf8StringSequence starts with the specified character.<br/>
        /// Utf8StringSequence が指定された文字で始まるかどうかを確認します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The character to compare. / 比較する文字。</param>
        /// <returns>
        /// true if the Utf8StringSequence starts with the specified character; otherwise, false.<br/>
        /// Utf8StringSequence が指定された文字で始まる場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool StartsWith(in this Utf8StringSequence self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.StartsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence starts with the specified Unicode character (Rune).<br/>
        /// 指定された Utf8StringSequence が指定された Unicode 文字 (Rune) で始まるかどうかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Rune to compare. / 比較する Rune。</param>
        /// <returns>
        /// true if the Utf8StringSequence starts with the specified Rune; otherwise, false.<br/>
        /// Utf8StringSequence が指定された Rune で始まる場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringSequence self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.StartsWith(buffer.Slice(0, bytesWritten));
        }

        private static bool StartsWith(in this Utf8StringSequence self, in Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (self.Length < value.Length)
            {
                return false;
            }

            return self.Slice(0, value.Length).SequenceEqual(value);
        }

        private static bool StartsWith(in this Utf8StringSequence self, in Utf8StringSpan value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (self.Length < value.Length)
            {
                return false;
            }

            return self.Slice(0, value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringMemory がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to compare. / Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringMemory is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool StartsWith(in this Utf8StringSequence self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.StartsWith(value.Span);
            }
            else
            {
                return self.StartsWith(value.Span, comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSequence がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to compare. / Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSequence is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringSequence self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.StartsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).StartsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is at the start of this Utf8StringSequence.<br/>
        /// 指定された Utf8StringSpan がこの Utf8StringSequence の先頭に存在するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSequence to check. / 確認する Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to compare. / Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules for the comparison. / 比較のルールを指定する列挙値の 1 つ。</param>
        /// <returns>
        /// true if the Utf8StringSpan is at the start of the Utf8StringSequence; otherwise, false.<br/>
        /// Utf8StringSequence の先頭に存在する場合は true、そうでない場合は false。
        /// </returns>
        public static bool StartsWith(in this Utf8StringSequence self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.StartsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(checked((int)self.Length));
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).StartsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

    }
}
