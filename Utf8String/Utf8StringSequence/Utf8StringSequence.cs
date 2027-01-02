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
    /// Represents a UTF-8 encoded string sequence that can span multiple memory segments.<br/>
    /// UTF-8 エンコードされた文字列シーケンスを表します。複数のメモリセグメントにまたがる可能性があります。
    /// </summary>
    [DebuggerDisplay("{ToString()}")]
    public readonly partial struct Utf8StringSequence :
        IEnumerable, IEnumerable<byte>, IEnumerable<char>, IEnumerable<Rune>,
        IComparable<Utf8StringSequence>, IComparable<Utf8StringMemory>, IComparable<Utf8StringSpan>, IComparable,
        IEquatable<Utf8StringSequence>, IEquatable<Utf8StringMemory>, IEquatable<Utf8StringSpan>,
        ISpanFormattable, IUtf8SpanFormattable
    {
        internal readonly ReadOnlySequence<byte> _source;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a <see cref="ReadOnlySequence{T}"/>.<br/>
        /// <see cref="ReadOnlySequence{T}"/> から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="sequence">The source sequence to wrap.<br/>
        /// ラップするソースシーケンス。</param>
        public Utf8StringSequence(in ReadOnlySequence<byte> sequence)
        {
            _source = sequence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The source memory to wrap.<br/>
        /// ラップするソースメモリ。</param>
        public Utf8StringSequence(Utf8StringMemory memory)
        {
            _source = new ReadOnlySequence<byte>(memory);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a <see cref="ReadOnlyMemory{T}"/>.<br/>
        /// <see cref="ReadOnlyMemory{T}"/> から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The source memory to wrap.<br/>ラップするソースメモリ。</param>
        public Utf8StringSequence(ReadOnlyMemory<byte> memory)
        {
            _source = new ReadOnlySequence<byte>(memory);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a <see cref="Memory{T}"/>.<br/>
        /// <see cref="Memory{T}"/> から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="memory">The source memory to wrap.<br/>ラップするソースメモリ。</param>
        public Utf8StringSequence(Memory<byte> memory)
        {
            _source = new ReadOnlySequence<byte>(memory);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a byte array.<br/>
        /// バイト配列から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="array">The source a byte array to wrap.<br/>ラップするソースバイト配列。</param>
        public Utf8StringSequence(byte[] array)
        {
            _source = new ReadOnlySequence<byte>(new ReadOnlyMemory<byte>(array));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from a byte array with specified start and length.<br/>
        /// 指定された開始位置と長さを持つバイト配列から新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="array">The source array.<br/>ソース配列。</param>
        /// <param name="start">The starting index in the array.<br/>配列内の開始インデックス。</param>
        /// <param name="length">The length of the sequence.<br/>シーケンスの長さ。</param>
        public Utf8StringSequence(byte[] array, int start, int length)
        {
            _source = new ReadOnlySequence<byte>(array, start, length);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSequence"/> struct from segments with specified start and end positions.<br/>
        /// 指定された開始および終了位置を持つセグメントから新しい <see cref="Utf8StringSequence"/> インスタンスを初期化します。
        /// </summary>
        /// <param name="startSegment">The start segment.<br/>開始セグメント。</param>
        /// <param name="startIndex">The start index in the start segment.<br/>
        /// 開始セグメント内の開始インデックス。</param>
        /// <param name="endSegment">The end segment.<br/>
        /// 終了セグメント。</param>
        /// <param name="endIndex">The position to the end of the sequence inside endSegment.<br/>
        /// endSegment内のシーケンスの末尾に至る位置。</param>
        public Utf8StringSequence(Utf8StringSequenceSegment startSegment, int startIndex, Utf8StringSequenceSegment endSegment, int endIndex)
        {
            _source = new ReadOnlySequence<byte>(startSegment, startIndex, endSegment, endIndex);
        }

        /// <summary>
        /// Gets an empty <see cref="Utf8StringSequence"/>.<br/>
        /// 空の <see cref="Utf8StringSequence"/> を取得します。
        /// </summary>
        public static Utf8StringSequence Empty { get => default; }

        /// <summary>
        /// Gets the length of the sequence in bytes.<br/>
        /// シーケンスのバイト長を取得します。
        /// </summary>
        public long Length => _source.Length;

        /// <summary>
        /// Gets a value indicating whether the sequence is empty.<br/>
        /// シーケンスが空かどうかを示す値を取得します。
        /// </summary>
        public bool IsEmpty => _source.IsEmpty;

        /// <summary>
        /// Gets a value indicating whether the sequence consists of a single segment.<br/>
        /// シーケンスが単一のセグメントで構成されているかどうかを示す値を取得します。
        /// </summary>
        public bool IsSingleSegment => _source.IsSingleSegment;

        /// <summary>
        /// Gets the start position of the sequence.<br/>
        /// シーケンスの開始位置を取得します。
        /// </summary>
        public SequencePosition Start { get => _source.Start; }

        /// <summary>
        /// Gets the end position of the sequence.<br/>
        /// シーケンスの終了位置を取得します。
        /// </summary>
        public SequencePosition End { get => _source.End; }

        /// <summary>
        /// Gets the first span of the sequence.<br/>
        /// シーケンスの最初のスパンを取得します。
        /// </summary>
        public Utf8StringSpan FirstSpan { get => _source.FirstSpan; }

        /// <summary>
        /// Gets the first memory of the sequence.<br/>
        /// シーケンスの最初のメモリを取得します。
        /// </summary>
        public Utf8StringMemory First { get => _source.First; }

        /// <summary>
        /// Copies the entire sequence to a destination span.<br/>
        /// シーケンス全体を宛先スパンにコピーします。
        /// </summary>
        /// <param name="destination">The destination span to copy to.<br/>コピー先のスパン。</param>
        /// <exception cref="ArgumentOutOfRangeException">The destination is too small.</exception>
        /// <exception cref="ArgumentException">The destination is too small.</exception>
        public void CopyTo(Span<byte> destination) => _source.CopyTo(destination);

        /// <summary>
        /// Converts the sequence to a byte array.<br/>
        /// シーケンスをバイト配列に変換します。
        /// </summary>
        /// <returns>A byte array containing the sequence data.<br/>シーケンスデータを含むバイト配列。</returns>
        public byte[] ToArray() => _source.ToArray();

        /// <summary>
        /// Converts the sequence to a <see cref="Utf8StringMemory"/>.<br/>
        /// シーケンスを <see cref="Utf8StringMemory"/> に変換します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringMemory"/> containing the sequence data.<br/>シーケンスデータを含む <see cref="Utf8StringMemory"/>。</returns>
        public Utf8StringMemory ToMemory() => _source.ToArray();

        /// <summary>
        /// Returns the underlying <see cref="ReadOnlySequence{T}"/>.<br/>
        /// 基盤となる <see cref="ReadOnlySequence{T}"/> を返します。
        /// </summary>
        /// <returns>The underlying sequence.<br/>基盤となるシーケンス。</returns>
        public ReadOnlySequence<byte> AsSequence() => _source;

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start position of the subsequence.<br/>
        /// 部分シーケンスの開始位置。</param>
        /// <param name="end">The end position of the subsequence.<br/>
        /// 部分シーケンスの終了位置。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(SequencePosition start, SequencePosition end) => _source.Slice(start, end);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start offset of the subsequence.<br/>
        /// 部分シーケンスの開始オフセット。</param>
        /// <param name="end">The end position of the subsequence.<br/>
        /// 部分シーケンスの終了位置。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(long start, SequencePosition end) => _source.Slice(start, end);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start position of the subsequence.<br/>
        /// 部分シーケンスの開始位置。</param>
        /// <param name="length">The length of the subsequence.<br/>
        /// 部分シーケンスの長さ。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(SequencePosition start, int length) => _source.Slice(start, length);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence from the start position to the end.<br/>
        /// 開始位置から終了位置までの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start position of the subsequence.<br/>
        /// 部分シーケンスの開始位置。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(SequencePosition start) => _source.Slice(start);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start offset of the subsequence.<br/>
        /// 部分シーケンスの開始オフセット。</param>
        /// <param name="length">The length of the subsequence.<br/>
        /// 部分シーケンスの長さ。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(long start, long length) => _source.Slice(start, length);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence from the start offset to the end.<br/>
        /// 開始オフセットから終了位置までの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start offset of the subsequence.<br/>
        /// 部分シーケンスの開始オフセット。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(long start) => _source.Slice(start);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start index of the subsequence.<br/>
        /// 部分シーケンスの開始インデックス。</param>
        /// <param name="end">The end position of the subsequence.<br/>
        /// 部分シーケンスの終了位置。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(int start, SequencePosition end) => _source.Slice(start, end);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start index of the subsequence.<br/>
        /// 部分シーケンスの開始インデックス。</param>
        /// <param name="length">The length of the subsequence.<br/>
        /// 部分シーケンスの長さ。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(int start, int length) => _source.Slice(start, length);

        /// <summary>
        /// Returns a new <see cref="Utf8StringSequence"/> that represents a subsequence of the current sequence.<br/>
        /// 現在のシーケンスの部分シーケンスを表す新しい <see cref="Utf8StringSequence"/> を返します。
        /// </summary>
        /// <param name="start">The start position of the subsequence.<br/>
        /// 部分シーケンスの開始位置。</param>
        /// <param name="length">The length of the subsequence.<br/>
        /// 部分シーケンスの長さ。</param>
        /// <returns>A new sequence representing the specified range.<br/>
        /// 指定された範囲を表す新しいシーケンス。</returns>
        public Utf8StringSequence Slice(SequencePosition start, long length) => _source.Slice(start, length);

        /// <summary>
        /// Attempts to retrieve the next memory block from the sequence.<br/>
        /// シーケンスから次のメモリブロックを取得しようとします。
        /// </summary>
        /// <param name="position">The current position, updated after retrieval.<br/>
        /// 現在の位置。取得後に更新されます。</param>
        /// <param name="memory">When this method returns, contains the retrieved memory block.<br/>
        /// このメソッドが返されると、取得されたメモリブロックを含みます。</param>
        /// <param name="advance">If true, advances the position automatically.<br/>
        /// true の場合、位置が自動的に進められます。</param>
        /// <returns>true if a memory block was retrieved; otherwise, false.<br/>
        /// メモリブロックが取得された場合は true。それ以外は false。</returns>
        public bool TryGet(ref SequencePosition position, out Utf8StringMemory memory, bool advance = true)
        {
            SequencePosition original = position;

            if (!_source.TryGet(ref position, out var outmemory))
            {
                memory = outmemory;
                position = original;
                return false;
            }

            memory = outmemory;

            if (!advance)
            {
                position = original;
            }

            return true;
        }

        /// <summary>
        /// Gets the byte offset from the start of the sequence to the specified position.<br/>
        /// シーケンスの先頭から指定された位置までのバイトオフセットを取得します。
        /// </summary>
        /// <param name="position">The position to calculate the offset for.<br/>
        /// オフセットを計算する位置。</param>
        /// <returns>The byte offset from the start of the sequence.<br/>
        /// シーケンスの先頭からのバイトオフセット。</returns>
        public long GetOffset(SequencePosition position) => _source.GetOffset(position);

        /// <summary>
        /// Gets a position in the sequence at the specified offset from an origin.<br/>
        /// 原点からの指定されたオフセットのシーケンス内の位置を取得します。
        /// </summary>
        /// <param name="offset">The offset from the origin.<br/>
        /// 原点からのオフセット。</param>
        /// <param name="origin">The origin position.<br/>
        /// 原点位置。</param>
        /// <returns>The position at the specified offset.<br/>
        /// 指定されたオフセットの位置。</returns>
        public SequencePosition GetPosition(long offset, SequencePosition origin) => _source.GetPosition(offset, origin);

        /// <summary>
        /// Gets a position in the sequence at the specified offset from the start.<br/>
        /// シーケンスの先頭からの指定されたオフセットの位置を取得します。
        /// </summary>
        /// <param name="offset">The offset from the start.<br/>
        /// 先頭からのオフセット。</param>
        /// <returns>The position at the specified offset.<br/>
        /// 指定されたオフセットの位置。</returns>
        public SequencePosition GetPosition(long offset) => _source.GetPosition(offset);

        /// <summary>
        /// Performs an implicit conversion from <see cref="ReadOnlySequence{T}"/> to <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="ReadOnlySequence{T}"/> から <see cref="Utf8StringSequence"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="span">The sequence to convert.<br/>
        /// 変換するシーケンス。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> wrapping the specified sequence.<br/>
        /// 指定されたシーケンスをラップする <see cref="Utf8StringSequence"/>。</returns>
        public static implicit operator Utf8StringSequence(ReadOnlySequence<byte> span) => new Utf8StringSequence(span);

        /// <summary>
        /// Performs an implicit conversion from <see cref="ReadOnlyMemory{T}"/> to <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="ReadOnlyMemory{T}"/> から <see cref="Utf8StringSequence"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="memory">The memory to convert.<br/>
        /// 変換するメモリ。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> wrapping the specified memory.<br/>
        /// 指定されたメモリをラップする <see cref="Utf8StringSequence"/>。</returns>
        public static implicit operator Utf8StringSequence(ReadOnlyMemory<byte> memory) => new Utf8StringSequence(memory);

        /// <summary>
        /// Performs an implicit conversion from <see cref="Memory{T}"/> to <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="Memory{T}"/> から <see cref="Utf8StringSequence"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="memory">The memory to convert.<br/>
        /// 変換するメモリ。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> wrapping the specified memory.<br/>
        /// 指定されたメモリをラップする <see cref="Utf8StringSequence"/>。</returns>
        public static implicit operator Utf8StringSequence(Memory<byte> memory) => new Utf8StringSequence(memory);

        /// <summary>
        /// Performs an implicit conversion from a byte array to <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="Memory{T}"/> から <see cref="Utf8StringSequence"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="array">The byte array to convert.<br/>
        /// 変換するバイト配列。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> wrapping the specified the byte array.<br/>
        /// 指定されたバイト配列をラップする <see cref="Utf8StringSequence"/>。</returns>
        public static implicit operator Utf8StringSequence(byte[] array) => new Utf8StringSequence(array);

        /// <summary>
        /// Performs an implicit conversion from <see cref="Utf8StringMemory"/> to <see cref="Utf8StringSequence"/>.<br/>
        /// <see cref="Utf8StringMemory"/> から <see cref="Utf8StringSequence"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="memory">The memory to convert.<br/>
        /// 変換するメモリ。</param>
        /// <returns>A <see cref="Utf8StringSequence"/> wrapping the specified memory.<br/>
        /// 指定されたメモリをラップする <see cref="Utf8StringSequence"/>。</returns>
        public static implicit operator Utf8StringSequence(Utf8StringMemory memory) => new Utf8StringSequence(memory);

        /// <summary>
        /// Performs an implicit conversion from <see cref="Utf8StringSequence"/> to <see cref="ReadOnlySequence{T}"/>.<br/>
        /// <see cref="Utf8StringSequence"/> から <see cref="ReadOnlySequence{T}"/> への暗黙の型変換を実行します。
        /// </summary>
        /// <param name="utf8str">The sequence to convert.<br/>
        /// 変換するシーケンス。</param>
        /// <returns>The underlying <see cref="ReadOnlySequence{T}"/>.<br/>
        /// 基盤となる <see cref="ReadOnlySequence{T}"/>。</returns>
        public static implicit operator ReadOnlySequence<byte>(Utf8StringSequence utf8str) => utf8str._source;

        /// <summary>
        /// Returns the hash code for this instance.<br/>
        /// このインスタンスのハッシュコードを返します。
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.<br/>32 ビット符号付き整数のハッシュコード。</returns>
        public override int GetHashCode()
        {
            var hash = new Fnv1aHash();
            var reader = new SequenceReader<byte>(_source);
            while (!reader.End)
            {
                var segment = reader.UnreadSpan;
                hash.AddBytes(segment);
                reader.Advance(segment.Length);
            }
            return hash.ToHashCode();
        }

        /// <summary>
        /// Converts the underlying UTF-8 bytes to a string using the specified format and format provider.<br/>
        /// 指定した形式と形式プロバイダーを使用して、基盤となる UTF-8 バイトを文字列に変換します。
        /// </summary>
        /// <param name="format">Not used.</param>
        /// <param name="formatProvider">Not used.</param>
        /// <returns>A string representation of the UTF-8 data.<br/>
        /// UTF-8 データの文字列表現。</returns>
        public string ToString(string? format, IFormatProvider? formatProvider) => ToString();

        /// <summary>
        /// Returns a string representation of this sequence by decoding the UTF-8 bytes.<br/>
        /// UTF-8 バイトをデコードしてこのシーケンスの文字列表現を返します。
        /// </summary>
        /// <returns>A string containing the decoded UTF-8 characters.<br/>
        /// デコードされた UTF-8 文字を含む文字列。</returns>
        public override string ToString()
        {
            var position = 0;
            var length = checked((int)Length);
            var reader = new SequenceReader<byte>(this.Slice(0, length));
            using var buffer = new BytesAllocator(length, stackalloc byte[BytesAllocator.BytesStackAllocLength]);
            while (!reader.End)
            {
                var span = reader.UnreadSpan;
                span.CopyTo(buffer.Span.Slice(position));
                reader.Advance(span.Length);
                position += span.Length;
            }
            return Encoding.UTF8.GetString(buffer.Span);
        }

    }
}
