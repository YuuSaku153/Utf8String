// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSpanExpansions
    {
        /// <summary>
        /// Splits the Utf8StringSequence into substrings based on any of the specified separator bytes.<br/>
        /// 指定された区切りバイトのいずれかに基づいて、Utf8StringSequence をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to split. / 分割する Utf8StringSequence。</param>
        /// <param name="separators">A set of separator bytes. / 区切りバイトのセット。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that yields the substrings. / サブ文字列を生成する列挙子。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanBytesSplitAnyEnumerable SplitAny(in this Utf8StringSpan source, ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSpanBytesSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a <see cref="Utf8StringSpan"/> into substrings based on a set of separator <see cref="Utf8StringMultiSpan"/>.<br/>
        /// <see cref="Utf8StringMultiSpan"/> のセットに基づいて <see cref="Utf8StringSpan"/> をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSpan"/> to split. / 分割する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8StringMultiSpan"/> that delimit the substrings. / サブ文字列を区切る <see cref="Utf8StringMultiSpan"/> 。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any separators has a length of zero or less.<br/>
        /// separators の長さが 0 以下である場合、スローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanStringsSplitAnyEnumerable SplitAny(in this Utf8StringSpan source, scoped in Utf8StringMultiSpan separators, StringSplitOptions options = StringSplitOptions.None)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(separators.Length, nameof(separators));
            return new Utf8StringSpanStringsSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a <see cref="Utf8StringSpan"/> into substrings based on a set of separator <see cref="Utf8SearchValues"/>.<br/>
        /// <see cref="Utf8SearchValues"/> のセットに基づいて <see cref="Utf8StringSpan"/> をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSpan"/> to split. / 分割する <see cref="Utf8StringSpan"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8SearchValues"/> that delimit the substrings. / サブ文字列を区切る <see cref="Utf8SearchValues"/> 。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSpanSearchValuesSplitEnumerable SplitAny(in this Utf8StringSpan source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSpanSearchValuesSplitEnumerable(source, separators, options);
        }

    }
}
