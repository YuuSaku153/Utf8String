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
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at a single separator byte.<br/>
    /// 一つの区切りバイトで <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// No substring is calculated until <see cref="Utf8StringSpanByteSplitEnumerable.Enumerator.MoveNext"/> is called on the <see cref="Utf8StringSpanByteSplitEnumerable.Enumerator"/> returned by <see cref="Utf8StringSpanByteSplitEnumerable.GetEnumerator"/>.<br/>
    /// <see cref="Utf8StringSpanByteSplitEnumerable.GetEnumerator"/> が返す <see cref="Utf8StringSpanByteSplitEnumerable.Enumerator.MoveNext"/> が呼び出されるまで、サブ文字列は計算されません。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanByteSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;

        internal Utf8StringSpanByteSplitEnumerable(scoped in Utf8StringSpan source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator byte.<br/>
        /// 区切りバイトで区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanByteSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanByteSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by a byte separator.<br/>
        /// バイト区切り文字で分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator
        {
            private readonly Utf8StringSpan _source;
            private readonly byte _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanByteSplitEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separator = enumerable._separator;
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
                var index = _sliced.IndexOfAny(_separator);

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
                        index = _sliced.IndexOfAny(_separator);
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
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at a single separator character.<br/>
    /// 一つの区切り文字で <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator <see cref="char"/> is UTF-8 encoded when the enumerator is created, so the split is performed on bytes.<br/>
    /// 区切り <see cref="char"/> は列挙子の作成時に UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanCharSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly char _separator;
        private readonly StringSplitOptions _options;

        internal Utf8StringSpanCharSplitEnumerable(scoped in Utf8StringSpan source, char separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator character.<br/>
        /// 区切り文字で区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanCharSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanCharSplitEnumerable.Enumerator"/>。</returns>
        /// <exception cref="EncoderFallbackException">Thrown when the separator character held by this instance cannot be encoded to UTF-8.<br/>
        /// このインスタンスが保持する区切り文字を UTF-8 にエンコードできない場合にスローされます。</exception>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by a character separator.<br/>
        /// 文字区切り文字で分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。</exception>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator
        {
            private readonly Utf8StringSpan _source;
            private readonly char _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSpan _sliced;
            private bool _last;

            private readonly byte _separator0;
            private readonly byte _separator1;
            private readonly byte _separator2;
            private readonly byte _separator3;
            private readonly int _separatorLen;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanCharSplitEnumerable enumerable)
            {
                _source = enumerable._source;
                _options = enumerable._options;
                _separator = enumerable._separator;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;

                var buffer = (stackalloc byte[4]);
                _separatorLen = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in _separator), buffer);
                _separator0 = buffer[0];
                _separator1 = buffer[1];
                _separator2 = buffer[2];
                _separator3 = buffer[3];
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var buffer = (stackalloc byte[4] {
                    _separator0,
                    _separator1,
                    _separator2,
                    _separator3
                });
                buffer = buffer.Slice(0, _separatorLen);
                var index = _sliced.IndexOf(new Utf8StringSpan(buffer));

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separatorLen);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(new Utf8StringSpan(buffer));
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
        }
    }


    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at a single separator <see cref="Rune"/>.<br/>
    /// 一つの区切り <see cref="Rune"/> で <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator <see cref="Rune"/> is UTF-8 encoded when the enumerator is created, so the split is performed on bytes.<br/>
    /// 区切り <see cref="Rune"/> は列挙子の作成時に UTF-8 にエンコードされるため、分割はバイト単位で実行されます。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanRuneSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly Rune _separator;
        private readonly StringSplitOptions _options;

        internal Utf8StringSpanRuneSplitEnumerable(scoped in Utf8StringSpan source, Rune separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator <see cref="Rune"/>.<br/>
        /// 区切り <see cref="Rune"/> で区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanRuneSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanRuneSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by a Rune separator.<br/>
        /// Rune 区切り文字で分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator
        {
            private readonly Utf8StringSpan _source;
            private readonly Rune _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSpan _sliced;
            private bool _last;

            private readonly byte _separator0;
            private readonly byte _separator1;
            private readonly byte _separator2;
            private readonly byte _separator3;
            private readonly int _separatorLen;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped in Utf8StringSpanRuneSplitEnumerable enumerable)
            {
                _options = enumerable._options;
                _source = enumerable._source;
                _separator = enumerable._separator;
                _sliced = _source;
                _last = _sliced.Length > 0;
                Current = default;

                var buffer = (stackalloc byte[4]);
                _separatorLen = enumerable._separator.EncodeToUtf8(buffer);
                _separator0 = buffer[0];
                _separator1 = buffer[1];
                _separator2 = buffer[2];
                _separator3 = buffer[3];
            }

            /// <summary>
            /// Advances to the next substring in the split operation.<br/>
            /// 分割操作で次のサブ文字列に進みます。
            /// </summary>
            /// <returns><see langword="true"/> if a substring was found; <see langword="false"/> if there are no more substrings.<br/>
            /// サブ文字列が見つかった場合は <see langword="true"/>、これ以上サブ文字列がない場合は <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                var buffer = (stackalloc byte[4] {
                    _separator0,
                    _separator1,
                    _separator2,
                    _separator3
                });
                buffer = buffer.Slice(0, _separatorLen);
                var index = _sliced.IndexOf(new Utf8StringSpan(buffer));

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separatorLen);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(new Utf8StringSpan(buffer));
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
        }
    }

    /// <summary>
    /// Represents the lazy sequence of substrings produced by splitting a <see cref="Utf8StringSpan"/> at a single separator <see cref="Utf8StringSpan"/>.<br/>
    /// 一つの区切り <see cref="Utf8StringSpan"/> で <see cref="Utf8StringSpan"/> を分割して生成されるサブ文字列の遅延シーケンスを表します。
    /// </summary>
    /// <remarks>
    /// The separator is matched with <see cref="StringComparison.Ordinal"/> semantics, so only byte-identical occurrences delimit a substring.<br/>
    /// 区切りは <see cref="StringComparison.Ordinal"/> の意味論で一致判定されるため、バイト列が完全に一致する箇所のみが区切りとなります。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public readonly ref struct Utf8StringSpanStringSplitEnumerable
    {
        private readonly Utf8StringSpan _source;
        private readonly Utf8StringSpan _separator;
        private readonly StringSplitOptions _options;

        internal Utf8StringSpanStringSplitEnumerable(scoped in Utf8StringSpan source, Utf8StringSpan separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the substrings delimited by the separator <see cref="Utf8StringSpan"/>.<br/>
        /// 区切り <see cref="Utf8StringSpan"/> で区切られたサブ文字列を反復処理する列挙子を返します。
        /// </summary>
        /// <returns>A <see cref="Utf8StringSpanStringSplitEnumerable.Enumerator"/> positioned before the first substring. <br/>
        /// 最初のサブ文字列の直前位置にある <see cref="Utf8StringSpanStringSplitEnumerable.Enumerator"/>。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(in this);
        }

        /// <summary>
        /// An enumerator that iterates through substrings of a <see cref="Utf8StringSpan"/> split by a <see cref="Utf8StringSpan"/> separator.<br/>
        /// <see cref="Utf8StringSpan"/> 区切りで分割された <see cref="Utf8StringSpan"/> のサブ文字列を反復処理する列挙子。
        /// </summary>
        /// <remarks>
        /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
        /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ref struct Enumerator
        {
            private readonly Utf8StringSpan _source;
            private readonly Utf8StringSpan _separator;
            private readonly StringSplitOptions _options;
            private Utf8StringSpan _sliced;
            private bool _last;

            /// <summary>
            /// Gets the current substring in the iteration.<br/>
            /// 反復処理中の現在のサブ文字列を取得します。
            /// </summary>
            public Utf8StringSpan Current { get; private set; }

            internal Enumerator(scoped  in Utf8StringSpanStringSplitEnumerable enumerable)
            {
                _options = enumerable._options;
                _source = enumerable._source;
                _separator = enumerable._separator;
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
                var index = _sliced.IndexOf(_separator, StringComparison.Ordinal);

                while (index >= 0)
                {
                    Current = _sliced.Slice(0, index);
                    _sliced = _sliced.Slice(index + _separator.Length);

                    if (_options.HasFlag(StringSplitOptions.TrimEntries))
                    {
                        Current = Current.Trim();
                    }

                    if (_options.HasFlag(StringSplitOptions.RemoveEmptyEntries) && (Current.Length == 0))
                    {
                        index = _sliced.IndexOf(_separator, StringComparison.Ordinal);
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
        }
    }
}
