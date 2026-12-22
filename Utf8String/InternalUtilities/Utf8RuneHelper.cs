// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Provides UTF-8 rune counting helpers shared by the string types.<br/>
    /// 文字列型で共有される UTF-8 ラン数カウント用のヘルパーを提供します。
    /// </summary>
    internal static class Utf8RuneHelper
    {
        /// <summary>
        /// Counts the number of runes encoded in the UTF-8 byte span.<br/>
        /// UTF-8 バイトスパンにエンコードされたランの数を数えます。
        /// </summary>
        /// <param name="utf8">The UTF-8 encoded bytes.<br/>UTF-8 エンコードされたバイト。</param>
        /// <returns>The number of runes, counting each invalid or truncated sequence as one rune.<br/>
        /// 不正または途中で切れたシーケンスをそれぞれ 1 ランとして数えたラン数。</returns>
        internal static int CountRunes(ReadOnlySpan<byte> utf8)
        {
            int count = 0;
            int index = 0;

            while (index < utf8.Length)
            {
                Rune.DecodeFromUtf8(utf8.Slice(index), out _, out int bytesConsumed);
                index += bytesConsumed > 0 ? bytesConsumed : 1;
                count++;
            }

            return count;
        }

        /// <summary>
        /// Counts the number of runes encoded in the UTF-8 byte sequence.<br/>
        /// UTF-8 バイトシーケンスにエンコードされたランの数を数えます。
        /// </summary>
        /// <param name="sequence">The UTF-8 encoded sequence.<br/>UTF-8 エンコードされたシーケンス。</param>
        /// <returns>The number of runes, counting each invalid or truncated sequence as one rune.<br/>
        /// 不正または途中で切れたシーケンスをそれぞれ 1 ランとして数えたラン数。</returns>
        internal static int CountRunes(ReadOnlySequence<byte> sequence)
        {
            if (sequence.IsSingleSegment)
            {
                return CountRunes(sequence.FirstSpan);
            }

            SequenceReader<byte> reader = new(sequence);
            int count = 0;
            Span<byte> buffer = stackalloc byte[4];

            while (!reader.End)
            {
                int requiredBytes = 1;

                // 先頭バイトを取得
                if (reader.TryPeek(0, out var firstByte))
                {
                    // 先頭バイトから必要なバイト数を判定
                    if ((firstByte & 0x80) == 0)
                        requiredBytes = 1;  // 0xxxxxxx: 1 バイト
                    else if ((firstByte & 0xE0) == 0xC0)
                        requiredBytes = 2;  // 110xxxxx: 2 バイト
                    else if ((firstByte & 0xF0) == 0xE0)
                        requiredBytes = 3;  // 1110xxxx: 3 バイト
                    else if ((firstByte & 0xF8) == 0xF0 && firstByte <= 0xF4)
                        requiredBytes = 4;  // 11110xxx: 4 バイト
                    else
                        requiredBytes = 1;  // 不正な先頭バイト
                }

                // バッファにコピー
                int readlen = 0;
                if (requiredBytes == 1)
                {
                    buffer[0] = firstByte;
                    readlen = 1;
                }
                else if (!reader.TryCopyTo(buffer))
                {
                    for (int i = 0; i < requiredBytes; i++)
                    {
                        if (reader.TryPeek(i, out buffer[i]))
                        {
                            readlen++;
                        }
                    }
                }
                else
                {
                    readlen = requiredBytes;
                }

                Rune.DecodeFromUtf8(buffer.Slice(0, readlen), out _, out int bytesConsumed);
                if (bytesConsumed <= 0 || bytesConsumed > readlen)
                {
                    bytesConsumed = readlen;
                }

                reader.Advance(bytesConsumed);
                count++;
            }

            return count;
        }
    }
}
