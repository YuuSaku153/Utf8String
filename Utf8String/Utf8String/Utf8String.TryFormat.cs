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
        /// Formats the value of the current instance into the specified span of bytes.<br/>
        /// 現在のインスタンスの値を指定されたバイトのスパンにフォーマットします。
        /// </summary>
        /// <param name="source">
        /// </param>
        /// <param name="destination">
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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        internal static bool TryFormat(Utf8StringSequence source, Span<byte> destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (destination.Length < source.Length)
            {
                bytesWritten = 0;
                return false;
            }

            source.CopyTo(destination);
            return TryFormat(destination.Slice(0, (int)source.Length), destination, out bytesWritten, format, provider);
        }

        /// <summary>
        /// Formats the value of the current instance into the specified span of bytes.<br/>
        /// 現在のインスタンスの値を指定されたバイトのスパンにフォーマットします。
        /// </summary>
        /// <param name="source">
        /// </param>
        /// <param name="destination">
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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        internal static bool TryFormat(Utf8StringSpan source, Span<byte> destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (destination.Length < source.Length)
            {
                bytesWritten = 0;
                return false;
            }

            if (format.IsEmpty)
            {
                if (source.TryCopyTo(destination))
                {
                    bytesWritten = source.Length;
                    return true;
                }
            }

            if (format.StartsWith("int:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.Integer | NumberStyles.AllowThousands;
                var value = Int128.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("int:".Length), provider);
            }
            else if (format.StartsWith("uint:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.Integer | NumberStyles.AllowThousands;
                var value = UInt128.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("uint:".Length), provider);
            }
            else if(format.StartsWith("hex:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.HexNumber;
                var value = Int128.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("hex:".Length), provider);
            }
            else if (format.StartsWith("uhex:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.HexNumber;
                var value = UInt128.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("uhex:".Length), provider);
            }
            else if (format.StartsWith("double:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.Float | NumberStyles.AllowThousands;
                var value = double.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("double:".Length), provider);
            }
            else if (format.StartsWith("decimal:", StringComparison.OrdinalIgnoreCase))
            {
                var style = NumberStyles.Float | NumberStyles.AllowThousands;
                var value = decimal.Parse(source, style, provider);
                return value.TryFormat(destination, out bytesWritten, format.Slice("decimal:".Length), provider);
            }
            else if (format.StartsWith("DateTime:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces;
                var value = DateTime.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTime:".Length), provider);
            }
            else if (format.StartsWith("DateTimeOffset:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces;
                var value = DateTimeOffset.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTimeOffset:".Length), provider);
            }
            else if (format.StartsWith("DateTimeL:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal;
                var value = DateTime.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTimeL:".Length), provider);
            }
            else if (format.StartsWith("DateTimeOffsetL:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal;
                var value = DateTimeOffset.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTimeOffsetL:".Length), provider);
            }
            else if (format.StartsWith("DateTimeU:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;
                var value = DateTime.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTimeU:".Length), provider);
            }
            else if (format.StartsWith("DateTimeOffsetU:", StringComparison.OrdinalIgnoreCase))
            {
                using var buffer = new AllocChars(source.Length, stackalloc char[128]);
                for (int i = 0; i < buffer.Span.Length; i++) buffer.Span[i] = (char)source[i];
                var style = DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;
                var value = DateTimeOffset.Parse(buffer.Span.Slice(0, source.Length), provider, style);
                return value.TryFormat(destination, out bytesWritten, format.Slice("DateTimeOffsetU:".Length), provider);
            }
            else
            {
                if (source.TryCopyTo(destination))
                {
                    bytesWritten = source.Length;
                    return true;
                }
            }

            bytesWritten = 0;
            return false;
        }

        /// <summary>
        /// Formats the value of the current instance into the specified span of chars.<br/>
        /// 現在のインスタンスの値を指定された文字のスパンにフォーマットします。
        /// </summary>
        /// <param name="source">
        /// </param>
        /// <param name="destination">
        /// The span to write into.<br/>
        /// 書き込み先の文字のスパン。
        /// </param>
        /// <param name="charsWritten">
        /// When this method returns, contains the number of bytes written.<br/>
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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        internal static bool TryFormat(Utf8StringSequence source, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            using var buffer = new AllocBytes(destination.Length, stackalloc byte[512]);
            if (TryFormat(source, buffer.Span, out var bytesWritten, format, provider))
            {
                charsWritten = Encoding.UTF8.GetChars(buffer.Span.Slice(0, bytesWritten), destination);
                return true;
            }
            charsWritten = 0;
            return false;
        }

        /// <summary>
        /// Formats the value of the current instance into the specified span of chars.<br/>
        /// 現在のインスタンスの値を指定された文字のスパンにフォーマットします。
        /// </summary>
        /// <param name="source">
        /// </param>
        /// <param name="destination">
        /// The span to write into.<br/>
        /// 書き込み先の文字のスパン。
        /// </param>
        /// <param name="charsWritten">
        /// When this method returns, contains the number of bytes written.<br/>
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
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        internal static bool TryFormat(Utf8StringSpan source, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            using var buffer = new AllocBytes(destination.Length, stackalloc byte[512]);
            if (TryFormat(source, buffer.Span, out var bytesWritten, format, provider))
            {
                charsWritten = Encoding.UTF8.GetChars(buffer.Span.Slice(0, bytesWritten), destination);
                return true;
            }
            charsWritten = 0;
            return false;
        }

    }
}
