// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace YuuSaku.Text
{
    public readonly partial struct Utf8StringSequence
    {
        /// <summary>
        /// Determines whether the underlying data is valid UTF-8.<br/>
        /// 基盤となるデータが有効な UTF-8 かどうかを判定します。
        /// </summary>
        /// <returns><see langword="true"/> if the data is valid UTF-8; otherwise, <see langword="false"/>.<br/>
        /// データが有効な UTF-8 の場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool IsUtf8Valid()
        {
            var buffer = (stackalloc byte[1024]);
            var reader = new SequenceReader<byte>(this);
            var position = 0;
            var length = (int)Math.Min(reader.Remaining, buffer.Length);

            while (!reader.End && reader.TryCopyTo(buffer.Slice(0, length)))
            {
                length = (int)Math.Min(reader.Remaining, buffer.Length - 3);

                while (position < length)
                {
                    // 先頭バイトから必要なバイト数を判定
                    var b = buffer[position];
                    int requiredBytes;
                    if ((b & 0x80) == 0)
                    {
                        // 1 バイト文字 (ASCII)
                        requiredBytes = 1;
                    }
                    else if ((b & 0xE0) == 0xC0)
                    {
                        requiredBytes = 2;
                    }
                    else if ((b & 0xF0) == 0xE0)
                    {
                        requiredBytes = 3;
                    }
                    else if ((b & 0xF8) == 0xF0)
                    {
                        // 0xF5 以上は有効な UTF-8 ではない (コードポイントが大きい)
                        if (b > 0xF4)
                            return false;
                        requiredBytes = 4;
                    }
                    else
                    {
                        // 不正な先頭バイト (10xxxxxx で始まる継続バイトなど)
                        return false;
                    }

                    position += requiredBytes;
                }

                if (position > 0)
                {
                    if (!System.Text.Unicode.Utf8.IsValid(buffer.Slice(0, position)))
                    {
                        return false;
                    }
                }

                reader.Advance(position);
                position = 0;
                length = (int)Math.Min(reader.Remaining, buffer.Length);
            }

            return true;
        }

    }
}
