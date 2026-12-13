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
    /// An enumerator that iterates through substrings of a <see cref="Utf8StringSequence"/> split by a set of separator bytes.<br/>
    /// バイト区切りのセットで分割された <see cref="Utf8StringSequence"/> のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringBytesSplitAnyEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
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

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringBytesSplitAnyEnumerator"/> struct.
        /// <see cref="Utf8StringBytesSplitAnyEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. / 分割する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">A set of separator bytes. / 区切りバイトのセット。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        public Utf8StringBytesSplitAnyEnumerator(in Utf8StringSequence source, ReadOnlyMemory<byte> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _sliced = _source;
            _last = _sliced.Length > 0;
            _separators = separators;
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
        public Utf8StringBytesSplitAnyEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }

    /// <summary>
    /// An enumerator that iterates through substrings of a Utf8StringSequence split by a set of separator characters.<br/>
    /// 文字区切りのセットで分割された Utf8StringSequence のサブ文字列を反復処理する列挙子。
    /// </summary>
    /// <remarks>
    /// This enumerator supports both <see cref="StringSplitOptions.RemoveEmptyEntries"/> to exclude empty entries, and <see cref="StringSplitOptions.TrimEntries"/> to trim whitespace from each substring.<br/>
    /// 空のエントリを除外する <see cref="StringSplitOptions.RemoveEmptyEntries"/> と、各サブ文字列から空白を削除する <see cref="StringSplitOptions.TrimEntries"/> の両方をサポートします。
    /// </remarks>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public struct Utf8StringCharsSplitAnyEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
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

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringCharsSplitAnyEnumerator"/> struct.
        /// <see cref="Utf8StringCharsSplitAnyEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. / 分割する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">A span of characters that delimit the substrings. / サブ文字列を区切る文字のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        /// <exception cref="EncoderFallbackException">Thrown when an invalid character is encountered.<br/>
        /// 無効な文字に遭遇した場合にスローされます。
        /// </exception>
        public Utf8StringCharsSplitAnyEnumerator(in Utf8StringSequence source, scoped in ReadOnlySpan<char> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _sliced = _source;
            _last = _sliced.Length > 0;
            Current = default;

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
        public Utf8StringCharsSplitAnyEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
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
    public struct Utf8StringRunesSplitAnyEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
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

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringRunesSplitAnyEnumerator"/> struct.
        /// <see cref="Utf8StringRunesSplitAnyEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. / 分割する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">A span of Runes that delimit the substrings. / サブ文字列を区切る Rune のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        public Utf8StringRunesSplitAnyEnumerator(in Utf8StringSequence source, scoped in ReadOnlySpan<Rune> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;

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
        public Utf8StringRunesSplitAnyEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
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
    public struct Utf8StringStringsSplitAnyEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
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

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringStringsSplitAnyEnumerator"/> struct.
        /// <see cref="Utf8StringStringsSplitAnyEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. / 分割する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8StringMemory"/>s that delimit the substrings. / サブ文字列を区切る <see cref="Utf8StringMemory"/> のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        public Utf8StringStringsSplitAnyEnumerator(in Utf8StringSequence source, scoped in ReadOnlySpan<Utf8StringMemory> separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            Current = default;
            _sliced = _source;
            _last = _sliced.Length > 0;

            var maxByteCount = separators.Length * 4;
            var bytesArray = new Memory<byte>(new byte[maxByteCount]);
            var lengthOfBytesArray = new Memory<int>(new int[separators.Length]);
            var bytesArraySpan = bytesArray.Span;
            var lengthOfBytesArraySpan = lengthOfBytesArray.Span;
            Utf8String.ConcatenateUtf8Strings(separators, ref bytesArraySpan, ref lengthOfBytesArraySpan);
            _bytesArray = bytesArray.Slice(0, bytesArraySpan.Length);
            _lengthOfBytesArray = lengthOfBytesArray.Slice(0, lengthOfBytesArraySpan.Length);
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
        public Utf8StringStringsSplitAnyEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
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
    public struct Utf8StringSearchValuesSplitEnumerator : IEnumerable<Utf8StringSequence>, IEnumerator<Utf8StringSequence>, IEnumerator, IDisposable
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

        /// <summary>
        /// Initializes a new instance of the <see cref="Utf8StringSearchValuesSplitEnumerator"/> struct.
        /// <see cref="Utf8StringSearchValuesSplitEnumerator"/> 構造体の新しいインスタンスを初期化します。
        /// </summary>
        /// <param name="source">The <see cref="Utf8StringSequence"/> to split. / 分割する <see cref="Utf8StringSequence"/>。</param>
        /// <param name="separators">A span of <see cref="Utf8SearchValues"/> that delimit the substrings. / サブ文字列を区切る <see cref="Utf8SearchValues"/> のスパン。</param>
        /// <param name="options">Specifies whether to remove empty entries from the result. / 結果から空のエントリを削除するかどうかを指定します。</param>
        public Utf8StringSearchValuesSplitEnumerator(in Utf8StringSequence source, Utf8SearchValues separators, StringSplitOptions options)
        {
            _source = source;
            _options = options;
            _separators = separators;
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
            var index = _sliced.IndexOfAny(_separators, out int hitIndex);

            while (index >= 0)
            {
                Current = _sliced.Slice(0, index);
                _sliced = _sliced.Slice(index + _separators.LengthOfBytesArray[hitIndex]);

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
        public Utf8StringSearchValuesSplitEnumerator GetEnumerator() => this;
        IEnumerator<Utf8StringSequence> IEnumerable<Utf8StringSequence>.GetEnumerator() => this;
        IEnumerator IEnumerable.GetEnumerator() => this;
        void IDisposable.Dispose() { }
    }
}
