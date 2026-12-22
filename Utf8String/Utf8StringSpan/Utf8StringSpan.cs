// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents a immutable UTF-8 encoded string span structure that provides efficient stack-allocated access to UTF-8 data.<br/>
    /// UTF-8 エンコードされた文字列スパンを表す不変可変構造体で、UTF-8 データへの効率的なスタック割り当てアクセスを提供します。
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public readonly ref partial struct Utf8StringSpan :
        IComparable<Utf8StringSequence>, IComparable<Utf8StringMemory>, IComparable<Utf8StringSpan>, IComparable,
        IEquatable<Utf8StringSequence>, IEquatable<Utf8StringMemory>, IEquatable<Utf8StringSpan>,
        ISpanFormattable, IUtf8SpanFormattable
    {
        internal readonly ReadOnlySpan<byte> _source;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a read-only byte span.<br/>
        /// 読み取り専用のバイトスパンから新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="span">The UTF-8 encoded data to wrap. <br/>
        /// 包む UTF-8 エンコードされたデータ。</param>
        public Utf8StringSpan(ReadOnlySpan<byte> span)
        {
            _source = span;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a <see cref="Utf8StringMemory" />.<br/>
        /// <see cref="Utf8StringMemory" /> から新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The UTF-8 memory to access. <br/>
        /// アクセスする UTF-8 メモリ。</param>
        public Utf8StringSpan(Utf8StringMemory memory)
        {
            _source = memory.Span;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a read-only memory of bytes.<br/>
        /// 読み取り専用のバイトメモリから新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The read-only memory to access. <br/>
        /// アクセスする読み取り専用のメモリ。</param>
        public Utf8StringSpan(ReadOnlyMemory<byte> memory)
        {
            _source = memory.Span;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a memory of bytes.<br/>
        /// バイトメモリから新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The memory to access. <br/>
        /// アクセスするメモリ。</param>
        public Utf8StringSpan(Memory<byte> memory)
        {
            _source = memory.Span;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a reference to a single byte.<br/>
        /// 単一バイトへの参照から新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="reference">The reference to the first byte of the UTF-8 data. <br/>
        /// UTF-8 データの最初のバイトへの参照。</param>
        public Utf8StringSpan(ref readonly byte reference)
        {
            _source = new ReadOnlySpan<byte>(in reference);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a byte array.<br/>
        /// バイト配列から新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="array">The byte array containing UTF-8 encoded data. <br/>
        /// UTF-8 エンコードされたデータを含むバイト配列。</param>
        public Utf8StringSpan(byte[]? array)
        {
            _source = new ReadOnlySpan<byte>(array);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a pointer and length.<br/>
        /// ポインタと長さから新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="pointer">The pointer to the UTF-8 encoded data. <br/>
        /// UTF-8 エンコードされたデータへのポインタ。</param>
        /// <param name="length">The length of the data in bytes. <br/>
        /// バイト単位のデータ長。</param>
        unsafe public Utf8StringSpan(void* pointer, int length)
        {
            _source = new ReadOnlySpan<byte>(pointer, length);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSpan" /> structure from a byte array with offset and length.<br/>
        /// オフセットと長さ付きのバイト配列から新しい <see cref="Utf8StringSpan" /> インスタンスを初期化します。
        /// </summary>
        /// <param name="array">The byte array containing UTF-8 encoded data. <br/>
        /// UTF-8 エンコードされたデータを含むバイト配列。</param>
        /// <param name="start">The starting index in the array. <br/>
        /// 配列内の開始インデックス。</param>
        /// <param name="length">The length of the data in bytes. <br/>
        /// バイト単位のデータ長。</param>
        public Utf8StringSpan(byte[]? array, int start, int length)
        {
            _source = new ReadOnlySpan<byte>(array, start, length);
        }

        /// <summary>
        /// Returns a read-only span of bytes representing this UTF-8 string.<br/>
        /// この UTF-8 文字列を表す読み取り専用バイトスパンを返します。
        /// </summary>
        /// <returns>A <see cref="ReadOnlySpan{T}" /> containing the UTF-8 encoded bytes. <br/>
        /// UTF-8 エンコードされたバイトを含む <see cref="ReadOnlySpan{T}" />。</returns>
        public ReadOnlySpan<byte> AsSpan() => _source;

        /// <summary>
        /// Gets the byte at the specified index.<br/>
        /// 指定したインデックスのバイトを取得します。
        /// </summary>
        /// <param name="index">The zero-based index of the byte to get. <br/>
        /// 取得するバイトの 0 始まりインデックス。</param>
        /// <returns>The byte at the specified index. <br/>
        /// 指定したインデックスのバイト。</returns>
        public ref readonly byte this[int index] => ref _source[index];
        /// <summary>
        /// Gets an empty <see cref="Utf8StringSpan" /> instance.<br/>
        /// 空の <see cref="Utf8StringSpan" /> インスタンスを取得します。
        /// </summary>
        public static Utf8StringSpan Empty { get => default; }
        /// <summary>
        /// Gets the length of the UTF-8 string in bytes.<br/>
        /// バイト単位の UTF-8 文字列の長さを取得します。
        /// </summary>
        public int Length => _source.Length;
        /// <summary>
        /// Gets a value indicating whether this instance is empty.<br/>
        /// このインスタンスが空かどうかを示す値を取得します。
        /// </summary>
        public bool IsEmpty => _source.IsEmpty;

        /// <summary>
        /// Gets a reference to the underlying byte that can be pinned for unsafe operations.<br/>
        ///  unsafe 操作のためにピン留めできる基底バイトへの参照を取得します。
        /// </summary>
        /// <returns>A reference to a byte that can be pinned. <br/>
        /// ピン留めできるバイトへの参照。</returns>
        public ref readonly byte GetPinnableReference() => ref _source.GetPinnableReference();
        /// <summary>
        /// Creates a new byte array containing a copy of this UTF-8 string data.<br/>
        /// この UTF-8 文字列データの複製を含む新しいバイト配列を作成します。
        /// </summary>
        /// <returns>A new byte array containing a copy of the UTF-8 data. <br/>
        /// UTF-8 データの複製を含む新しいバイト配列。</returns>
        public byte[] ToArray() => _source.ToArray();
        /// <summary>
        /// Creates a new list containing a copy of this UTF-8 string data.<br/>
        /// この UTF-8 文字列データの複製を含む新しいリストを作成します。
        /// </summary>
        /// <returns>A new list containing a copy of the UTF-8 data. <br/>
        /// UTF-8 データの複製を含む新しいリスト。</returns>
        public List<byte> ToList() => [.. _source];
        /// <summary>
        /// Converts this instance to a <see cref="Utf8StringMemory" />.<br/>
        /// このインスタンスを <see cref="Utf8StringMemory" /> に変換します。
        /// </summary>
        /// <returns>A new <see cref="Utf8StringMemory" /> instance. <br/>
        /// 新しい <see cref="Utf8StringMemory" /> インスタンス。</returns>
        public Utf8StringMemory ToMemory() => new Utf8StringMemory(_source.ToArray());
        /// <summary>
        /// Converts this instance to a <see cref="Utf8StringMemory" /> representation.<br/>
        /// このインスタンスを <see cref="Utf8StringMemory" /> 表現に変換します。
        /// </summary>
        /// <returns>A new <see cref="Utf8StringMemory" /> instance. <br/>
        /// 新しい <see cref="Utf8StringMemory" /> インスタンス。</returns>
        public Utf8StringMemory ToStringMemory() => new Utf8StringMemory(_source.ToArray());
        /// <summary>
        /// Creates a new <see cref="Utf8StringSpan" /> from the start index to the end.<br/>
        /// 開始インデックスから末尾まで新しい <see cref="Utf8StringSpan" /> を作成します。
        /// </summary>
        /// <param name="start">The starting index for the new span. <br/>
        /// 新しいスパンの開始インデックス。</param>
        /// <returns>A new <see cref="Utf8StringSpan" /> containing the sliced data. <br/>
        /// スライスされたデータを含む新しい <see cref="Utf8StringSpan" />。</returns>
        public Utf8StringSpan Slice(int start) => new Utf8StringSpan(_source.Slice(start));
        /// <summary>
        /// Creates a new <see cref="Utf8StringSpan" /> with the specified start and length.<br/>
        /// 指定した開始位置と長さで新しい <see cref="Utf8StringSpan" /> を作成します。
        /// </summary>
        /// <param name="start">The starting index for the new span. <br/>
        /// 新しいスパンの開始インデックス。</param>
        /// <param name="length">The length of the new span. <br/>
        /// 新しいスパンの長さ。</param>
        /// <returns>A new <see cref="Utf8StringSpan" /> containing the sliced data. <br/>
        /// スライスされたデータを含む新しい <see cref="Utf8StringSpan" />。</returns>
        public Utf8StringSpan Slice(int start, int length) => new Utf8StringSpan(_source.Slice(start, length));
        /// <summary>
        /// Determines whether the UTF-8 data in this instance is valid.<br/>
        /// このインスタンスの UTF-8 データが有効かどうかを判定します。
        /// </summary>
        /// <returns><see langword="true" /> if the data is valid UTF-8; otherwise, <see langword="false" />. <br/>
        /// データが有効な UTF-8 の場合は <see langword="true" />。それ以外は <see langword="false" />。</returns>
        public bool IsUtf8Valid() => System.Text.Unicode.Utf8.IsValid(_source);
        /// <summary>
        /// Copies the UTF-8 data to the specified destination span.<br/>
        /// UTF-8 データを指定した宛先スパンにコピーします。
        /// </summary>
        /// <param name="destination">The destination span to copy the data to. <br/>
        /// データをコピーする宛先スパン。</param>
        public void CopyTo(Span<byte> destination) => _source.CopyTo(destination);
        /// <summary>
        /// Copies the UTF-8 data to the specified destination span.<br/>
        /// UTF-8 データを指定した宛先スパンにコピーします。
        /// </summary>
        /// <param name="destination">The destination span to copy the data to. <br/>
        /// データをコピーする宛先スパン。</param>
        public bool TryCopyTo(Span<byte> destination) => _source.TryCopyTo(destination);
        /// <summary>
        /// Converts a <see cref="ReadOnlySpan{T}" /> of bytes to a <see cref="Utf8StringSpan" />.
        /// バイトの <see cref="ReadOnlySpan{T}" /> を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="span">The byte span to convert. <br/>
        /// 変換するバイトスパン。</param>
        public static implicit operator Utf8StringSpan(ReadOnlySpan<byte> span) => new Utf8StringSpan(span);
        /// <summary>
        /// Converts a <see cref="Span{T}" /> of bytes to a <see cref="Utf8StringSpan" />.<br/>
        /// バイトの <see cref="Span{T}" /> を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="span">The byte span to convert. <br/>
        /// 変換するバイトスパン。</param>
        public static implicit operator Utf8StringSpan(Span<byte> span) => new Utf8StringSpan(span);
        /// <summary>
        /// Converts a <see cref="ReadOnlyMemory{T}" /> of bytes to a <see cref="Utf8StringSpan" />.<br/>
        /// バイトの <see cref="ReadOnlyMemory{T}" /> を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="memory">The byte memory to convert. <br/>
        /// 変換するバイトメモリ。</param>
        public static implicit operator Utf8StringSpan(ReadOnlyMemory<byte> memory) => new Utf8StringSpan(memory);
        /// <summary>
        /// Converts a <see cref="Memory{T}" /> of bytes to a <see cref="Utf8StringSpan" />.<br/>
        /// バイトの <see cref="Memory{T}" /> を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="memory">The byte memory to convert. <br/>
        /// 変換するバイトメモリ。</param>
        public static implicit operator Utf8StringSpan(Memory<byte> memory) => new Utf8StringSpan(memory);
        /// <summary>
        /// Converts a byte array to a <see cref="Utf8StringSpan" />.<br/>
        /// バイト配列を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="array">The byte array to convert. <br/>
        /// 変換するバイト配列。</param>
        public static implicit operator Utf8StringSpan(byte[] array) => new Utf8StringSpan(array);
        /// <summary>
        /// Converts a <see cref="Utf8StringMemory" /> to a <see cref="Utf8StringSpan" />.<br/>
        /// <see cref="Utf8StringMemory" /> を <see cref="Utf8StringSpan" /> に変換します。
        /// </summary>
        /// <param name="memory">The UTF-8 memory to convert. <br/>
        /// 変換する UTF-8 メモリ。</param>
        public static implicit operator Utf8StringSpan(Utf8StringMemory memory) => new Utf8StringSpan(memory);
        /// <summary>
        /// Converts a <see cref="Utf8StringSpan" /> to a <see cref="ReadOnlySpan{T}" /> of bytes.<br/>
        /// <see cref="Utf8StringSpan" /> をバイトの <see cref="ReadOnlySpan{T}" /> に変換します。
        /// </summary>
        /// <param name="utf8str">The UTF-8 string span to convert. <br/>
        /// 変換する UTF-8 文字列スパン。</param>
        public static implicit operator ReadOnlySpan<byte>(Utf8StringSpan utf8str) => utf8str._source;

        /// <summary>
        /// Returns the hash code for this instance.<br/>
        /// このインスタンスのハッシュコードを返します。
        /// </summary>
        /// <returns>A 32-bit signed integer hash code. <br/>
        /// 32 ビット符号付き整数ハッシュコード。</returns>
        public override int GetHashCode()
        {
            Fnv1aHash hash = new();
            hash.AddBytes(_source);
            return hash.ToHashCode();
        }

        /// <summary>
        /// Converts this UTF-8 byte span to a .NET <see cref="string" />.<br/>
        /// この UTF-8 バイトスパンを .NET <see cref="string" /> に変換します。
        /// </summary>
        /// <returns>A <see cref="string" /> representation of the UTF-8 data. <br/>
        /// UTF-8 データの <see cref="string" /> 表現。</returns>
        public override string ToString() => Encoding.UTF8.GetString(_source);
        /// <summary>
        /// Converts this UTF-8 byte span to a .NET <see cref="string" /> with format support.<br/>
        /// フォーマットサポート付きでこの UTF-8 バイトスパンを .NET <see cref="string" /> に変換します。
        /// </summary>
        /// <param name="format">The format string. Currently ignored. <br/>
        /// フォーマット文字列。現在は無視されます。</param>
        /// <param name="formatProvider">The format provider. Currently ignored. <br/>
        /// フォーマットプロバイダー。現在は無視されます。</param>
        /// <returns>A <see cref="string" /> representation of the UTF-8 data. <br/>
        /// UTF-8 データの <see cref="string" /> 表現。</returns>
        public string ToString(string? format, IFormatProvider? formatProvider) => ToString();

    }
}

