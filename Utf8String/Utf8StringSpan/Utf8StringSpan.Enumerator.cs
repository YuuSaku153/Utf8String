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
    public readonly ref partial struct Utf8StringSpan
    {
        /// <summary>
        /// Returns an enumerator that iterates through the bytes.<br/>
        /// バイトを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the bytes in this instance. <br/>
        /// このインスタンスのバイト用の列挙子。</returns>
        public Enumerator GetEnumerator() => new(this);

        /// <summary>
        /// Returns an enumerator that iterates through the characters.<br/>
        /// 文字を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A character enumerator for this instance. <br/>
        /// このインスタンス用の文字列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public CharEnumerator EnumerateChars(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);

        /// <summary>
        /// Returns an enumerator that iterates through the runes.<br/>
        /// 文字 (Rune) を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A rune enumerator for this instance. <br/>
        /// このインスタンス用の文字 (Rune) 列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public RuneEnumerator EnumerateRunes(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);

        /// <summary>
        /// Enumerates the bytes of a Utf8StringSpan.
        /// Utf8StringSpan のバイトを列挙します。
        /// </summary>
        public ref struct Enumerator : IEnumerator, IEnumerator<byte>
        {
            private readonly Utf8StringSpan _source;
            private int _currentIndex = -1;
            /// <summary>
            /// Gets the current byte value.
            /// 現在のバイト値を取得します。
            /// </summary>
            public byte Current { get; private set; }

            /// <summary>
            /// Initializes a new instance of the Enumerator struct.
            /// Enumerator 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The Utf8StringSpan to enumerate.<br/>
            /// 列挙する Utf8StringSpan。</param>
            internal Enumerator(Utf8StringSpan source)
            {
                _source = source;
            }

            object IEnumerator.Current => Current;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next byte of the sequence.
            /// シーケンスの次のバイトに進みます。
            /// </summary>
            /// <returns><see langword="true"/> if the byte was advanced successfully; <br/>
            /// otherwise, <see langword="false"/> when the end of the sequence has been reached.<br/>
            /// バイトの進捗に成功した場合は <see langword="true"/>。<br/>
            /// シーケンスの末尾に達した場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                _currentIndex++;
                if (_currentIndex < _source.Length)
                {
                    Current = _source[_currentIndex];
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
        }

        /// <summary>
        /// An enumerator that iterates over the UTF-8 encoded bytes as Unicode code points (Rune).
        /// UTF-8 エンコードされたバイトをユニコードコードポイント（Rune）として反復処理する列挙子。
        /// </summary>
        public ref struct RuneEnumerator : IEnumerator, IEnumerator<Rune>
        {
            private ReadOnlySpan<byte> _staarPoint;
            private ReadOnlySpan<byte> _remaining;
            private Rune _current;
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the RuneEnumerator struct.
            /// RuneEnumerator 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The ReadOnlySpan&lt;byte&gt; to enumerate.<br/>
            /// 列挙する ReadOnlySpan&lt;byte&gt;。</param>
            /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
            /// 無効な UTF-8 シーケンスを置換文字に置き換える場合は <c>true</c>、例外をスローする場合は <c>false</c>。</param>
            internal RuneEnumerator(ReadOnlySpan<byte> source, bool replaceInvalidSequences = true)
            {
                _staarPoint = source;
                _remaining = source;
                _current = default;
                _replaceInvalidSequences = replaceInvalidSequences;
            }

            /// <summary>
            /// Gets the current Rune value.
            /// 現在の Rune 値を取得します。
            /// </summary>
            public Rune Current => _current;

            /// <summary>
            /// Returns the enumerator itself.
            /// 列挙子自身を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>
            /// 列挙子。</returns>
            public RuneEnumerator GetEnumerator() => this;

            object IEnumerator.Current => Current;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next Rune in the UTF-8 byte sequence.
            /// UTF-8 バイトシーケンス内の次の Rune に列挙子を advancement します。
            /// </summary>
            /// <returns><c>true</c> if the enumerator was successfully advanced to the next Rune; <c>false</c> if the enumerator has passed the end of the sequence.<br/>
            /// 列挙子が正常に次の Rune に advancement された場合は <c>true</c>、シーケンスの末尾を過ぎた場合は <c>false</c>。</returns>
            /// <exception cref="EncoderFallbackException">Thrown when an invalid UTF-8 sequence is encountered and <c>replaceInvalidSequences</c>is set to <c>false</c>.<br/>
            /// 無効な UTF-8 シーケンスに遭遇し、<c>replaceInvalidSequences</c> が <c>false</c> に設定されている場合にスローされます。</exception>
            public bool MoveNext()
            {
                if (_remaining.IsEmpty)
                {
                    _current = default;
                    return false;
                }

                var status = Rune.DecodeFromUtf8(_remaining, out _current, out int bytesConsumed);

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
            /// Resets the enumerator to the beginning of the UTF-8 byte sequence.
            /// 列挙子を UTF-8 バイトシーケンスの先頭にリセットします。
            /// </summary>
            public void Reset()
            {
                _remaining = _staarPoint;
                _current = default;
            }
        }

        /// <summary>
        /// Enumerates the characters in a UTF-8 encoded byte sequence.
        /// UTF-8 エンコードされたバイトシーケンス内の文字を列挙します。
        /// </summary>
        public ref struct CharEnumerator : IEnumerator, IEnumerator<char>
        {
            private ReadOnlySpan<byte> _staarPoint;
            private ReadOnlySpan<byte> _remaining;
            private char _current;
            private char _next;
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the CharEnumerator struct.
            /// CharEnumerator 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The ReadOnlySpan&lt;byte&gt; to enumerate.<br/>
            /// 列挙する ReadOnlySpan&lt;byte&gt;。</param>
            /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
            /// 無効な UTF-8 シーケンスを置換文字に置き換える場合は <c>true</c>、例外をスローする場合は <c>false</c>。</param>
            internal CharEnumerator(ReadOnlySpan<byte> source, bool replaceInvalidSequences = true)
            {
                _staarPoint = source;
                _remaining = source;
                _current = default;
                _next = default;
                _replaceInvalidSequences = replaceInvalidSequences;
            }

            /// <summary>
            /// Gets the current character value.
            /// 現在の文字値を取得します。
            /// </summary>
            public char Current => _current;

            object IEnumerator.Current => Current;

            /// <summary>
            /// Returns the enumerator itself.
            /// 列挙子自身を返します。
            /// </summary>
            /// <returns>The enumerator.<br/>
            /// 列挙子。</returns>
            public CharEnumerator GetEnumerator() => this;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next character in the UTF-8 byte sequence.
            /// UTF-8 バイトシーケンス内の次の文字に列挙子を advancement します。
            /// </summary>
            /// <returns><c>true</c> if the enumerator was successfully advanced to the next character; <c>false</c> if the enumerator has passed the end of the sequence.<br/>
            /// 列挙子が正常に次の文字に advancement された場合は <c>true</c>、シーケンスの末尾を過ぎた場合は <c>false</c>。</returns>
            /// <exception cref="EncoderFallbackException">Thrown when an invalid UTF-8 sequence is encountered and <c>replaceInvalidSequences</c> is set to <c>false</c>.<br/>
            /// 無効な UTF-8 シーケンスに遭遇し、<c>replaceInvalidSequences</c> が <c>false</c> に設定されている場合にスローされます。</exception>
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
                var status = System.Text.Unicode.Utf8.ToUtf16(_remaining.Slice(0, Math.Min(_remaining.Length, 4)), chars,
                    out int bytesRead, out int charsWritten, _replaceInvalidSequences, isFinalBlock: false);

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
            /// Resets the enumerator to the beginning of the UTF-8 byte sequence.
            /// 列挙子を UTF-8 バイトシーケンスの先頭にリセットします。
            /// </summary>
            public void Reset()
            {
                _remaining = _staarPoint;
                _current = default;
                _next = default;
            }
        }

    }
}

