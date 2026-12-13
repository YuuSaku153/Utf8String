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
    /// An enumerator that iterates through substrings of a Utf8StringSequence split by a byte separator.<br/>
    /// バイト区切り文字で分割された Utf8StringSequence のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringByteSplitEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
    {
        private readonly Utf8StringSequence _source;
        private readonly byte _separator;
        private readonly StringSplitOptions _options;
        private Utf8StringSequence _sliced;
        private bool _last;

        /// <summary>
        /// Gets the current substring in the iteration.<br/>
        /// 反復処理中の現在のサブ文字列を取得します。
        /// </summary>
        public Utf8StringSequence Current { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringByteSplitEnumerator"/> struct.<br/>
        /// <see cref="Utf8StringByteSplitEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The source sequence to split. / 分割するソース文字列。</param>
        /// <param name="separator">The byte separator used for splitting. / 分割に使用するバイト区切り文字。</param>
        /// <param name="options">Options for handling empty entries and trimming. / 空のエントリ処理とトリミングのオプション。</param>
        public Utf8StringByteSplitEnumerator(in Utf8StringSequence source, byte separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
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
        /// Resets the enumerator to its initial position.
        /// 列挙子を初期位置にリセットします。
        /// </summary>
        public void Reset()
        {
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;
        }

        object System.Collections.IEnumerator.Current => Current;

        /// <summary>
        /// Returns an enumerator that iterates.<br/>
        /// 反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate.<br/>
        /// 反復処理するために使用できる列挙子。</returns>
        public Utf8StringByteSplitEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }

    /// <summary>
    /// An enumerator that iterates through substrings of a Utf8StringSequence split by a character separator.<br/>
    /// 文字区切り文字で分割された Utf8StringSequence のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
    /// 無効な文字に遭遇した場合にスローされます。</exception>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringCharSplitEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
    {
        private readonly Utf8StringSequence _source;
        private readonly char _separator;
        private readonly StringSplitOptions _options;
        private Utf8StringSequence _sliced;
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
        public Utf8StringSequence Current { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringCharSplitEnumerator"/> struct.<br/>
        /// <see cref="Utf8StringCharSplitEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The source sequence to split. / 分割するソース文字列。</param>
        /// <param name="separator">The character separator used for splitting. / 分割に使用する文字区切り文字。</param>
        /// <param name="options">Options for handling empty entries and trimming. / 空のエントリ処理とトリミングのオプション。</param>
        public Utf8StringCharSplitEnumerator(in Utf8StringSequence source, char separator, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separator = separator;
            _sliced = _source;
            _last = _sliced.Length > 0;
            Current = default;

            var buffer = (stackalloc byte[4]);
            _separatorLen = Utf8String.GetUtf8Bytes(new ReadOnlySpan<char>(in separator), buffer);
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
        /// Resets the enumerator to its initial position.
        /// 列挙子を初期位置にリセットします。
        /// </summary>
        public void Reset()
        {
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;
        }

        object System.Collections.IEnumerator.Current => Current;

        /// <summary>
        /// Returns an enumerator that iterates.<br/>
        /// 反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate.<br/>
        /// 反復処理するために使用できる列挙子。</returns>
        public Utf8StringCharSplitEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }

    /// <summary>
    /// An enumerator that iterates through substrings of a Utf8StringSequence split by a Rune separator.<br/>
    /// Rune 区切り文字で分割された Utf8StringSequence のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringRuneSplitEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
    {
        private readonly Utf8StringSequence _source;
        private readonly Rune _separator;
        private readonly StringSplitOptions _options;
        private Utf8StringSequence _sliced;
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
        public Utf8StringSequence Current { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringRuneSplitEnumerator"/> struct.<br/>
        /// <see cref="Utf8StringRuneSplitEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The source sequence to split. / 分割するソース文字列。</param>
        /// <param name="separator">The character separator used for splitting. / 分割に使用する文字区切り文字。</param>
        /// <param name="options">Options for handling empty entries and trimming. / 空のエントリ処理とトリミングのオプション。</param>
        public Utf8StringRuneSplitEnumerator(Utf8StringSequence source, Rune separator, StringSplitOptions options)
        {
            _options = options;
            _source = source;
            _separator = separator;
            _sliced = _source;
            _last = _sliced.Length > 0;
            Current = default;

            var buffer = (stackalloc byte[4]);
            _separatorLen = separator.EncodeToUtf8(buffer);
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
        /// Resets the enumerator to its initial position.
        /// 列挙子を初期位置にリセットします。
        /// </summary>
        public void Reset()
        {
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;
        }

        object System.Collections.IEnumerator.Current => Current;

        /// <summary>
        /// Returns an enumerator that iterates.<br/>
        /// 反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate.<br/>
        /// 反復処理するために使用できる列挙子。</returns>
        public Utf8StringRuneSplitEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }

    /// <summary>
    /// An enumerator that iterates through substrings of a Utf8StringSequence split by a Utf8StringMemory.<br/>
    /// Utf8StringMemory で分割された Utf8StringSequence のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringStringSplitEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
    {
        private readonly Utf8StringSequence _source;
        private readonly Utf8StringMemory _separator;
        private readonly StringSplitOptions _options;
        private Utf8StringSequence _sliced;
        private bool _last;

        /// <summary>
        /// Gets the current substring in the iteration.<br/>
        /// 反復処理中の現在のサブ文字列を取得します。
        /// </summary>
        public Utf8StringSequence Current { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringStringSplitEnumerator"/> struct.<br/>
        /// <see cref="Utf8StringStringSplitEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The source sequence to split. / 分割するソース文字列。</param>
        /// <param name="separator">The character separator used for splitting. / 分割に使用する文字区切り文字。</param>
        /// <param name="options">Options for handling empty entries and trimming. / 空のエントリ処理とトリミングのオプション。</param>
        public Utf8StringStringSplitEnumerator(in Utf8StringSequence source, Utf8StringMemory separator, StringSplitOptions options)
        {
            _options = options;
            _source = source;
            _separator = separator;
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
        /// Resets the enumerator to its initial position.
        /// 列挙子を初期位置にリセットします。
        /// </summary>
        public void Reset()
        {
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;
        }

        object System.Collections.IEnumerator.Current => Current;

        /// <summary>
        /// Returns an enumerator that iterates.<br/>
        /// 反復処理する列挙子を返します。
        /// </summary>
        /// <returns>An enumerator that can be used to iterate.<br/>
        /// 反復処理するために使用できる列挙子。</returns>
        public Utf8StringStringSplitEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }
}
