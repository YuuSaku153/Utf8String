// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    public static partial class Utf8StringSequenceExpansions
    {
        /// <summary>
        /// Removes all trailing whitespace characters from the end of the UTF-8 string.<br/>
        /// UTF-8 文字列の末尾からすべての空白文字を削除します。
        /// </summary>
        /// <returns>The trimmed Utf8StringMemory. / 切り詰められた Utf8StringMemory。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source)
        {
            return source.TrimEnd(Utf8String.WhiteSpacesSearchValues);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSequence if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped in Utf8StringMemory trimString)
        {
            return source.TrimEnd(trimString.Span);
        }

        /// <summary>
        /// Removes the specified UTF-8 string from the end of the Utf8StringSequence if it ends with that string.<br/>
        /// 指定された UTF-8 文字列で終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimString">The string to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveInlining)]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped Utf8StringSpan trimString)
        {
            if (source.Length <= 0 || trimString.Length <= 0)
            {
                return source;
            }
            if (source.Length < trimString.Length)
            {
                return source;
            }

            var trimed = source;
            var reader = new SequenceReader<byte>(trimed);
            ReadOnlySequence<byte> before;

            while (reader.TryReadTo(out before, trimString, advancePastDelimiter: false))
            {
                if (reader.Remaining == trimString.Length)
                {
                    if (reader.Consumed >= trimString.Length)
                    {
                        reader.Rewind(trimString.Length);

                        while (reader.IsNext(trimString))
                        {
                            if (reader.Consumed >= trimString.Length)
                            {
                                reader.Rewind(trimString.Length);
                            }
                            else
                            {
                                return trimed.Slice(0, reader.Position);
                            }
                        }

                        reader.Advance(trimString.Length);
                    }

                    return trimed.Slice(0, reader.Position);
                }
                else
                {
                    reader.Advance(1);
                }
            }

            return trimed;
        }

        /// <summary>
        /// Removes all trailing bytes that match any value in the specified span from the Utf8StringSequence.<br/>
        /// 指定されたスパン内のいずれかのバイト値に一致するすべての末尾バイトを Utf8StringSequence から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence instance to trim. / トリムする Utf8StringSequence インスタンス。</param>
        /// <param name="trimBytes">A span containing the byte values to remove from the end. / 末尾から削除するバイト値を含むスパン。</param>
        /// <returns>The trimmed Utf8StringSequence with trailing matching bytes removed. / 末尾の一致するバイトが削除された Utf8StringSequence。</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, scoped ReadOnlySpan<byte> trimBytes)
        {
            if (!source.IsEmpty)
            {
                var reader = new SequenceReader<byte>(source);

                reader.AdvanceToEnd();
                reader.Rewind(1);

                while (reader.TryPeek(out var value) && (trimBytes.IndexOf(value) >= 0))
                {
                    if (reader.Remaining >= reader.Length)
                    {
                        return Utf8StringSequence.Empty;
                    }

                    reader.Rewind(1);
                }

                return source.Slice(0, reader.Consumed + 1);
            }

            return source;
        }

        /// <summary>
        /// Removes the specified set of characters from the end of the Utf8StringSequence.<br/>
        /// 指定された文字セットを Utf8StringSequence の末尾から削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimChars">The characters to remove from the end. / 末尾から削除する文字。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<char> trimChars)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimChars);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimChars, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Trims all trailing characters that are contained in the specified array of Rune values from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定された Rune 値の配列に含まれるすべての文字を切り取ります。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimRunes">The runes to remove from the end. / 末尾から削除する Rune。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<Rune> trimRunes)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimRunes);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimRunes, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringSequence if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, params scoped ReadOnlySpan<Utf8StringMemory> trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes the specified UTF-8 strings from the end of the Utf8StringSequence if it ends with any of those strings.<br/>
        /// 指定された UTF-8 文字列のいずれかで終わる場合、Utf8StringSequence の末尾からその文字列を削除します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 切り詰める Utf8StringSequence。</param>
        /// <param name="trimStrings">The strings to remove from the end. / 末尾から削除する文字列。</param>
        /// <returns>The trimmed Utf8StringSequence. / 切り詰められた Utf8StringSequence。</returns>
        [SkipLocalsInit]
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, in Utf8StringMultiSpan trimStrings)
        {
            var bufferLength = ConcatenateUtf8Strings.GetBufferLength(in trimStrings);
            using var buffer = new BytesAllocator(bufferLength, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            var concatenate = ConcatenateUtf8Strings.Create(in trimStrings, buffer.Span);
            return source.TrimEnd(in concatenate);
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringSequence with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSequence。</returns>
        [SkipLocalsInit]
        private static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, in ConcatenateUtf8Strings trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            if (trimValues.Count <= 0)
            {
                return source;
            }

            var trimed = source;

            while (Utf8String.EndsWithAny(trimed, in trimValues, out int matchLength) >= 0 && matchLength > 0)
            {
                trimed = trimed.Slice(0, trimed.Length - matchLength);
            }

            return trimed;
        }

        /// <summary>
        /// Removes all occurrences of any of the specified search values from the end of the Utf8StringSequence.<br/>
        /// Utf8StringSequence の末尾から、指定された検索値のいずれかの出現をすべて削除します。<br/>
        /// This method uses optimized search values for efficient trimming operations.<br/>
        /// このメソッドは、効率的な切り詰め操作のために最適化された検索値を使用します。
        /// </summary>
        /// <param name="source">The Utf8StringSequence to trim. / 削除を行う Utf8StringSequence。</param>
        /// <param name="trimValues">The search values containing the strings to remove from the end. / 末尾から削除する文字列を含む検索値。</param>
        /// <returns>The Utf8StringSequence with matching strings removed from the end. / 末尾の一致する文字列が削除された Utf8StringSequence。</returns>
        public static Utf8StringSequence TrimEnd(in this Utf8StringSequence source, Utf8SearchValues trimValues)
        {
            if (source.Length <= 0)
            {
                return source;
            }

            if (trimValues.Count <= 0)
            {
                return source;
            }

            var trimed = source;

            while (Utf8String.EndsWithAny(trimed, trimValues, out int matchLength) >= 0 && matchLength > 0)
            {
                trimed = trimed.Slice(0, trimed.Length - matchLength);
            }

            return trimed;
        }

        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimEnd(Utf8StringSpan trimString) instead.", true)]
        public static Utf8StringSequence TrimEnd(this Utf8StringSequence source, string unicodeString)
        {
            throw new NotSupportedException();
        }


        /// <summary>
        /// Do not use this overload.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("Do not use this overload. Use TrimEnd(ReadOnlySpan<Utf8StringMemory> trimStrings) instead.", true)]
        public static Utf8StringSequence TrimEnd(this Utf8StringSequence source, params scoped ReadOnlySpan<string> unicodeStrings)
        {
            throw new NotSupportedException();
        }

    }
}
