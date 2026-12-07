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
    /// UTF-8 String
    /// </summary>
    public static partial class Utf8String
    {
        /// <summary>
        /// Converts a string to a <see cref="Utf8StringMemory"/> instance by encoding it as UTF-8.<br/>
        /// 文字列を UTF-8 エンコードして <see cref="Utf8StringMemory"/> インスタンスに変換します。
        /// </summary>
        /// <param name="value">The string to convert.<br/>
        /// 変換する文字列。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the UTF-8 encoded bytes.<br/>
        /// UTF-8 エンコードされたバイトを含む <see cref="Utf8StringMemory" />。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringMemory Convert(string value)
        {
            return new Utf8StringMemory(Encoding.UTF8.GetBytes(value));
        }

        /// <summary>
        /// Formats an interpolated string using the provided handler and returns it as a <see cref="Utf8StringMemory"/>.<br/>
        /// 提供されたハンドラーを使用して補間文字列をフォーマットし、<see cref="Utf8StringMemory"/> として返します。
        /// </summary>
        /// <param name="handler">The interpolated string handler containing the formatted content.<br/>
        /// フォーマットされたコンテンツを含む補間文字列ハンドラー。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the formatted UTF-8 encoded bytes.<br/>
        /// フォーマットされた UTF-8 エンコードされたバイトを含む <see cref="Utf8StringMemory" />。</returns>
        public static Utf8StringMemory Format(ref InterpolatedUtf8StringHandler handler)
        {
            return new Utf8StringMemory(handler.ToArray());
        }

        /// <summary>
        /// Formats an interpolated string using the provided handler and buffer, returning a <see cref="Utf8StringSpan"/>
        /// that references the written portion of the buffer.<br/>
        /// 提供されたハンドラーとバッファーを使用して補間文字列をフォーマットし、バッファーの書き込まれた部分を参照する
        /// <see cref="Utf8StringSpan"/> を返します。
        /// </summary>
        /// <param name="buffer">The buffer to use for storing the formatted UTF-8 encoded data.<br/>
        /// フォーマットされた UTF-8 エンコードされたデータを格納するために使用するバッファー。</param>
        /// <param name="handler">The interpolated string handler containing the formatted content.<br/>
        /// フォーマットされたコンテンツを含む補間文字列ハンドラー。</param>
        /// <returns>A <see cref="Utf8StringSpan"/> referencing the written bytes in the buffer.<br/>
        /// バッファー内の書き込まれたバイトを参照する <see cref="Utf8StringSpan" />。</returns>
        public static Utf8StringSpan Format(Span<byte> buffer, [InterpolatedStringHandlerArgument(nameof(buffer))] ref InterpolatedUtf8StringHandler handler)
        {
            return buffer.Slice(0, handler.BytesWritten);
        }

    }
}
