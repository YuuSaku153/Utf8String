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
    public readonly partial struct Utf8StringMemory
    {
        /// <summary>
        /// Returns an enumerator that iterates through the bytes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> のバイトを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the bytes.<br/>
        /// バイトを反復処理するために使用できる列挙子。</returns>
        public Enumerator GetEnumerator() => new(this);
        /// <summary>
        /// Returns a character enumerator that iterates through the characters in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> の文字を反復処理する文字列挙子を返します。
        /// </summary>
        /// <returns>A character enumerator that can be used to iterate through the characters.<br/>
        /// 文字を反復処理するために使用できる文字列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public CharEnumerator EnumerateChars(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);
        /// <summary>
        /// Returns a rune enumerator that iterates through the runes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> の Rune を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A rune enumerator that can be used to iterate through the runes.<br/>
        /// Rune を反復処理するために使用できる列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public RuneEnumerator EnumerateRunes(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);
        /// <summary>
        /// Returns an enumerator that iterates through the bytes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> のバイトを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the bytes.<br/>
        /// バイトを反復処理するために使用できる列挙子。</returns>
        IEnumerator IEnumerable.GetEnumerator() => new Enumerator(this);
        /// <summary>
        /// Returns an enumerator that iterates through the bytes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> のバイトを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the bytes.<br/>
        /// バイトを反復処理するために使用できる列挙子。</returns>
        IEnumerator<byte> IEnumerable<byte>.GetEnumerator() => new Enumerator(this);
        /// <summary>
        /// Returns an enumerator that iterates through the characters in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> の文字を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the characters.<br/>
        /// 文字を反復処理するために使用できる列挙子。</returns>
        IEnumerator<char> IEnumerable<char>.GetEnumerator() => new CharEnumerator(_source);
        /// <summary>
        /// Returns an enumerator that iterates through the runes in the <see cref="Utf8StringMemory"/>.<br/>
        /// <see cref="Utf8StringMemory"/> の Rune を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate through the runes.<br/>
        /// Rune を反復処理するために使用できる列挙子。</returns>
        IEnumerator<Rune> IEnumerable<Rune>.GetEnumerator() => new RuneEnumerator(_source);

        /// <summary>
        /// Enumerates the bytes of a Utf8StringMemory.
        /// Utf8StringMemory のバイトを列挙します。
        /// </summary>
        public struct Enumerator : IEnumerator, IEnumerator<byte>, IEnumerable, IEnumerable<byte>
        {
            private readonly Utf8StringMemory _source;
            private int _currentIndex = -1;

            /// <summary>
            /// Gets the byte in the current position of the enumeration.
            /// 列挙の現在の位置にあるバイトを取得します。
            /// </summary>
            public byte Current { get; private set; }

            /// <summary>
            /// Initializes a new instance of the <see cref="Enumerator"/> structure.
            /// <see cref="Enumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The Utf8StringMemory to enumerate. <br/>
            /// 列挙する Utf8StringMemory。</param>
            internal Enumerator(in Utf8StringMemory source)
            {
                _source = source;
            }

            object IEnumerator.Current => Current;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next element of the enumeration.
            /// 列挙の次の要素に進みます。<br/>
            /// </summary>
            /// <returns><c>true</c> if the enumerator was successfully advanced to the next element; <c>false</c> if the enumerator has passed the end of the collection.<br/>
            /// Enumerater が正常に次の要素に進んだ場合は <c>true</c>、列挙子のコレクションの末尾を過ぎた場合は <c>false</c>。</returns>
            public bool MoveNext()
            {
                _currentIndex++;
                if (_currentIndex < _source.Length)
                {
                    Current = _source.Span[_currentIndex];
                    return true;
                }
                return false;
            }

            /// <summary>
            /// Resets the enumerator to its initial position.
            /// 列挙子を初期位置にリセットします。
            /// </summary>
            public void Reset()
            {
                _currentIndex = -1;
            }

            /// <summary>
            /// Returns an enumerator that iterates.<br/>
            /// 反復処理する列挙子を返します。
            /// </summary>
            /// <returns>An enumerator that can be used to iterate.<br/>
            /// 反復処理するために使用できる列挙子。</returns>
            public IEnumerator GetEnumerator()
            {
                return new Enumerator(_source);
            }

            IEnumerator<byte> IEnumerable<byte>.GetEnumerator()
            {
                return new Enumerator(_source);
            }
        }

        /// <summary>
        /// An enumerator that iterates over the UTF-8 encoded bytes as Unicode code points (Rune).
        /// UTF-8 エンコードされたバイトをユニコードコードポイント（Rune）として反復処理する列挙子。
        /// </summary>
        public struct RuneEnumerator : IEnumerator, IEnumerator<Rune>, IEnumerable, IEnumerable<Rune>
        {
            /// <summary>
            /// The starting point of the byte sequence.
            /// バイトシーケンスの開始点。
            /// </summary>
            private ReadOnlyMemory<byte> _staarPoint;
            /// <summary>
            /// The remaining bytes to process.
            /// 処理待ちの残りのバイト。
            /// </summary>
            private ReadOnlyMemory<byte> _remaining;
            /// <summary>
            /// The current Rune being processed.
            /// 現在処理中の Rune。
            /// </summary>
            private Rune _current;
            /// <summary>
            /// Indicates whether invalid UTF-8 sequences should be replaced with the replacement character.
            /// 無効な UTF-8 シーケンスを置換文字で置換するかどうかを示します。
            /// </summary>
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the <see cref="RuneEnumerator"/> structure.
            /// <see cref="RuneEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The byte sequence to enumerate. <br/>
            /// 列挙するバイトシーケンス。</param>
            /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
            /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
            internal RuneEnumerator(in ReadOnlyMemory<byte> source, bool replaceInvalidSequences = true)
            {
                _staarPoint = source;
                _remaining = source;
                _current = default;
                _replaceInvalidSequences = replaceInvalidSequences;
            }

            /// <summary>
            /// Gets the Rune in the current position of the enumeration.
            /// 列挙の現在の位置にある Rune を取得します。
            /// </summary>
            public Rune Current => _current;

            object IEnumerator.Current => Current;

            /// <summary>
            /// Returns an enumerator that iterates.<br/>
            /// 反復処理する列挙子を返します。
            /// </summary>
            /// <returns>An enumerator that can be used to iterate through the bytes.<br/>
            /// バイトを反復処理するために使用できる列挙子。</returns>
            public RuneEnumerator GetEnumerator() => this;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next Rune in the UTF-8 byte sequence.
            /// UTF-8 バイトシーケンスの次の Rune にenumerator を進めます。<br/>
            /// </summary>
            /// <returns><c>true</c> if the enumerator was successfully advanced to the next Rune; <c>false</c> if the enumerator has passed the end of the collection.<br/>
            /// enumerator が正常に次の Rune に進んだ場合は <c>true</c>、列挙子がコレクションの末尾を過ぎた場合は <c>false</c>。</returns>
            /// <exception cref="System.Text.EncoderFallbackException">The character code is invalid and <c>replaceInvalidSequences</c> is <c>false</c>.<br/>
            /// 文字コードが無効で、<c>replaceInvalidSequences</c> が <c>false</c> の場合。</exception>
            public bool MoveNext()
            {
                if (_remaining.IsEmpty)
                {
                    _current = default;
                    return false;
                }

                var status = Rune.DecodeFromUtf8(_remaining.Span, out _current, out int bytesConsumed);

                if (status == System.Buffers.OperationStatus.Done)
                {
                    _remaining = _remaining.Slice(bytesConsumed);
                    return true;
                }

                if (_replaceInvalidSequences)
                {
                    _current = Rune.ReplacementChar;
                    _remaining = _remaining.Slice(Math.Max(1, bytesConsumed));
                    return true;
                }

                throw new EncoderFallbackException("character code is invalid.");
            }

            /// <summary>
            /// Resets the enumerator to its initial position.
            /// 列挙子を初期位置にリセットします。
            /// </summary>
            public void Reset()
            {
                _remaining = _staarPoint;
                _current = default;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return new RuneEnumerator(_staarPoint, _replaceInvalidSequences);
            }

            IEnumerator<Rune> IEnumerable<Rune>.GetEnumerator()
            {
                return new RuneEnumerator(_staarPoint, _replaceInvalidSequences);
            }
        }

        /// <summary>
        /// Enumerates the characters in a UTF-8 encoded byte sequence.
        /// UTF-8 エンコードされたバイトシーケンス内の文字を列挙します。
        /// </summary>
        public struct CharEnumerator : IEnumerator, IEnumerator<char>, IEnumerable, IEnumerable<char>
        {
            /// <summary>
            /// The starting point of the byte sequence.
            /// バイトシーケンスの開始点。
            /// </summary>
            private ReadOnlyMemory<byte> _staarPoint;
            /// <summary>
            /// The remaining bytes to process.
            /// 処理待ちの残りのバイト。
            /// </summary>
            private ReadOnlyMemory<byte> _remaining;
            /// <summary>
            /// The current character being processed.
            /// 現在処理中の文字。
            /// </summary>
            private char _current;
            /// <summary>
            /// The next character to be returned on the subsequent MoveNext call.
            /// 後続の MoveNext 呼び出しで返される次の文字。
            /// </summary>
            private char _next;
            /// <summary>
            /// Indicates whether invalid UTF-8 sequences should be replaced with the replacement character.
            /// 無効な UTF-8 シーケンスを置換文字で置換するかどうかを示します。
            /// </summary>
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the <see cref="CharEnumerator"/> structure.
            /// <see cref="CharEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The byte sequence to enumerate. <br/>
            /// 列挙するバイトシーケンス。</param>
            /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
            /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
            internal CharEnumerator(in ReadOnlyMemory<byte> source, bool replaceInvalidSequences = true)
            {
                _staarPoint = source;
                _remaining = source;
                _current = default;
                _next = default;
                _replaceInvalidSequences = replaceInvalidSequences;
            }

            /// <summary>
            /// Gets the character in the current position of the enumeration.
            /// 列挙の現在の位置にある文字を取得します。
            /// </summary>
            public char Current => _current;

            object IEnumerator.Current => Current;

            /// <summary>
            /// Returns an enumerator that iterates.<br/>
            /// 反復処理する列挙子を返します。
            /// </summary>
            /// <returns>An enumerator that can be used to iterate.<br/>
            /// 反復処理するために使用できる列挙子。</returns>
            public CharEnumerator GetEnumerator() => this;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next character in the UTF-8 byte sequence.
            /// UTF-8 バイトシーケンスの次の文字に enumerator を進めます。<br/>
            /// </summary>
            /// <returns><c>true</c> if the enumerator was successfully advanced to the next character; <c>false</c> if the enumerator has passed the end of the collection.<br/>
            /// enumerator が正常に次の文字に進んだ場合は <c>true</c>、列挙子がコレクションの末尾を過ぎた場合は <c>false</c>。</returns>
            /// <exception cref="EncoderFallbackException">The character code is invalid and <c>replaceInvalidSequences</c> is <c>false</c>.<br/>
            /// 文字コードが無効で、<c>replaceInvalidSequences</c> が <c>false</c> の場合。</exception>
            public bool MoveNext()
            {
                if (_next != default)
                {
                    _current = _next;
                    _next = default;
                    return true;
                }

                if (_remaining.IsEmpty)
                {
                    _current = default;
                    return false;
                }
                
                var chars = (stackalloc char[2]);
                var status = System.Text.Unicode.Utf8.ToUtf16(_remaining.Span.Slice(0, Math.Min(_remaining.Length, 4)),
                        chars, out int bytesRead, out int charsWritten, _replaceInvalidSequences, isFinalBlock: false);

                if ((status != OperationStatus.InvalidData) && (bytesRead > 0) && (charsWritten > 0))
                {
                    if (charsWritten >= 2)
                    {
                        _current = chars[0];
                        _next = chars[1];
                    }
                    else
                    {
                        _current = chars[0];
                        _next = default;
                    }
                    _remaining = _remaining.Slice(bytesRead);
                    return true;
                }

                throw new EncoderFallbackException("character code is invalid.");
            }

            /// <summary>
            /// Resets the enumerator to its initial position.
            /// 列挙子を初期位置にリセットします。
            /// </summary>
            public void Reset()
            {
                _remaining = _staarPoint;
                _current = default;
                _next = default;
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return new CharEnumerator(_staarPoint, _replaceInvalidSequences);
            }

            IEnumerator<char> IEnumerable<char>.GetEnumerator()
            {
                return new CharEnumerator(_staarPoint, _replaceInvalidSequences);
            }
        }

    }
}
