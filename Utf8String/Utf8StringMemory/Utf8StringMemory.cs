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
using System.Diagnostics.CodeAnalysis;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents an immutable UTF-8 encoded string memory structure that provides efficient access to UTF-8 data.
    /// UTF-8 エンコードされた文字列メモリを表す不変構造体で、UTF-8 データへの効率的なアクセスを提供します。
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public readonly partial struct Utf8StringMemory :
        IEnumerable, IEnumerable<byte>, IEnumerable<char>, IEnumerable<Rune>,
        IComparable<Utf8StringSequence>, IComparable<Utf8StringMemory>, IComparable<Utf8StringSpan>, IComparable,
        IEquatable<Utf8StringSequence>, IEquatable<Utf8StringMemory>, IEquatable<Utf8StringSpan>,
        ISpanFormattable, IUtf8SpanFormattable
    {
        internal readonly ReadOnlyMemory<byte> _source;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemory"/> struct from a <see cref="ReadOnlyMemory{T}"/>.<br/>
        /// <see cref="ReadOnlyMemory{T}"/> から新しい <see cref="Utf8StringMemory"/> 構造体を初期化します。
        /// </summary>
        /// <param name="memory">The read-only memory containing UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを含む読み取り専用メモリ。</param>
        public Utf8StringMemory(ReadOnlyMemory<byte> memory)
        {
            _source = memory;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemory"/> struct from a <see cref="Memory{T}"/>.<br/>
        /// <see cref="Memory{T}"/> から新しい <see cref="Utf8StringMemory"/> 構造体を初期化します。
        /// </summary>
        /// <param name="memory">The memory containing UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを含むメモリ。</param>
        public Utf8StringMemory(Memory<byte> memory)
        {
            _source = memory;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemory"/> struct from a byte array.<br/>
        /// バイト配列から新しい <see cref="Utf8StringMemory"/> 構造体を初期化します。
        /// </summary>
        /// <param name="array">The byte array containing UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを含むバイト配列。</param>
        public Utf8StringMemory(byte[] array)
        {
            _source = array;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringMemory"/> struct from a byte array with a specified start position and length.<br/>
        /// 開始位置と長さを指定して、バイト配列から新しい <see cref="Utf8StringMemory"/> 構造体を初期化します。
        /// </summary>
        /// <param name="array">The byte array containing UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを含むバイト配列。</param>
        /// <param name="start">The zero-based starting index of the range.<br/>
        /// 範囲のゼロベースの開始インデックス。</param>
        /// <param name="length">The length of the range.<br/>
        /// 範囲の長さ。</param>
        public Utf8StringMemory(byte[] array, int start, int length)
        {
            _source = new ReadOnlyMemory<byte>(array, start, length);
        }

        /// <summary>
        /// Returns a read-only memory view of the underlying data.<br/>
        /// 基盤となるデータの読み取り専用メモリビューを返します。
        /// </summary>
        /// <returns>A <see cref="ReadOnlyMemory{T}"/> representing the UTF-8 data.<br/>
        /// UTF-8 データを表す <see cref="ReadOnlyMemory{T}"/>。</returns>
        public ReadOnlyMemory<byte> AsMemory() => _source;
        /// <summary>
        /// Returns a read-only span view of the underlying data.<br/>
        /// 基盤となるデータの読み取り専用スパンビューを返します。
        /// </summary>
        /// <returns>A <see cref="ReadOnlySpan{T}"/> representing the UTF-8 data.<br/>
        /// UTF-8 データを表す <see cref="ReadOnlySpan{T}"/>。</returns>
        public ReadOnlySpan<byte> AsSpan() => _source.Span;
        /// <summary>
        /// Returns a read-only sequence view of the underlying data.<br/>
        /// 基盤となるデータの読み取り専用シーケンスビューを返します。
        /// </summary>
        /// <returns>A <see cref="ReadOnlySequence{T}"/> representing the UTF-8 data.<br/>
        /// UTF-8 データを表す <see cref="ReadOnlySequence{T}"/>。</returns>
        public ReadOnlySequence<byte> AsSequence() => new ReadOnlySequence<byte>(_source);
        /// <summary>
        /// Gets a <see cref="Utf8StringSpan"/> view of the underlying data.<br/>
        /// 基盤となるデータの <see cref="Utf8StringSpan"/> ビューを取得します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpan"/> representing the UTF-8 data.<br/>
        /// UTF-8 データを表す <see cref="Utf8StringSpan"/>。</returns>
        public Utf8StringSpan Span { get => _source.Span; }
        /// <summary>
        /// Gets a <see cref="Utf8StringSequence"/> view of the underlying data.<br/>
        /// 基盤となるデータの <see cref="Utf8StringSequence"/> ビューを取得します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSequence"/> representing the UTF-8 data.<br/>
        /// UTF-8 データを表す <see cref="Utf8StringSequence"/>。</returns>
        public Utf8StringSequence Sequence => new Utf8StringSequence(_source);

        /// <summary>
        /// Gets the byte at the specified index.<br/>
        /// 指定したインデックスのバイトを取得します。
        /// </summary>
        /// <param name="index">The zero-based index of the byte to get.<br/>
        /// 取得するバイトのゼロベースのインデックス。</param>
        /// <returns>The byte at the specified index.<br/>
        /// 指定したインデックスのバイト。</returns>
        [Obsolete("Use AsSpan() instead, as this can hurt performance.（パフォーマンスを損なう可能性があるため、代わりに AsSpan() を使用してください。）")]
        public byte this[int index] => _source.Span[index];
        /// <summary>
        /// Gets an empty <see cref="Utf8StringMemory"/> instance.<br/>
        /// 空の <see cref="Utf8StringMemory"/> インスタンスを取得します。
        /// </summary>
        /// <returns>An empty <see cref="Utf8StringMemory"/> instance.<br/>
        /// 空の <see cref="Utf8StringMemory"/> インスタンス。</returns>
        public static Utf8StringMemory Empty { get => default; }
        /// <summary>
        /// Gets the length of the UTF-8 data in bytes.<br/>
        /// UTF-8 データのバイト長を取得します。
        /// </summary>
        /// <returns>The length of the UTF-8 data in bytes.<br/>
        /// UTF-8 データのバイト長。</returns>
        public int Length => _source.Length;
        /// <summary>
        /// Gets a value indicating whether the UTF-8 data is empty.<br/>
        /// UTF-8 データが空かどうかを示す値を取得します。
        /// </summary>
        /// <returns><see langword="true"/> if the data is empty; otherwise, <see langword="false"/>.<br/>
        /// データが空の場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool IsEmpty => _source.IsEmpty;

        /// <summary>
        /// Pins the underlying memory, preventing it from being moved by the garbage collector.<br/>
        /// 基盤となるメモリをピン留めし、ガベージコレクターによって移動されないようにします。
        /// </summary>
        /// <returns>A <see cref="MemoryHandle"/> that represents the pinned memory.<br/>
        /// ピン留めされたメモリを表す <see cref="MemoryHandle"/>。</returns>
        public MemoryHandle Pin() => _source.Pin();
        /// <summary>
        /// Creates a new array containing all the bytes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> 内のすべてのバイトを含む新しい配列を作成します。
        /// </summary>
        /// <returns>A byte array containing all the bytes.<br/>
        /// すべてのバイトを含むバイト配列。</returns>
        public byte[] ToArray() => _source.ToArray();
        /// <summary>
        /// Creates a new <see cref="List{T}"/> containing all the bytes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> 内のすべてのバイトを含む新しい <see cref="List{T}"/> を作成します。
        /// </summary>
        /// <returns>A <see cref="List{T}"/> containing all the bytes.<br/>
        /// すべてのバイトを含む <see cref="List{T}"/>。</returns>
        public List<byte> ToList() => [.. _source.Span];
        /// <summary>
        /// Creates a new <see cref="Utf8StringMemory"/> that contains a contiguous range of bytes from the current instance.<br/>
        /// 現在のインスタンスから連続したバイト範囲を含む新しい <see cref="Utf8StringMemory"/> を作成します。
        /// </summary>
        /// <param name="start">The zero-based starting index of the range.<br/>
        /// 範囲のゼロベースの開始インデックス。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the specified range.<br/>
        /// 指定した範囲を含む <see cref="Utf8StringMemory"/>。</returns>
        public Utf8StringMemory Slice(int start) => new Utf8StringMemory((ReadOnlyMemory<byte>)this._source.Slice(start));
        /// <summary>
        /// Creates a new <see cref="Utf8StringMemory"/> that contains a contiguous range of bytes from the current instance.<br/>
        /// 現在のインスタンスから連続したバイト範囲を含む新しい <see cref="Utf8StringMemory"/> を作成します。
        /// </summary>
        /// <param name="start">The zero-based starting index of the range.<br/>
        /// 範囲のゼロベースの開始インデックス。</param>
        /// <param name="length">The length of the range.<br/>
        /// 範囲の長さ。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the specified range.<br/>
        /// 指定した範囲を含む <see cref="Utf8StringMemory"/>。</returns>
        public Utf8StringMemory Slice(int start, int length) => new Utf8StringMemory((ReadOnlyMemory<byte>)this._source.Slice(start, length));
        /// <summary>
        /// Determines whether the underlying data is valid UTF-8.<br/>
        /// 基盤となるデータが有効な UTF-8 かどうかを判定します。
        /// </summary>
        /// <returns><see langword="true"/> if the data is valid UTF-8; otherwise, <see langword="false"/>.<br/>
        /// データが有効な UTF-8 の場合は <see langword="true"/>。それ以外は <see langword="false"/>。</returns>
        public bool IsUtf8Valid() => System.Text.Unicode.Utf8.IsValid(_source.Span);
        /// <summary>
        /// Copies the contents of this <see cref="Utf8StringMemory"/> to a destination memory.<br/>
        /// この <see cref="Utf8StringMemory"/> の内容を宛先のメモリにコピーします。
        /// </summary>
        /// <param name="destination">The destination memory where the data will be copied.<br/>
        /// データがコピーされる宛先のメモリ。</param>
        public void CopyTo(Memory<byte> destination) => _source.CopyTo(destination);
        /// <summary>
        /// Copies the contents of this <see cref="Utf8StringMemory"/> to a destination span.<br/>
        /// この <see cref="Utf8StringMemory"/> の内容を宛先のスパンにコピーします。
        /// </summary>
        /// <param name="destination">The destination span where the data will be copied.<br/>
        /// データがコピーされる宛先のスパン。</param>
        public void CopyTo(Span<byte> destination) => _source.Span.CopyTo(destination);

        /// <summary>
        /// Converts a <see cref="ReadOnlyMemory{T}"/> to a <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="ReadOnlyMemory{T}"/> を <see cref="Utf8StringMemory"/> に変換します。
        /// </summary>
        /// <param name="memory">The read-only memory to convert.<br/>
        /// 変換する読み取り専用メモリ。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> instance.<br/>
        /// <see cref="Utf8StringMemory"/> インスタンス。</returns>
        public static implicit operator Utf8StringMemory(ReadOnlyMemory<byte> memory) => new Utf8StringMemory(memory);
        /// <summary>
        /// Converts a <see cref="Memory{T}"/> to a <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Memory{T}"/> を <see cref="Utf8StringMemory"/> に変換します。
        /// </summary>
        /// <param name="memory">The memory to convert.<br/>
        /// 変換するメモリ。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> instance.<br/>
        /// <see cref="Utf8StringMemory"/> インスタンス。</returns>
        public static implicit operator Utf8StringMemory(Memory<byte> memory) => new Utf8StringMemory(memory);
        /// <summary>
        /// Converts a byte array to a <see cref="Utf8StringMemory"/>.<br/>
        /// バイト配列を <see cref="Utf8StringMemory"/> に変換します。
        /// </summary>
        /// <param name="array">The byte array to convert.<br/>
        /// 変換するバイト配列。</param>
        /// <returns>A <see cref="Utf8StringMemory"/> instance.<br/>
        /// <see cref="Utf8StringMemory"/> インスタンス。</returns>
        public static implicit operator Utf8StringMemory(byte[] array) => new Utf8StringMemory(array);
        /// <summary>
        /// Converts a <see cref="Utf8StringMemory"/> to a <see cref="ReadOnlyMemory{T}"/>.<br/>
        /// <see cref="Utf8StringMemory"/> を <see cref="ReadOnlyMemory{T}"/> に変換します。
        /// </summary>
        /// <param name="utf8str">The <see cref="Utf8StringMemory"/> to convert.<br/>
        /// 変換する <see cref="Utf8StringMemory"/>。</param>
        /// <returns>A <see cref="ReadOnlyMemory{T}"/> instance.<br/>
        /// <see cref="ReadOnlyMemory{T}"/> インスタンス。</returns>
        public static implicit operator ReadOnlyMemory<byte>(Utf8StringMemory utf8str) => utf8str._source;

        /// <summary>
        /// Returns the hash code for this instance.<br/>
        /// このインスタンスのハッシュコードを返します。
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.<br/>
        /// 32 ビット符号付き整数のハッシュコード。</returns>
        public override int GetHashCode()
        {
            Fnv1aHash hash = new();
            hash.AddBytes(_source.Span);
            return hash.ToHashCode();
        }

        /// <summary>
        /// Converts the underlying UTF-8 bytes to a string.<br/>
        /// 基盤となる UTF-8 バイトを文字列に変換します。
        /// </summary>
        /// <returns>A string representation of the UTF-8 data.<br/>
        /// UTF-8 データの文字列表現。</returns>
        public override string ToString() => Encoding.UTF8.GetString(_source.Span);
        /// <summary>
        /// Converts the underlying UTF-8 bytes to a string using the specified format and format provider.<br/>
        /// 指定した形式と形式プロバイダーを使用して、基盤となる UTF-8 バイトを文字列に変換します。
        /// </summary>
        /// <param name="format">Not used.</param>
        /// <param name="formatProvider">Not used.</param>
        /// <returns>A string representation of the UTF-8 data.<br/>
        /// UTF-8 データの文字列表現。</returns>
        public string ToString(string? format, IFormatProvider? formatProvider) => ToString();

    }
}
