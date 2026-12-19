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
        /// Determines whether the specified byte value exists in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定されたバイト値が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The byte value to locate. / 検索するバイト値。</param>
        /// <returns>
        /// true if the value is found; otherwise, false.<br/>
        /// 値が見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, byte value)
        {
            return source.IndexOf(value) >= 0;
        }

        /// <summary>
        /// Determines whether the specified character exists in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定された文字が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The character to locate. / 検索する文字。</param>
        /// <returns>
        /// true if the character is found; otherwise, false.<br/>
        /// 文字が見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, char value)
        {
            return source.IndexOf(value) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Unicode code point (Rune) exists in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定された Unicode コードポイント (Rune) が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Unicode code point to locate. / 検索する Unicode コードポイント。</param>
        /// <returns>
        /// true if the Rune is found; otherwise, false.<br/>
        /// Runeが見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, Rune value)
        {
            return source.IndexOf(value) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringMemory exists in the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringMemory が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringMemory to locate. / 検索する Utf8StringMemory。</param>
        /// <returns>
        /// true if the Utf8StringMemory is found; otherwise, false.<br/>
        /// Utf8StringMemoryが見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringMemory value)
        {
            return source.IndexOf(value, StringComparison.Ordinal) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSequence is contained within the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSequence が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSequence to locate. / 検索する Utf8StringSequence。</param>
        /// <returns>
        /// true if the Utf8StringSequence is found; otherwise, false.<br/>
        /// Utf8StringSequenceが見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSequence value)
        {
            return source.IndexOf(value) >= 0;
        }

        /// <summary>
        /// Determines whether the specified Utf8StringSpan is contained within the Utf8StringSequence.<br/>
        /// Utf8StringSequence 内に指定された Utf8StringSpan が存在するかを確認します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to search. / 検索対象の Utf8StringSequence。</param>
        /// <param name="value">The Utf8StringSpan to locate. / 検索する Utf8StringSpan。</param>
        /// <returns>
        /// true if the Utf8StringSpan is found; otherwise, false.<br/>
        /// Utf8StringSpanが見つかった場合は true、見つからなかった場合は false を返します。
        /// </returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static bool Contains(in this Utf8StringSequence source, in Utf8StringSpan value)
        {
            return source.IndexOf(value) >= 0;
        }

    }
}
