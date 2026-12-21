// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Right-aligns this UTF-8 bytes by padding the left side with a specified byte until the
        /// result reaches the specified total width. The width is measured in bytes, not in runes.
        /// No copy is made when the source is already wide enough.<br/>
        /// 結果が指定した合計幅に達するまで、指定したバイトで左側を埋めて UTF-8 バイト列を右揃えにします。
        /// 幅はラン数ではなくバイト数で測定します。既に十分な幅がある場合はコピーを行いません。
        /// </summary>
        /// <param name="source">The UTF-8 string to pad. / 埋める対象の UTF-8 文字列。</param>
        /// <param name="totalWidth">The desired total width in bytes. / 希望する合計幅（バイト数）。</param>
        /// <param name="paddingByte">The byte used for padding. The default is a space (0x20). / 埋め替えに使用するバイト。既定値はスペース (0x20) です。</param>
        /// <returns>The padded UTF-8 bytes. / 埋め替え後の UTF-8 バイト列。</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="totalWidth"/> is less than zero, or
        /// <paramref name="source"/> is longer than <see cref="int.MaxValue"/> bytes.<br/>
        /// <paramref name="totalWidth"/> が 0 未満の場合、または <paramref name="source"/> が <see cref="int.MaxValue"/> バイトより長い場合。</exception>
        public static Utf8StringSequence PadLeft(in this Utf8StringSequence source, int totalWidth, byte paddingByte = (byte)' ')
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(totalWidth, 0);

            if (source.Length >= totalWidth)
            {
                return source;
            }

            int padding = totalWidth - (int)source.Length;
            byte[] destination = new byte[totalWidth];
            destination.AsSpan(0, padding).Fill(paddingByte);
            source.AsSequence().CopyTo(destination.AsSpan(padding));
            return destination;
        }

        /// <summary>
        /// Left-aligns this UTF-8 bytes by padding the right side with a specified byte until the
        /// result reaches the specified total width. The width is measured in bytes, not in runes.
        /// No copy is made when the source is already wide enough.<br/>
        /// 結果が指定した合計幅に達するまで、指定したバイトで右側を埋めて UTF-8 バイト列を左揃えにします。
        /// 幅はラン数ではなくバイト数で測定します。既に十分な幅がある場合はコピーを行いません。
        /// </summary>
        /// <param name="source">The UTF-8 string to pad. / 埋める対象の UTF-8 文字列。</param>
        /// <param name="totalWidth">The desired total width in bytes. / 希望する合計幅（バイト数）。</param>
        /// <param name="paddingByte">The byte used for padding. The default is a space (0x20). / 埋め替えに使用するバイト。既定値はスペース (0x20) です。</param>
        /// <returns>The padded UTF-8 bytes. / 埋め替え後の UTF-8 バイト列。</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="totalWidth"/> is less than zero, or
        /// <paramref name="source"/> is longer than <see cref="int.MaxValue"/> bytes.<br/>
        /// <paramref name="totalWidth"/> が 0 未満の場合、または <paramref name="source"/> が <see cref="int.MaxValue"/> バイトより長い場合。</exception>
        public static Utf8StringSequence PadRight(in this Utf8StringSequence source, int totalWidth, byte paddingByte = (byte)' ')
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(totalWidth, 0);

            if (source.Length >= totalWidth)
            {
                return source;
            }

            byte[] destination = new byte[totalWidth];
            source.AsSequence().CopyTo(destination);
            destination.AsSpan((int)source.Length).Fill(paddingByte);
            return destination;
        }
    }
}
