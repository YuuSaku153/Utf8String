// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringSequence
    {
        /// <summary>
        /// Gets the number of Unicode code points (runes) encoded in this instance.<br/>
        /// このインスタンスにエンコードされた Unicode コードポイント (ラン) の数を取得します。
        /// </summary>
        /// <remarks>
        /// Each invalid or truncated byte sequence is counted as a single rune, which matches the
        /// behaviour of <see cref="ToString()"/>. Runes that straddle a segment boundary are counted
        /// once. This walks the bytes on every access, so prefer <see cref="Length"/> when the byte
        /// count is sufficient.<br/>
        /// 不正または途中で切れたバイトシーケンスは 1 ランとして数えられます。これは
        /// <see cref="ToString()"/> の動作と同じです。セグメント境界をまたぐランは 1 回として数えられます。
        /// アクセスごとにバイトを走査するため、バイト数で十分な場合は <see cref="Length"/> を優先してください。
        /// </remarks>
        public int RuneCount => Utf8RuneHelper.CountRunes(_source);
    }
}
