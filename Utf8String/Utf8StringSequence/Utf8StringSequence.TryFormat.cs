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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (_source.Length > 0x20000000 || utf8Destination.Length > 0x20000000)
            {
                throw new InternalBufferOverflowException();
            }

            return Utf8String.TryFormat(_source, utf8Destination, out bytesWritten, format, provider);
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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        public bool TryFormat(Span<char> utf16Destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (_source.Length > 0x20000000 || utf16Destination.Length > 0x20000000)
            {
                throw new InternalBufferOverflowException();
            }

            return Utf8String.TryFormat(_source, utf16Destination, out charsWritten, format, provider);
        }

    }
}
