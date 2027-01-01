// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers.Binary;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents several UTF-8 strings concatenated into a single caller supplied buffer together with the
    /// <see cref="Range"/> of each string inside the concatenated bytes.<br/>
    /// 呼び出し側が用意した 1 つのバッファに連結した複数の UTF-8 文字列と、連結後のバイト列に含まれる各文字列の
    /// <see cref="Range"/> を表します。
    /// </summary>
    /// <remarks>
    /// The buffer is partitioned into a table of <see cref="Range"/> values, a table of first bytes and the region
    /// exposed as <see cref="Concatenated"/>. Size the buffer with <see cref="GetBufferLength(in Utf8StringMultiSpan)"/>
    /// or one of its overloads before calling a <c>Store</c> method. Because this type is a <c>ref struct</c>, every
    /// result borrows the buffer and cannot outlive it.<br/>
    /// バッファは <see cref="Range"/> のテーブル、先頭バイトのテーブル、<see cref="Concatenated"/> として公開される
    /// 領域に分割されます。<c>Store</c> メソッドを呼び出す前に、
    /// <see cref="GetBufferLength(in Utf8StringMultiSpan)"/> またはそのオーバーロードでバッファのサイズを決定してください。
    /// この型は <c>ref struct</c> であるため、結果はすべてバッファを借用する形で、バッファより長く生存することはできません。
    /// </remarks>
    internal unsafe readonly ref struct ConcatenateUtf8Strings
    {
        /// <summary>
        /// The UTF-8 bytes of all strings stored back-to-back.<br/>
        /// 連続して格納されたすべての文字列の UTF-8 バイト。
        /// </summary>
        public readonly ReadOnlySpan<byte> Concatenated;
        /// <summary>
        /// The range of each string inside <see cref="Concatenated"/>.<br/>
        /// <see cref="Concatenated"/> 内にある各文字列の範囲。
        /// </summary>
        public readonly ReadOnlySpan<Range> Ranges;
        /// <summary>
        /// The region of the buffer reserved for the first byte of each string.<br/>
        /// 各文字列の先頭バイト用にバッファ内に確保された領域。
        /// </summary>
        public readonly ReadOnlySpan<byte> StartBytes;
        /// <summary>
        /// The region of the buffer reserved for the last byte of each string.<br/>
        /// 各文字列の末尾バイト用にバッファ内に確保された領域。
        /// </summary>
        public readonly ReadOnlySpan<byte> EndBytes;
        /// <summary>
        /// 格納している文字列の数
        /// </summary>
        public readonly int Count;
        /// <summary>
        /// 格納している文字列の中で一番長いもの
        /// </summary>
        public readonly int MaxLength;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConcatenateUtf8Strings"/> struct over the slices of an
        /// already filled buffer.<br/>
        /// 既に書き込み済みのバッファのスパンを用いて、新しい <see cref="ConcatenateUtf8Strings"/> 構造体を初期化します。
        /// </summary>
        /// <param name="connected">The concatenated UTF-8 bytes.<br/>
        /// 連結後の UTF-8 バイト。</param>
        /// <param name="ranges">The range of each string inside <paramref name="connected"/>.<br/>
        /// <paramref name="connected"/> 内にある各文字列の範囲。</param>
        /// <param name="startBytes">The region reserved for the first byte of each string.<br/>
        /// 各文字列の先頭バイト用に確保された領域。</param>
        /// <param name="endBytes">The region reserved for the last byte of each string.</param>
        /// <param name="maxLength">格納している文字列の中で一番長いもの。</param>
        private ConcatenateUtf8Strings(ReadOnlySpan<byte> connected, ReadOnlySpan<Range> ranges, ReadOnlySpan<byte> startBytes, ReadOnlySpan<byte> endBytes, int maxLength)
        {
            Concatenated = connected;
            Ranges = ranges;
            StartBytes = startBytes;
            EndBytes = endBytes;
            Count = endBytes.Length;
            MaxLength = maxLength;
        }

        /// <summary>
        /// Gets the length of the buffer required to store the strings held by <paramref name="strings"/>.<br/>
        /// <paramref name="strings"/> が保持する文字列を保存するために必要なバッファの長さを取得します。
        /// </summary>
        /// <param name="strings">The container of the <see cref="Utf8StringSpan"/> values to concatenate.<br/>
        /// 連結する <see cref="Utf8StringSpan"/> のコンテナ。</param>
        /// <returns>The number of bytes needed for the <see cref="Range"/> entries, the first byte entries, the
        /// concatenated UTF-8 bytes and the alignment slack.<br/>
        /// <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 バイト、およびアライメント用の余裕に
        /// 必要なバイト数。</returns>
        /// <exception cref="OverflowException">Thrown when the summed length exceeds <see cref="int.MaxValue"/>.<br/>
        /// 合計長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        public static int GetBufferLength(scoped in Utf8StringMultiSpan strings)
        {
            long length = sizeof(Range) + 8;
            for (int i = 0; i < strings.Count; i++)
            {
                length += (long)strings[i].Length + 2 + sizeof(Range);
            }
            return checked((int)length);
        }

        /// <summary>
        /// Gets the length of the buffer required to store the strings in <paramref name="strings"/>.<br/>
        /// <paramref name="strings"/> に含まれる文字列を保存するために必要なバッファの長さを取得します。
        /// </summary>
        /// <param name="strings">The read-only span of the <see cref="Utf8StringMemory"/> values to concatenate.<br/>
        /// 連結する <see cref="Utf8StringMemory"/> の読み取り専用スパン。</param>
        /// <returns>The number of bytes needed for the <see cref="Range"/> entries, the first byte entries, the
        /// concatenated UTF-8 bytes and the alignment slack.<br/>
        /// <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 バイト、およびアライメント用の余裕に
        /// 必要なバイト数。</returns>
        /// <exception cref="OverflowException">Thrown when the summed length exceeds <see cref="int.MaxValue"/>.<br/>
        /// 合計長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        public static int GetBufferLength(scoped in ReadOnlySpan<Utf8StringMemory> strings)
        {
            long length = sizeof(Range) + 8;
            foreach (var s in strings)
            {
                length += (long)s.Length + 2 + sizeof(Range);
            }
            return checked((int)length);
        }

        /// <summary>
        /// Gets the length of the buffer required to store the UTF-8 encoding of <paramref name="chars"/>.<br/>
        /// <paramref name="chars"/> を UTF-8 エンコードした結果を保存するために必要なバッファの長さを取得します。
        /// </summary>
        /// <param name="chars">The read-only span of the <see cref="char"/> values to concatenate.<br/>
        /// 連結する <see cref="char"/> の読み取り専用スパン。</param>
        /// <returns>The number of bytes needed for the <see cref="Range"/> entries, the first byte entries, the
        /// concatenated UTF-8 bytes and the alignment slack. Each <see cref="char"/> is counted as three bytes, the
        /// maximum length of its UTF-8 encoding.<br/>
        /// <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 バイト、およびアライメント用の余裕に
        /// 必要なバイト数。各 <see cref="char"/> は UTF-8 エンコードの最大長である 3 バイトとして計算されます。</returns>
        /// <exception cref="OverflowException">Thrown when the summed length exceeds <see cref="int.MaxValue"/>.<br/>
        /// 合計長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        public static int GetBufferLength(scoped in ReadOnlySpan<Char> chars)
        {
            long length = sizeof(Range) + 8;
            foreach (var s in chars)
            {
                length += (long)3 + 2 + sizeof(Range);
            }
            return checked((int)length);
        }

        /// <summary>
        /// Gets the length of the buffer required to store the UTF-8 encoding of <paramref name="runes"/>.<br/>
        /// <paramref name="runes"/> を UTF-8 エンコードした結果を保存するために必要なバッファの長さを取得します。
        /// </summary>
        /// <param name="runes">The read-only span of the <see cref="Rune"/> values to concatenate.<br/>
        /// 連結する <see cref="Rune"/> の読み取り専用スパン。</param>
        /// <returns>The number of bytes needed for the <see cref="Range"/> entries, the first byte entries, the
        /// concatenated UTF-8 bytes and the alignment slack. Each <see cref="Rune"/> is counted as four bytes, the
        /// maximum length of its UTF-8 encoding.<br/>
        /// <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 バイト、およびアライメント用の余裕に
        /// 必要なバイト数。各 <see cref="Rune"/> は UTF-8 エンコードの最大長である 4 バイトとして計算されます。</returns>
        /// <exception cref="OverflowException">Thrown when the summed length exceeds <see cref="int.MaxValue"/>.<br/>
        /// 合計長が <see cref="int.MaxValue"/> を超えた場合にスローされます。</exception>
        public static int GetBufferLength(scoped in ReadOnlySpan<Rune> runes)
        {
            long length = sizeof(Range) + 8;
            foreach (var s in runes)
            {
                length += (long)4 + 2 + sizeof(Range);
            }
            return checked((int)length);
        }

        /// <summary>
        /// Copies the strings held by <paramref name="strings"/> back-to-back into <paramref name="buffer"/> and
        /// returns the concatenated bytes together with the <see cref="Range"/> of each string.<br/>
        /// <paramref name="strings"/> が保持する文字列を <paramref name="buffer"/> に連続してコピーし、連結後の
        /// バイト列と各文字列の <see cref="Range"/> を返します。
        /// </summary>
        /// <param name="strings">The container of the <see cref="Utf8StringSpan"/> values to concatenate.<br/>
        /// 連結する <see cref="Utf8StringSpan"/> のコンテナ。</param>
        /// <param name="buffer">The destination buffer, which must be at least as long as the value returned by
        /// <see cref="GetBufferLength(in Utf8StringMultiSpan)"/>.<br/>
        /// 宛先バッファ。<see cref="GetBufferLength(in Utf8StringMultiSpan)"/> が返す値以上の長さが必要です。</param>
        /// <returns>A <see cref="ConcatenateUtf8Strings"/> that exposes the concatenated UTF-8 bytes, the
        /// <see cref="Range"/> of each string and the region reserved for the first bytes.<br/>
        /// 連結後の UTF-8 バイト、各文字列の <see cref="Range"/>、先頭バイト用に確保された領域を公開する
        /// <see cref="ConcatenateUtf8Strings"/>。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="buffer"/> is too short to hold the
        /// <see cref="Range"/> entries, the first byte entries and the concatenated UTF-8 data.<br/>
        /// <paramref name="buffer"/> が <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 データを
        /// 保持するには短い場合にスローされます。</exception>
        public static ConcatenateUtf8Strings Create(scoped in Utf8StringMultiSpan strings, Span<byte> buffer)
        {
            var alignment = buffer.Slice(sizeof(int) - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeof(int) - 1)));
            var ranges = MemoryMarshal.Cast<byte, Range>(alignment).Slice(0, strings.Count);
            var endBytes = alignment.Slice(ranges.Length * sizeof(Range), strings.Count);
            var startBytes = alignment.Slice(ranges.Length * sizeof(Range) + strings.Count, strings.Count);
            var connected = alignment.Slice(ranges.Length * sizeof(Range) + strings.Count + strings.Count);
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < strings.Count; i++)
            {
                var charcter = strings[i];
                var slice = connected.Slice(position, strings[i].Length);
                charcter.CopyTo(slice);
                ranges[i] = new Range(position, position + slice.Length);
                startBytes[i] = slice[0];
                endBytes[i] = slice[^1];
                position += slice.Length;
                maxLength = Math.Max(maxLength, slice.Length);
            }

            connected = connected.Slice(0, position);

            return new ConcatenateUtf8Strings(connected, ranges, startBytes, endBytes, maxLength);
        }

        /// <summary>
        /// Copies the strings in <paramref name="strings"/> back-to-back into <paramref name="buffer"/> and returns
        /// the concatenated bytes together with the <see cref="Range"/> of each string.<br/>
        /// <paramref name="strings"/> に含まれる文字列を <paramref name="buffer"/> に連続してコピーし、連結後の
        /// バイト列と各文字列の <see cref="Range"/> を返します。
        /// </summary>
        /// <param name="strings">The read-only span of the <see cref="Utf8StringMemory"/> values to concatenate.<br/>
        /// 連結する <see cref="Utf8StringMemory"/> の読み取り専用スパン。</param>
        /// <param name="buffer">The destination buffer, which must be at least as long as the value returned by
        /// <see cref="GetBufferLength(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory})"/>.<br/>
        /// 宛先バッファ。
        /// <see cref="GetBufferLength(in System.ReadOnlySpan{YuuSaku.Text.Utf8StringMemory})"/> が返す値以上の長さが必要です。</param>
        /// <returns>A <see cref="ConcatenateUtf8Strings"/> whose <see cref="Concatenated"/> is trimmed to the number of
        /// bytes written.<br/>
        /// <see cref="Concatenated"/> を書き込んだバイト数に切り詰めた <see cref="ConcatenateUtf8Strings"/>。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="buffer"/> is too short to hold the
        /// <see cref="Range"/> entries, the first byte entries and the concatenated UTF-8 data.<br/>
        /// <paramref name="buffer"/> が <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 データを
        /// 保持するには短い場合にスローされます。</exception>
        public static ConcatenateUtf8Strings Create(scoped in ReadOnlySpan<Utf8StringMemory> strings, Span<byte> buffer)
        {
            var alignment = buffer.Slice(sizeof(int) - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeof(int) - 1)));
            var ranges = MemoryMarshal.Cast<byte, Range>(alignment).Slice(0, strings.Length);
            var endBytes = alignment.Slice(ranges.Length * sizeof(Range), strings.Length);
            var startBytes = alignment.Slice(ranges.Length * sizeof(Range) + strings.Length, strings.Length);
            var connected = alignment.Slice(ranges.Length * sizeof(Range) + strings.Length + strings.Length);
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < strings.Length; i++)
            {
                var slice = connected.Slice(position, strings[i].Length);
                strings[i].CopyTo(slice);
                ranges[i] = new Range(position, position + slice.Length);
                startBytes[i] = 0;
                endBytes[i] = 0;
                if (slice.Length > 0)
                {
                    startBytes[i] = slice[0];
                    endBytes[i] = slice[^1];
                    position += slice.Length;
                    maxLength = Math.Max(maxLength, slice.Length);
                }
            }

            connected = connected.Slice(0, position);

            return new ConcatenateUtf8Strings(connected, ranges, startBytes, endBytes, maxLength);
        }

        /// <summary>
        /// Encodes the characters in <paramref name="chars"/> as UTF-8 back-to-back into
        /// <paramref name="buffer"/> and returns the concatenated bytes together with the <see cref="Range"/> of each
        /// character.<br/>
        /// <paramref name="chars"/> に含まれる文字を UTF-8 にエンコードして
        /// <paramref name="buffer"/> に連続して格納し、連結後のバイト列と各文字の <see cref="Range"/> を返します。
        /// </summary>
        /// <param name="chars">The read-only span of the UTF-16 characters to concatenate.<br/>
        /// 連結する UTF-16 文字の読み取り専用スパン。</param>
        /// <param name="buffer">The destination buffer, which must be at least as long as the value returned by
        /// <see cref="GetBufferLength(in System.ReadOnlySpan{char})"/>.<br/>
        /// 宛先バッファ。<see cref="GetBufferLength(in System.ReadOnlySpan{char})"/> が返す値以上の長さが必要です。</param>
        /// <returns>A <see cref="ConcatenateUtf8Strings"/> whose <see cref="Concatenated"/> is trimmed to the number of
        /// bytes written.<br/>
        /// <see cref="Concatenated"/> を書き込んだバイト数に切り詰めた <see cref="ConcatenateUtf8Strings"/>。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="buffer"/> is too short to hold the
        /// <see cref="Range"/> entries, the first byte entries and the concatenated UTF-8 data.<br/>
        /// <paramref name="buffer"/> が <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 データを
        /// 保持するには短い場合にスローされます。</exception>
        /// <exception cref="InternalBufferOverflowException">Thrown when a character does not fit in the remaining
        /// destination space.<br/>
        /// 文字が宛先の残り領域に収まらない場合にスローされます。</exception>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字が見つかった場合にスローされます。</exception>
        public static ConcatenateUtf8Strings Create(scoped in ReadOnlySpan<Char> chars, Span<byte> buffer)
        {
            var alignment = buffer.Slice(sizeof(int) - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeof(int) - 1)));
            var ranges = MemoryMarshal.Cast<byte, Range>(alignment).Slice(0, chars.Length);
            var endBytes = alignment.Slice(ranges.Length * sizeof(Range), chars.Length);
            var startBytes = alignment.Slice(ranges.Length * sizeof(Range) + chars.Length, chars.Length);
            var connected = alignment.Slice(ranges.Length * sizeof(Range) + chars.Length + chars.Length);
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < chars.Length; i++)
            {
                var slice = connected.Slice(position);
                var bytesWritten = GetUtf8Bytes(new ReadOnlySpan<char>(in chars[i]), slice);
                ranges[i] = new Range(position, position + bytesWritten);
                startBytes[i] = slice[0];
                endBytes[i] = slice[bytesWritten - 1];
                position += bytesWritten;
                maxLength = Math.Max(maxLength, bytesWritten);
            }

            connected = connected.Slice(0, position);

            return new ConcatenateUtf8Strings(connected, ranges, startBytes, endBytes, maxLength);
        }

        /// <summary>
        /// Encodes the runes in <paramref name="runes"/> as UTF-8 back-to-back into <paramref name="buffer"/> and
        /// returns the concatenated bytes together with the <see cref="Range"/> of each rune.<br/>
        /// <paramref name="runes"/> に含まれるルーンを UTF-8 にエンコードして
        /// <paramref name="buffer"/> に連続して格納し、連結後のバイト列と各ルーンの <see cref="Range"/> を返します。
        /// </summary>
        /// <param name="runes">The read-only span of the <see cref="Rune"/> values to concatenate.<br/>
        /// 連結する <see cref="Rune"/> の読み取り専用スパン。</param>
        /// <param name="buffer">The destination buffer, which must be at least as long as the value returned by
        /// <see cref="GetBufferLength(in System.ReadOnlySpan{System.Text.Rune})"/>.<br/>
        /// 宛先バッファ。<see cref="GetBufferLength(in System.ReadOnlySpan{System.Text.Rune})"/> が返す値以上の長さが必要です。</param>
        /// <returns>A <see cref="ConcatenateUtf8Strings"/> whose <see cref="Concatenated"/> is trimmed to the number of
        /// bytes written.<br/>
        /// <see cref="Concatenated"/> を書き込んだバイト数に切り詰めた <see cref="ConcatenateUtf8Strings"/>。</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="buffer"/> is too short to hold the
        /// <see cref="Range"/> entries, the first byte entries and the concatenated UTF-8 data, or when a
        /// <see cref="Rune"/> is invalid.<br/>
        /// <paramref name="buffer"/> が <see cref="Range"/> エントリ、先頭バイトエントリ、連結後の UTF-8 データを
        /// 保持するには短い場合、または <see cref="Rune"/> が無効な場合にスローされます。</exception>
        public static ConcatenateUtf8Strings Create(scoped in ReadOnlySpan<Rune> runes, Span<byte> buffer)
        {
            var alignment = buffer.Slice(sizeof(int) - (int)((nint)Unsafe.AsPointer(ref buffer[0]) & (sizeof(int) - 1)));
            var ranges = MemoryMarshal.Cast<byte, Range>(alignment).Slice(0, runes.Length);
            var endBytes = alignment.Slice(ranges.Length * sizeof(Range), runes.Length);
            var startBytes = alignment.Slice(ranges.Length * sizeof(Range) + runes.Length, runes.Length);
            var connected = alignment.Slice(ranges.Length * sizeof(Range) + runes.Length + runes.Length);
            var position = 0;
            var maxLength = 0;

            for (int i = 0; i < runes.Length; i++)
            {
                var slice = connected.Slice(position);
                var bytesWritten = runes[i].EncodeToUtf8(slice);
                ranges[i] = new Range(position, position + bytesWritten);
                startBytes[i] = slice[0];
                endBytes[i] = slice[bytesWritten - 1];
                position += bytesWritten;
                maxLength = Math.Max(maxLength, bytesWritten);
            }

            connected = connected.Slice(0, position);

            return new ConcatenateUtf8Strings(connected, ranges, startBytes, endBytes, maxLength);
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
        private static int GetUtf8Bytes(scoped in ReadOnlySpan<char> source, scoped in Span<byte> destination, bool replaceInvalidSequences = false)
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
