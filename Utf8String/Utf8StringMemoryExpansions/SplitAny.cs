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
    public static partial class Utf8StringMemoryExpansions
    {
        /// <summary>
        /// Splits the Utf8StringSequence into substrings based on any of the specified separator bytes.<br/>
        /// 指定された区切りバイトのいずれかに基づいて、Utf8StringSequence をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to split. / 分割する Utf8StringSequence。</param>
        /// <param name="separators">A set of separator bytes. / 区切りバイトのセット。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that yields the substrings. / サブ文字列を生成する列挙子。</returns>
        /// <exception cref="ArgumentException">Thrown when any separator is empty.<br/>
        /// 区切り文字が空の場合にスローされます。
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringBytesSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, ReadOnlyMemory<byte> separators, StringSplitOptions options = StringSplitOptions.None)
        {
            if (separators.Length == 0)
            {
                throw new ArgumentException("Separators cannot be empty.", nameof(separators));
            }
            return new Utf8StringBytesSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a Utf8StringMemory into substrings based on a set of separator characters.<br/>
        /// 文字のセットに基づいて Utf8StringMemory をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The Utf8StringMemory to split. / 分割する Utf8StringMemory。</param>
        /// <param name="separators">A span of characters that delimit the substrings. / サブ文字列を区切る文字のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        /// <exception cref="ArgumentException">Thrown when any separator is empty.<br/>
        /// 区切り文字が空の場合にスローされます。
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringCharsSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None)
        {
            if (separators.Length == 0)
            {
                throw new ArgumentException("Separators cannot be empty.", nameof(separators));
            }
            return new Utf8StringCharsSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a <see cref="Utf8StringMemory"/> into substrings based on a set of separator Runes.<br/>
        /// Rune のセットに基づいて <see cref="Utf8StringMemory"/> をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. / 分割する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separators">A span of Runes that delimit the substrings. / サブ文字列を区切る Rune のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        /// <exception cref="ArgumentException">Thrown when any separator is empty.<br/>
        /// 区切り文字が空の場合にスローされます。
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringRunesSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<Rune> separators, StringSplitOptions options = StringSplitOptions.None)
        {
            if (separators.Length == 0)
            {
                throw new ArgumentException("Separators cannot be empty.", nameof(separators));
            }
            return new Utf8StringRunesSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a <see cref="Utf8StringMemory"/> into substrings based on a set of separator <see cref="Utf8StringMemory"/>s.<br/>
        /// <see cref="Utf8StringMemory"/> のセットに基づいて <see cref="Utf8StringMemory"/> をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. / 分割する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8StringMemory"/>s that delimit the substrings. / サブ文字列を区切る <see cref="Utf8StringMemory"/> のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        /// <exception cref="ArgumentException">Thrown when any separator is empty.<br/>
        /// 区切り文字が空の場合にスローされます。
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringStringsSplitAnyEnumerable SplitAny(in this Utf8StringMemory source, scoped in ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options = StringSplitOptions.None)
        {
            if (separators.Length == 0)
            {
                throw new ArgumentException("Separators cannot be empty.", nameof(separators));
            }
            foreach (var separator in separators)
            {
                if (separator.Length == 0)
                {
                    throw new ArgumentException("Separator cannot be empty.", nameof(separators));
                }
            }
            return new Utf8StringStringsSplitAnyEnumerable(source, separators, options);
        }

        /// <summary>
        /// Splits a <see cref="Utf8StringMemory"/> into substrings based on a set of separator <see cref="Utf8SearchValues"/>.<br/>
        /// <see cref="Utf8SearchValues"/> のセットに基づいて <see cref="Utf8StringMemory"/> をサブ文字列に分割します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringMemory"/> to split. / 分割する <see cref="Utf8StringMemory"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8SearchValues"/> that delimit the substrings. / サブ文字列を区切る <see cref="Utf8SearchValues"/> のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSearchValuesSplitEnumerable SplitAny(in this Utf8StringMemory source, Utf8SearchValues separators, StringSplitOptions options = StringSplitOptions.None)
        {
            return new Utf8StringSearchValuesSplitEnumerable(source, separators, options);
        }

        /// <summary>
        /// Do not use this overload. This method is obsolete and will throw a <see cref="NotSupportedException"/>.
        /// このオーバーロードを使用しないでください。このメソッドは廃止されており、<see cref="NotSupportedException"/> をスローします。
        /// </summary>
        /// <returns>An enumerator that iterates through the substrings. / サブ文字列を反復処理する列挙子。</returns>
        /// <exception cref="NotSupportedException">Always thrown when this method is called.<br/>
        /// このメソッドが呼び出されたときに常にスローされます。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use SplitAny(ReadOnlySpan<char> separators, StringSplitOptions options) instead.", true)]
        public static Utf8StringCharsSplitAnyEnumerable SplitAny(this Utf8StringMemory source, string separators, StringSplitOptions options = StringSplitOptions.None)
        {
            throw new NotSupportedException();
        }

    }
}
