// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Runtime.InteropServices;

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringSequence
    {
        /// <summary>
        /// Attempts to copy the UTF-8 data to the destination span without throwing when the
        /// destination is too small.<br/>
        /// 宛先が小さい場合に例外をスローせずに、UTF-8 データを宛先スパンへコピーしようとします。
        /// </summary>
        /// <param name="destination">The destination span.<br/>宛先スパン。</param>
        /// <returns><see langword="true"/> if all bytes were copied; otherwise, <see langword="false"/>.<br/>
        /// すべてのバイトがコピーされた場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool TryCopyTo(Span<byte> destination)
        {
            if (destination.Length < _source.Length)
            {
                return false;
            }

            _source.CopyTo(destination);
            return true;
        }

        /// <summary>
        /// Attempts to copy the UTF-8 data to the destination memory without throwing when the
        /// destination is too small.<br/>
        /// 宛先が小さい場合に例外をスローせずに、UTF-8 データを宛先メモリへコピーしようとします。
        /// </summary>
        /// <param name="destination">The destination memory.<br/>宛先メモリ。</param>
        /// <returns><see langword="true"/> if all bytes were copied; otherwise, <see langword="false"/>.<br/>
        /// すべてのバイトがコピーされた場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool TryCopyTo(Memory<byte> destination) => TryCopyTo(destination.Span);

    }
}
