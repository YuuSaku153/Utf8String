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
    public readonly partial struct Utf8StringSpan
    {
        /// <summary>
        /// Formats the value of the current instance into the specified span of bytes.<br/>
        /// 現在のインスタンスの値を指定されたバイトのスパンにフォーマットします。
        /// </summary>
        /// <param name="utf8Destination">
        /// The span to write into.<br/>
        /// 書き込み先のバイトのスパン。
        /// </param>
        /// <param name="bytesWritten">
        /// When this method returns, contains the number of bytes written.<br/>
        /// このメソッドが返るとき、書き込まれたバイト数を格納します。
        /// </param>
        /// <param name="format">
        /// The format string. Not used by this implementation.<br/>
        /// フォーマット文字列。この実装では使用されません。
        /// </param>
        /// <param name="provider">
        /// The format provider. Not used by this implementation.<br/>
        /// フォーマットプロバイダー。この実装では使用されません。
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.<br/>
        /// フォーマットが成功した場合は <see langword="true"/>、それ以外は <see langword="false"/>。
        /// </returns>
        /// <exception cref="InternalBufferOverflowException">
        /// Thrown when the source length or destination length exceeds 0x20000000.<br/>
        /// ソースの長さまたは宛先の長さが 0x20000000 を超えた場合にスローされます。
        /// </exception>
        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (_source.Length > 0x20000000 || utf8Destination.Length > 0x20000000)
            {
                throw new InternalBufferOverflowException();
            }
            if (_source.TryCopyTo(utf8Destination))
            {
                bytesWritten = _source.Length;
                return true;
            }
            bytesWritten = 0;
            return false;
        }

        /// <summary>
        /// Formats the value of the current instance into the specified span of characters.<br/>
        /// 現在のインスタンスの値を指定された文字のスパンにフォーマットします。
        /// </summary>
        /// <param name="utf16Destination">
        /// The span to write into.<br/>
        /// 書き込み先の文字のスパン。
        /// </param>
        /// <param name="charsWritten">
        /// When this method returns, contains the number of characters written.<br/>
        /// このメソッドが返るとき、書き込まれた文字数を格納します。
        /// </param>
        /// <param name="format">
        /// The format string. Not used by this implementation.<br/>
        /// フォーマット文字列。この実装では使用されません。
        /// </param>
        /// <param name="provider">
        /// The format provider. Not used by this implementation.<br/>
        /// フォーマットプロバイダー。この実装では使用されません。
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.<br/>
        /// フォーマットが成功した場合は <see langword="true"/>、それ以外は <see langword="false"/>。
        /// </returns>
        /// <exception cref="InternalBufferOverflowException">
        /// Thrown when the source length or destination length exceeds 0x20000000.<br/>
        /// ソースの長さまたは宛先の長さが 0x20000000 を超えた場合にスローされます。
        /// </exception>
        public bool TryFormat(Span<char> utf16Destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (_source.Length > 0x20000000 || utf16Destination.Length > 0x20000000)
            {
                throw new InternalBufferOverflowException();
            }

            var remaining_in = _source;
            var remaining_out = utf16Destination;

            charsWritten = 0;
            while (!remaining_in.IsEmpty)
            {
                if (remaining_out.IsEmpty)
                {
                    return false;
                }

                var status = Rune.DecodeFromUtf8(remaining_in, out var rune, out int bytesConsumed);

                if (status == System.Buffers.OperationStatus.Done)
                {
                    if (rune.TryEncodeToUtf16(remaining_out, out var written))
                    {
                        charsWritten += written;
                        remaining_out = remaining_out.Slice(written);
                        remaining_in = remaining_in.Slice(bytesConsumed);
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    remaining_out[0] = (char)Rune.ReplacementChar.Value;
                    charsWritten += 1;
                    remaining_out = remaining_out.Slice(1);
                    remaining_in = remaining_in.Slice(1);
                }
            }
            return true;
        }

    }
}
