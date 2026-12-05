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
        /// Determines whether the end of the Utf8StringSpan matches the specified byte value.<br/>
        /// 指定されたバイト値で Utf8StringSpan の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="self">Utf8StringSpan check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The byte value to compare. / 比較するバイト値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified byte value; otherwise, false.<br/>
        /// Utf8StringSpan が指定されたバイト値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool EndsWith(in this Utf8StringSpan self, byte value)
        {
            var buffer = (stackalloc byte[1] { value });
            return self.EndsWith(buffer);
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringSpan matches the specified character value.<br/>
        /// 指定された文字値で Utf8StringSequence の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="self">Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The character value to compare. / 比較する文字値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified character value; otherwise, false.
        /// Utf8StringSpan が指定された文字値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        public static bool EndsWith(in this Utf8StringSpan self, char value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in value), buffer);
            return self.EndsWith(buffer.Slice(0, bytesWritten));
        }

        /// <summary>
        /// Determines whether the end of the Utf8StringSpan matches the specified Rune value.<br/>
        /// 指定された Rune 値で Utf8StringSpan の末尾が一致するかを確認します。
        /// </summary>
        /// <param name="self">Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Rune value to compare. / 比較する Rune 値。</param>
        /// <returns>
        /// true if the Utf8StringSpan ends with the specified Rune value; otherwise, false.<br/>
        /// Utf8StringSpan が指定された Rune 値で終わっている場合は true、そうでない場合は false。
        /// </returns>
        public static bool EndsWith(in this Utf8StringSpan self, Rune value)
        {
            var buffer = (stackalloc byte[4]);
            int bytesWritten = value.EncodeToUtf8(buffer);
            return self.EndsWith(buffer.Slice(0, bytesWritten));
        }

        internal static bool EndsWith(in this Utf8StringSpan self, in Utf8StringSequence value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (self.Length < value.Length)
            {
                return false;
            }

            int offset = self.Length - (int)value.Length;
            return self.Slice(offset, (int)value.Length).SequenceEqual(value);
        }

        internal static bool EndsWith(in this Utf8StringSpan self, in Utf8StringSpan value)
        {
            if (value.IsEmpty)
            {
                return true;
            }
            if (self.Length < value.Length)
            {
                return false;
            }

            int offset = self.Length - value.Length;
            return self.Slice(offset, value.Length).SequenceEqual(value);
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringMemory と一致するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringMemory to compare. / 比較する Utf8StringMemory。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool EndsWith(in this Utf8StringSpan self, in Utf8StringMemory value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.EndsWith(value.Span);
            }
            else
            {
                return self.EndsWith(value.Span, comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSequence と一致するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSequence to compare. / 比較する Utf8StringSequence。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        public static bool EndsWith(in this Utf8StringSpan self, in Utf8StringSequence value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.EndsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(self.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount((int)value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).EndsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

        /// <summary>
        /// Determines whether the end of the specified Utf8StringMemory matches the specified Utf8StringSpan.<br/>
        /// 指定された Utf8StringSpan の末尾が、指定された Utf8StringSpan と一致するかを判定します。
        /// </summary>
        /// <param name="self">The Utf8StringSpan to check. / 確認する Utf8StringSpan。</param>
        /// <param name="value">The Utf8StringSpan to compare. / 比較する Utf8StringSpan。</param>
        /// <param name="comparisonType">One of the enumeration values that determines how the comparison is performed. / 比較の仕方を決定する列挙型の値のいずれか。</param>
        /// <returns>
        /// true if the end of self matches value; otherwise, false.<br/>
        /// self の末尾が value と一致する場合は true、そうでない場合は false。
        /// </returns>
        public static bool EndsWith(in this Utf8StringSpan self, in Utf8StringSpan value, StringComparison comparisonType)
        {
            if (comparisonType == StringComparison.Ordinal)
            {
                return self.EndsWith(value);
            }
            else
            {
                if (value.IsEmpty)
                {
                    return true;
                }

                int maxCharCountA = Encoding.UTF8.GetMaxCharCount(self.Length);
                int maxCharCountB = Encoding.UTF8.GetMaxCharCount(value.Length);
                using var charsA = new AllocChars(maxCharCountA, stackalloc char[AllocChars.CharsStackAllocLength]);
                using var charsB = new AllocChars(maxCharCountB, stackalloc char[AllocChars.CharsStackAllocLength]);
                int lenA = Encoding.UTF8.GetChars(self, charsA.Span);
                int lenB = Encoding.UTF8.GetChars(value, charsB.Span);
                return charsA.Span.Slice(0, lenA).EndsWith(charsB.Span.Slice(0, lenB), comparisonType);
            }
        }

    }
}
