// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Splits the Utf8StringSpan into substrings based on a byte separator.<br/>
        /// Utf8StringSpan をバイト区切り文字に基づいてサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to split. / 分割する Utf8StringSpan。</param>
        /// <param name="separator">The byte value used as a separator. / 区切り文字として使用するバイト値。</param>
        /// <param name="options">Specifies whether to remove empty entries from the results. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanByteSplitEnumerable Split(this scoped in Utf8StringSpan source, byte separator, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSpanByteSplitEnumerable(source, separator, options);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a Utf8StringSpan split by a character separator.<br/>
        /// 文字区切り文字で分割された Utf8StringSpan のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanCharSplitEnumerable Split(this scoped in Utf8StringSpan source, char separator, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSpanCharSplitEnumerable(source, separator, options);
        }

        /// <summary>
        /// Splits the Utf8StringSpan into substrings based on the specified Rune separator.<br/>
        /// Utf8StringSpan を指定された Rune 区切り文字に基づいてサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to split. / 分割する Utf8StringSpan。</param>
        /// <param name="separator">The Rune character used to delimit substrings. / サブ文字列を区切る Rune 文字。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that yields the substrings. / サブ文字列を生成する列挙子。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanRuneSplitEnumerable Split(this scoped in Utf8StringSpan source, Rune separator, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSpanRuneSplitEnumerable(source, separator, options);
        }

        /// <summary>
        /// Splits the Utf8StringSpan into substrings based on the specified Utf8StringSpan.<br/>
        /// Utf8StringSpan を指定された Utf8StringSpan に基づいてサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringSpan to split. / 分割する Utf8StringSpan。</param>
        /// <param name="separator">The Utf8StringSpan used to delimit substrings. / サブ文字列を区切る Utf8StringSpan。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that yields the substrings. / サブ文字列を生成する列挙子。</returns>
        /// <exception cref="ArgumentException">Thrown when the separator is empty.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanStringSplitEnumerable Split(this scoped in Utf8StringSpan source, Utf8StringSpan separator, StringSplitOptions options = StringSplitOptions.None)
        {
            if (separator.Length == 0)
            {
                throw new ArgumentException("Separator cannot be empty.", nameof(separator));
            }
            return new Utf8StringSpanStringSplitEnumerable(source, separator, options);
        }

    }
}
