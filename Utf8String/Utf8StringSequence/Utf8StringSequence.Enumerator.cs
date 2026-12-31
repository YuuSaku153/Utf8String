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
        /// Returns an enumerator that iterates through the sequence.<br/>
        /// シーケンスを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the sequence.<br/>シーケンスの列挙子。</returns>
        public Enumerator GetEnumerator() => new(this);

        /// <summary>
        /// Returns a char enumerator that iterates through the sequence.<br/>
        /// シーケンスを反復処理する文字列挙子を返します。
        /// </summary>
        /// <returns>A char enumerator for the sequence.<br/>シーケンスの文字列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public CharEnumerator EnumerateChars(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);

        /// <summary>
        /// Returns a Rune enumerator that iterates through the sequence.<br/>
        /// シーケンスを反復処理する Rune 列挙子を返します。
        /// </summary>
        /// <returns>A Rune enumerator for the sequence.<br/>シーケンスの Rune 列挙子。</returns>
        /// <param name="replaceInvalidSequences"><c>true</c> to replace invalid UTF-8 sequences with the replacement character; <c>false</c> to throw an exception.<br/>
        /// <c>true</c> の場合、無効な UTF-8 シーケンスを置換文字で置換します。<c>false</c> の場合、例外をスローします。</param>
        public RuneEnumerator EnumerateRunes(bool replaceInvalidSequences = true) => new(_source, replaceInvalidSequences);

        /// <summary>
        /// Returns an enumerator that iterates through the sequence.<br/>
        /// シーケンスを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the sequence.<br/>シーケンスの列挙子。</returns>
        IEnumerator IEnumerable.GetEnumerator() => new Enumerator(this);

        /// <summary>
        /// Returns an enumerator that iterates through the sequence as bytes.<br/>
        /// バイトとしてシーケンスを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the sequence as bytes.<br/>バイトとしてのシーケンスの列挙子。</returns>
        IEnumerator<byte> IEnumerable<byte>.GetEnumerator() => new Enumerator(this);

        /// <summary>
        /// Returns an enumerator that iterates through the sequence as characters.<br/>
        /// 文字としてシーケンスを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the sequence as characters.<br/>文字としてのシーケンスの列挙子。</returns>
        IEnumerator<char> IEnumerable<char>.GetEnumerator() => new CharEnumerator(_source);
        /// <summary>
        /// Returns an enumerator that iterates through the sequence as Runes.<br/>
        /// Rune としてシーケンスを反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator for the sequence as Runes.<br/>Rune としてのシーケンスの列挙子。</returns>
        IEnumerator<Rune> IEnumerable<Rune>.GetEnumerator() => new RuneEnumerator(_source);

        /// <summary>
        /// Enumerates the bytes of a Utf8StringSequence.
        /// Utf8StringSequence のバイトを列挙します。
        /// </summary>
        public struct Enumerator : IEnumerator, IEnumerator<byte>, IEnumerable, IEnumerable<byte>
        {
            private readonly Utf8StringSequence _source;
            private ReadOnlySequence<byte> _remaining;
            private byte _current;

            /// <summary>
            /// Initializes a new instance of the <see cref="Enumerator"/> struct.
            /// <see cref="Enumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The Utf8StringSequence to enumerate. <br/>
            /// 列挙する <see cref="Utf8StringSequence"/>。</param>
            internal Enumerator(in Utf8StringSequence source)
            {
                _source = source;
                _remaining = source;
                _current = default;
            }

            /// <summary>
            /// Gets the byte in the current position of the enumeration.
            /// 列挙の現在の位置にあるバイトを取得します。
            /// </summary>
            public readonly byte Current
            {
                get => _current;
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
                if (_remaining.IsEmpty)
                {
                    return false;
                }

                var firstSpan = _remaining.FirstSpan;
                byte firstByte;

                if (firstSpan.Length > 0)
                {
                    firstByte = firstSpan[0];
                }
                else
                {
                    var reader = new SequenceReader<byte>(_remaining);
                    reader.TryPeek(out firstByte);
                }

                _current = firstByte;
                _remaining = _remaining.Slice(1);
                return true;
            }

            /// <summary>
            /// Resets the enumerator to the beginning of the sequence.
            /// 列挙子をシーケンスの先頭にリセットします。
            /// </summary>
            public void Reset()
            {
                _remaining = _source;
                _current = default;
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
            private ReadOnlySequence<byte> _staarPoint;
            private ReadOnlySequence<byte> _remaining;
            private Rune _current;
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the <see cref="RuneEnumerator"/> struct.
            /// <see cref="RuneEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The UTF-8 byte sequence to enumerate. <br/>
            /// 列挙する UTF-8 バイトシーケンス。</param>
            /// <param name="replaceInvalidSequences">If <see langword="true"/>, invalid UTF-8 sequences are replaced with the Unicode replacement character; if <see langword="false"/>, a <see cref="DecoderFallbackException"/> is thrown. <br/>
            /// <see langword="true"/> の場合、無効な UTF-8 シーケンスは Unicode 置換文字に置換されます。<br/>
            /// <see langword="false"/> の場合、<see cref="DecoderFallbackException"/> がスローされます。</param>
            internal RuneEnumerator(in ReadOnlySequence<byte> source, bool replaceInvalidSequences = true)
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
            /// <returns>An enumerator that can be used to iterate.<br/>
            /// 反復処理するために使用できる列挙子。</returns>
            public RuneEnumerator GetEnumerator() => this;

            void IDisposable.Dispose() { }

            /// <summary>
            /// Advances the enumerator to the next Rune of the sequence.
            /// シーケンスの次の Rune に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if the Rune was advanced successfully; <br/>
            /// otherwise, <see langword="false"/> when the end of the sequence has been reached.<br/>
            /// Rune の進捗に成功した場合は <see langword="true"/>。<br/>
            /// シーケンスの末尾に達した場合は <see langword="false"/>。</returns>
            /// <exception cref="EncoderFallbackException">Thrown when <c>replaceInvalidSequences</c> is <see langword="false"/> and an invalid UTF-8 sequence is encountered.<br/>
            /// <c>replaceInvalidSequences</c> が <see langword="false"/> で、無効な UTF-8 シーケンスが検出された場合にスローされます。</exception>
            public bool MoveNext()
            {
                if (_remaining.IsEmpty)
                {
                    _current = default;
                    return false;
                }

                var reader = new SequenceReader<byte>(_remaining);

                // 先頭バイトを取得
                if (!reader.TryPeek(0, out var firstByte))
                {
                    _current = default;
                    return false;
                }

                // 先頭バイトから必要なバイト数を判定
                int requiredBytes;
                if ((firstByte & 0x80) == 0)
                    requiredBytes = 1;  // 0xxxxxxx: 1 バイト
                else if ((firstByte & 0xE0) == 0xC0)
                    requiredBytes = 2;  // 110xxxxx: 2 バイト
                else if ((firstByte & 0xF0) == 0xE0)
                    requiredBytes = 3;  // 1110xxxx: 3 バイト
                else if ((firstByte & 0xF8) == 0xF0 && firstByte <= 0xF4)
                    requiredBytes = 4;  // 11110xxx: 4 バイト
                else
                    requiredBytes = 1;  // 不正な先頭バイト

                // バッファにコピー
                var buffer = (stackalloc byte[requiredBytes]);
                int readlen = 0;
                if(requiredBytes == 1)
                {
                    buffer[0] = firstByte;
                    readlen = 1;
                }
                else if (!reader.TryCopyTo(buffer))
                {
                    for (int i = 0; i < requiredBytes; i++)
                    {
                        if (reader.TryPeek(i, out buffer[i]))
                        {
                            readlen++;
                        }
                        // TryPeek 失敗時は readlen が増えず、Rune.DecodeFromUtf8 で不完全シーケンスとして検出される
                    }
                }
                else
                {
                    readlen = requiredBytes;
                }

                var status = Rune.DecodeFromUtf8(buffer.Slice(0, readlen), out _current, out int bytesConsumed);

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
            /// Resets the enumerator to the beginning of the sequence.
            /// 列挙子をシーケンスの先頭にリセットします。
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
            private ReadOnlySequence<byte> _staarPoint;
            private ReadOnlySequence<byte> _remaining;
            private char _current;
            private char _next;
            private bool _replaceInvalidSequences;

            /// <summary>
            /// Initializes a new instance of the <see cref="CharEnumerator"/> struct.
            /// <see cref="CharEnumerator"/> 構造体の新しいインスタンスを初期化します。
            /// </summary>
            /// <param name="source">The UTF-8 byte sequence to enumerate. <br/>
            /// 列挙する UTF-8 バイトシーケンス。</param>
            /// <param name="replaceInvalidSequences">If <see langword="true"/>, invalid UTF-8 sequences are replaced with the Unicode replacement character; <br/>
            /// if <see langword="false"/>, a <see cref="EncoderFallbackException"/> is thrown. <br/>
            /// <see langword="true"/> の場合、無効な UTF-8 シーケンスは Unicode 置換文字に置換されます。<br/>
            /// <see langword="false"/> の場合、<see cref="EncoderFallbackException"/> がスローされます。</param>
            internal CharEnumerator(in ReadOnlySequence<byte> source, bool replaceInvalidSequences = true)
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
            /// Advances the enumerator to the next character of the sequence.
            /// シーケンスの次の文字に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if the character was advanced successfully; otherwise, <see langword="false"/> when the end of the sequence has been reached.<br/>
            /// 文字の進捗に成功した場合は <see langword="true"/>。<br/> シーケンスの末尾に達した場合は <see langword="false"/>。</returns>
            /// <exception cref="EncoderFallbackException">Thrown when <c>replaceInvalidSequences</c> is <see langword="false"/> and an invalid UTF-8 sequence is encountered.<br/>
            /// <c>replaceInvalidSequences</c> が <see langword="false"/> で、無効な UTF-8 シーケンスが検出された場合にスローされます。</exception>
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

                var reader = new SequenceReader<byte>(_remaining);

                // 先頭バイトを取得
                if (!reader.TryPeek(0, out var firstByte))
                {
                    _current = default;
                    return false;
                }

                // 先頭バイトから必要なバイト数を判定
                int requiredBytes;
                if ((firstByte & 0x80) == 0)
                    requiredBytes = 1;  // 0xxxxxxx: 1 バイト
                else if ((firstByte & 0xE0) == 0xC0)
                    requiredBytes = 2;  // 110xxxxx: 2 バイト
                else if ((firstByte & 0xF0) == 0xE0)
                    requiredBytes = 3;  // 1110xxxx: 3 バイト
                else if ((firstByte & 0xF8) == 0xF0 && firstByte <= 0xF4)
                    requiredBytes = 4;  // 11110xxx: 4 バイト
                else
                    requiredBytes = 1;  // 不正な先頭バイト

                // バッファにコピー
                var buffer = (stackalloc byte[requiredBytes]);
                int readlen = 0;
                if (requiredBytes == 1)
                {
                    buffer[0] = firstByte;
                    readlen = 1;
                }
                else if (!reader.TryCopyTo(buffer))
                {
                    for (int i = 0; i < requiredBytes; i++)
                    {
                        if (reader.TryPeek(i, out buffer[i]))
                        {
                            readlen++;
                        }
                        // TryPeek 失敗時は readlen が増えず、Unicode.Utf8.ToUtf16 で不完全シーケンスとして検出される
                    }
                }
                else
                {
                    readlen = requiredBytes;
                }

                var chars = (stackalloc char[2]);
                var status = System.Text.Unicode.Utf8.ToUtf16(buffer.Slice(0, readlen), chars,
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
            /// Resets the enumerator to the beginning of the sequence.
            /// 列挙子をシーケンスの先頭にリセットします。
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
