// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator bytes.<br/>
    /// 区切りバイトのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The sequence is produced by <see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator"/> and no substring is calculated until <see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator.MoveNext"/> is called.<br/>
    /// このシーケンスは <see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator"/> によって生成され、<see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator.MoveNext"/> が呼び出されるまでサブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly struct Utf8StringBytesSplitAnyEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _separators;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringBytesSplitAnyEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringBytesSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of bytes that delimit the substrings. <br/>
        /// サブ文字列を区切るバイトのセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringBytesSplitAnyEnumerable(in Utf8StringSequence source, ReadOnlyMemory<byte> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator bytes.<br/>
        /// 区切りバイトのいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringBytesSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator bytes.<br/>
        /// バイト区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private ReadOnlyMemory<byte> _separators;
            private Utf8StringSequence _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(in Utf8StringBytesSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separators = enumerable._separators;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var index = _sliced.IndexOfAny(_separators.Span);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + 1);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_separators.Span);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            object System.Collections.IEnumerator.Current => Current;

            void IDisposable.Dispose() { }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator characters.<br/>
    /// 文字区切りのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// Each separator <see cref="char"/> is UTF-8 encoded once when the sequence is created, so the split is performed on bytes.<br/>
    /// 各区切り <see cref="char"/> はシーケンスの作成時に一度だけ UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly struct Utf8StringCharsSplitAnyEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _bytesArray;
        private readonly ReadOnlyMemory<int> _lengthOfBytesArray;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringCharsSplitAnyEnumerable"/> struct and encodes each separator character to UTF-8.<br/>
        /// <see cref="Utf8StringCharsSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化し、各区切り文字を UTF-8 にエンコードします。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of characters that delimit the substrings. <br/>
        /// サブ文字列を区切る文字のセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        /// <exception cref="EncoderFallbackException">Thrown when a character in <paramref name="separators"/> cannot be encoded to UTF-8.<br/>
        /// <paramref name="separators"/> 内の文字を UTF-8 にエンコードできない場合にスローされます。</exception>
        internal Utf8StringCharsSplitAnyEnumerable(in Utf8StringSequence source, scoped in ReadOnlySpan<char> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;

            var maxByteCount = Encoding.UTF8.GetMaxByteCount(separators.Length);
            var bytesArray = new Memory<byte>(new byte[maxByteCount]);
            var lengthOfBytesArray = new Memory<int>(new int[separators.Length]);
            var bytesArraySpan = bytesArray.Span;
            var lengthOfBytesArraySpan = lengthOfBytesArray.Span;
            Utf8String.ConcatenateCharsToUtf8(separators, ref bytesArraySpan, ref lengthOfBytesArraySpan);
            _bytesArray = bytesArray.Slice(0, bytesArraySpan.Length);
            _lengthOfBytesArray = lengthOfBytesArray.Slice(0, lengthOfBytesArraySpan.Length);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator characters.<br/>
        /// 区切り文字のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringCharsSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringCharsSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator characters.<br/>
        /// 文字区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;

            private ReadOnlyMemory<byte> _bytesArray;
            private ReadOnlyMemory<int> _lengthOfBytesArray;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(in Utf8StringCharsSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;

                _bytesArray = enumerable._bytesArray;
                _lengthOfBytesArray = enumerable._lengthOfBytesArray;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var lengthOfBytesArraySpan = _lengthOfBytesArray.Span;
                var index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out int hitIndex);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + lengthOfBytesArraySpan[hitIndex]);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out hitIndex);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            object System.Collections.IEnumerator.Current => Current;

            void IDisposable.Dispose() { }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator <see cref="Rune"/> values.<br/>
    /// <see cref="Rune"/> 区切りのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// Each separator <see cref="Rune"/> is UTF-8 encoded once when the sequence is created, so the split is performed on bytes.<br/>
    /// 各区切り <see cref="Rune"/> はシーケンスの作成時に一度だけ UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly struct Utf8StringRunesSplitAnyEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _bytesArray;
        private readonly ReadOnlyMemory<int> _lengthOfBytesArray;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringRunesSplitAnyEnumerable"/> struct and encodes each separator rune to UTF-8.<br/>
        /// <see cref="Utf8StringRunesSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化し、各区切りルーンを UTF-8 にエンコードします。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of <see cref="Rune"/> values that delimit the substrings. <br/>
        /// サブ文字列を区切る <see cref="Rune"/> のセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringRunesSplitAnyEnumerable(in Utf8StringSequence source, scoped in ReadOnlySpan<Rune> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;

            var maxByteCount = separators.Length * 4;
            var bytesArray = new Memory<byte>(new byte[maxByteCount]);
            var lengthOfBytesArray = new Memory<int>(new int[separators.Length]);
            var bytesArraySpan = bytesArray.Span;
            var lengthOfBytesArraySpan = lengthOfBytesArray.Span;
            Utf8String.ConcatenateRunesToUtf8(separators, ref bytesArraySpan, ref lengthOfBytesArraySpan);
            _bytesArray = bytesArray.Slice(0, bytesArraySpan.Length);
            _lengthOfBytesArray = lengthOfBytesArray.Slice(0, lengthOfBytesArraySpan.Length);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator runes.<br/>
        /// 区切りルーンのいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringRunesSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringRunesSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator Runes.<br/>
        /// Rune 区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;

            private ReadOnlyMemory<byte> _bytesArray;
            private ReadOnlyMemory<int> _lengthOfBytesArray;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(in Utf8StringRunesSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;

                _bytesArray = enumerable._bytesArray;
                _lengthOfBytesArray = enumerable._lengthOfBytesArray;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var lengthOfBytesArraySpan = _lengthOfBytesArray.Span;
                var index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out int hitIndex);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + lengthOfBytesArraySpan[hitIndex]);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out hitIndex);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            object System.Collections.IEnumerator.Current => Current;

            void IDisposable.Dispose() { }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of a set of separator <see cref="Utf8StringMemory"/> values.<br/>
    /// <see cref="Utf8StringMemory"/> 区切りのセットのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separators are concatenated into a single byte buffer when the sequence is created, so the longest matching separator is used for each split.<br/>
    /// 区切り文字列はシーケンスの作成時に一つのバイトバッファへ連結されるため、各分割で最も長く一致する区切りが使用されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly struct Utf8StringStringsSplitAnyEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly ReadOnlyMemory<byte> _bytesArray;
        private readonly ReadOnlyMemory<int> _lengthOfBytesArray;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringStringsSplitAnyEnumerable"/> struct and copies each separator string into a single byte buffer.<br/>
        /// <see cref="Utf8StringStringsSplitAnyEnumerable"/> 構造体の新しいインスタンスを初期化し、各区切り文字列を一つのバイトバッファへコピーします。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The set of <see cref="Utf8StringMemory"/> values that delimit the substrings. <br/>
        /// サブ文字列を区切る <see cref="Utf8StringMemory"/> のセット。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringStringsSplitAnyEnumerable(in Utf8StringSequence source, scoped in ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;

            var maxByteCount = 0;
            for (int i = 0; i < separators.Length; i++)
            {
                maxByteCount += separators[i].Length;
            }
            var bytesArray = new Memory<byte>(new byte[maxByteCount]);
            var lengthOfBytesArray = new Memory<int>(new int[separators.Length]);
            var bytesArraySpan = bytesArray.Span;
            var lengthOfBytesArraySpan = lengthOfBytesArray.Span;
            Utf8String.ConcatenateUtf8Strings(separators, ref bytesArraySpan, ref lengthOfBytesArraySpan);
            _bytesArray = bytesArray.Slice(0, bytesArraySpan.Length);
            _lengthOfBytesArray = lengthOfBytesArray.Slice(0, lengthOfBytesArraySpan.Length);
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by any of the separator strings.<br/>
        /// 区切り文字列のいずれかで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringStringsSplitAnyEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringStringsSplitAnyEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator <see cref="Utf8StringMemory"/>s.<br/>
        /// <see cref="Utf8StringMemory"/> のセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private Utf8StringSequence _sliced;
            private bool _last;

            private ReadOnlyMemory<byte> _bytesArray;
            private ReadOnlyMemory<int> _lengthOfBytesArray;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(in Utf8StringStringsSplitAnyEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;

                _bytesArray = enumerable._bytesArray;
                _lengthOfBytesArray = enumerable._lengthOfBytesArray;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var lengthOfBytesArraySpan = _lengthOfBytesArray.Span;
                var index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out int hitIndex);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + lengthOfBytesArraySpan[hitIndex]);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_bytesArray.Span, lengthOfBytesArraySpan, out hitIndex);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            object System.Collections.IEnumerator.Current => Current;

            void IDisposable.Dispose() { }
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSequence"/> at any of the separators held by a <see cref="Utf8SearchValues"/> instance.<br/>
    /// <see cref="Utf8SearchValues"/> が保持する区切りのいずれかで <see cref="Utf8StringSequence"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The <see cref="Utf8SearchValues"/> is pre-compiled, so this sequence is preferable when the same set of separators is reused.<br/>
    /// <see cref="Utf8SearchValues"/> は事前にコンパイルされているため、同じ区切りのセットを再利用する場合はこのシーケンスが適しています。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly struct Utf8StringSearchValuesSplitEnumerable : IEnumerable<Utf8StringSequence>
    {
        private readonly Utf8StringSequence _source;
        private readonly StringSplitOptions _options;
        private readonly Utf8SearchValues _separators;

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSearchValuesSplitEnumerable"/> struct.<br/>
        /// <see cref="Utf8StringSearchValuesSplitEnumerable"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. <br/>
        /// 分割対象の <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">The <see cref="Utf8SearchValues"/> that delimit the substrings. <br/>
        /// サブ文字列を区切る <see cref="Utf8SearchValues"/>。</param>
        /// <param name="options">One of the <see cref="StringSplitOptions"/> values that specifies whether empty entries are removed and whether entries are trimmed. <br/>
        /// 空のエントリを削除するか、各エントリをトリムするかを指定する <see cref="StringSplitOptions"/> の値のいずれか。</param>
        internal Utf8StringSearchValuesSplitEnumerable(in Utf8StringSequence source, Utf8SearchValues separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the <see cref="Utf8SearchValues"/>.<br/>
        /// <see cref="Utf8SearchValues"/> によって区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSearchValuesSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSearchValuesSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separators held by a <see cref="Utf8SearchValues"/> instance.<br/>
        /// <see cref="Utf8SearchValues"/> が保持する区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Enumerator : IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
        {
            private readonly Utf8StringSequence _source;
            private readonly StringSplitOptions _options;
            private readonly Utf8SearchValues _separators;
            private Utf8StringSequence _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSequence Current { get; private set; }

            internal Enumerator(in Utf8StringSearchValuesSplitEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separators = enumerable._separators;
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var ranges = _separators.Ranges;
                var index = _sliced.IndexOfAny(_separators, out int hitIndex);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    var separator = ranges[hitIndex];
                    _sliced = _sliced.Slice(index + (separator.End.Value - separator.Start.Value));

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOfAny(_separators, out hitIndex);
                        continue;
                    }

                    _last = true;
                    return true;
                }

                if (_options.HasFlag(StringSplitOptions.TrimEntries))
                {
                    _sliced = _sliced.Trim();
                }

                if (_last)
                {
                    _last = false;
                    Current = _sliced;
                    _sliced = default;

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Sets the enumerator to its initial position, which is before the first substring.<br/>
            /// 列挙子を、最初のサブ文字列の前の位置である初期位置に設定します。
            /// </summary>
            public void Reset()
            {
                Current = default;
                _sliced = _source;
                _last = _sliced.Length > 0;
            }

            object System.Collections.IEnumerator.Current => Current;

            void IDisposable.Dispose() { }
        }
    }
}
