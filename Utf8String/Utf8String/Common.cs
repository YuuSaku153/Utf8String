// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Utf8String
    /// </summary>
    public static partial class Utf8String
    {
        internal static Utf8SearchValues WhiteSpacesSearchValues
        {
            get
            {
                if (field == null)
                {
                    var whiteSpaces = Enumerable.Range(char.MinValue, char.MaxValue + 1)
                        .Select(i => (char)i)
                        .Where(char.IsWhiteSpace)
                        .ToArray();
                    field = new Utf8SearchValues(whiteSpaces);
                }
                return field;
            }
        }

        /// <summary>
        /// Converts UTF-16 characters to UTF-8 bytes and returns the number of bytes written.<br/>
        /// UTF-16 文字を UTF-8 バイトに変換し、書き込まれたバイト数を返します。
        /// </summary>
        /// <param name="source">The source UTF-16 character span to convert.<br/>
        /// 変換する UTF-16 文字のスパン。</param>
        /// <param name="destination">The destination byte buffer for UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータの宛先バイトバッファ。</param>
        /// <param name="replaceInvalidSequences">Whether to replace invalid character sequences.<br/>
        /// 無効な文字シーケンスを置換するかどうか。</param>
        /// <returns>The number of bytes written to the destination buffer.<br/>
        /// 宛先バッファに書き込まれたバイト数。</returns>
        /// <exception cref="InternalBufferOverflowException">Thrown when the destination buffer is too small to hold the UTF-8 encoded data.<br/>
        /// 宛先バッファが UTF-8 エンコードされたデータを保持するのに小さすぎる場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        internal static int GetUtf8Bytes(scoped in ReadOnlySpan<char> source, scoped in Span<byte> destination, bool replaceInvalidSequences = false)
        {
            var result = System.Text.Unicode.Utf8.FromUtf16(source, destination, out int charsRead, out int bytesWritten, replaceInvalidSequences);
            if (result == System.Buffers.OperationStatus.Done)
            {
                return bytesWritten;
            }
            else if (result == System.Buffers.OperationStatus.DestinationTooSmall)
            {
                throw new InternalBufferOverflowException();
            }
            else
            {
                throw new EncoderFallbackException("char is invalid.");
            }
        }

    }
}
