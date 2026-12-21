// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    /// <summary>
    /// Represents an interpolated string handler that converts interpolated strings to UTF-8 encoded byte arrays.<br/>
    /// 補間文字列を UTF-8 エンコードされたバイト配列に変換する補間文字列ハンドラーを表します。
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [InterpolatedStringHandler]
    public ref struct InterpolatedUtf8StringHandler
    {
        private Span<byte> _buffer;
        private byte[]? _rented;
        private int _pos;

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedUtf8StringHandler" /> structure with a pooled buffer.<br/>
        /// プールされたバッファーを使用して <see cref="InterpolatedUtf8StringHandler" /> 構造体を初期化します。
        /// </summary>
        /// <param name="literalLength">The length of the literal portion of the interpolated string.<br/>
        /// 補間文字列のリテラル部分の長さ。</param>
        /// <param name="formattedCount">The number of formatted values in the interpolated string.<br/>
        /// 補間文字列の書式設定された値の数。</param>
        /// <param name="shouldAppend">Indicates whether formatting should be appended.<br/>
        /// 書式設定を追加するかどうかを示します。</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public InterpolatedUtf8StringHandler(int literalLength, int formattedCount, out bool shouldAppend)
        {
            _rented = ArrayPool<byte>.Shared.Rent(literalLength + (formattedCount * 16) + 16);
            _buffer = _rented;
            _pos = 0;
            shouldAppend = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InterpolatedUtf8StringHandler" /> structure with a provided buffer.<br/>
        /// 提供されたバッファーを使用して <see cref="InterpolatedUtf8StringHandler" /> 構造体を初期化します。
        /// </summary>
        /// <param name="literalLength">The length of the literal portion of the interpolated string.<br/>
        /// 補間文字列のリテラル部分の長さ。</param>
        /// <param name="formattedCount">The number of formatted values in the interpolated string.<br/>
        /// 補間文字列の書式設定された値の数。</param>
        /// <param name="buffer">The buffer to use for storing UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを格納するために使用するバッファー。</param>
        /// <param name="shouldAppend">Indicates whether formatting should be appended.<br/>
        /// 書式設定を追加するかどうかを示します。</param>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public InterpolatedUtf8StringHandler(int literalLength, int formattedCount, Span<byte> buffer, out bool shouldAppend)
        {
            _rented = null;
            _buffer = buffer;
            _pos = 0;
            shouldAppend = true;
        }

        /// <summary>
        /// Gets the total number of bytes written to the buffer.<br/>
        /// バッファーに書き込まれた総バイト数を取得します。
        /// </summary>
        internal int BytesWritten => _pos;

        /// <summary>
        /// Creates a copy of the written bytes as a new byte array and returns the rented buffer to the pool.<br/>
        /// 書き込まれたバイトのコピーを新しいバイト配列として作成し、プールに貸し出されたバッファーを返します。
        /// </summary>
        /// <returns>A byte array containing the UTF-8 encoded data.<br/>
        /// UTF-8 エンコードされたデータを含むバイト配列。</returns>
        internal byte[] ToArray()
        {
            if (_rented == null)
                return Array.Empty<byte>();

            try
            {
                var array = new byte[_pos];
                _buffer.Slice(0, _pos).CopyTo(array);
                return array;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(_rented);
                _rented = null;
            }
        }

        private void Push(scoped ReadOnlySpan<byte> value)
        {
            try
            {
                if (value.Length <= 0)
                {
                    return;
                }

                if (value.TryCopyTo(_buffer.Slice(_pos)))
                {
                    _pos += value.Length;
                    return;
                }

                if (_rented != null)
                {
                    while (true)
                    {
                        var rented = ArrayPool<byte>.Shared.Rent(_rented.Length * 2);
                        try
                        {
                            _rented.AsSpan(0, _pos).CopyTo(rented);
                            ArrayPool<byte>.Shared.Return(_rented);
                            _rented = null;
                        }
                        catch
                        {
                            ArrayPool<byte>.Shared.Return(rented);
                            throw;
                        }

                        _rented = rented;
                        _buffer = _rented;

                        if (value.TryCopyTo(_buffer.Slice(_pos)))
                        {
                            _pos += value.Length;
                            return;
                        }
                    }
                }

                throw new InternalBufferOverflowException();
            }
            catch
            {
                if (_rented is not null)
                {
                    ArrayPool<byte>.Shared.Return(_rented);
                    _rented = null;
                }
                throw;
            }
        }

        private void SpacePush(int length)
        {
            if (length <= 0)
            {
                return;
            }

            var rented = ArrayPool<byte>.Shared.Rent(length);
            try
            {
                var buffer = rented.AsSpan(0, length);
                buffer.Fill((byte)' ');
                Push(buffer);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }

        /// <summary>
        /// Appends a literal string value as UTF-8 encoded bytes to the buffer.<br/>
        /// リテラル文字列値を UTF-8 エンコードされたバイトとしてバッファーに追加します。
        /// </summary>
        /// <param name="value">The string literal to append.<br/>
        /// 追加する文字列リテラル。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">The format string to use for formatting the value.<br/>
        /// 値の書式設定に使用する書式文字列。</param>
        /// <returns><see langword="true" /> if the value was successfully appended; otherwise, <see langword="false" />.<br/>
        /// 値が正常に追加された場合は <see langword="true" />、それ以外は <see langword="false" />。</returns>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool AppendLiteral(string value, int alignment = 0, ReadOnlySpan<char> format = default)
        {
            if (string.IsNullOrEmpty(value)) return true;

            try
            {
                var charLen = value.Length;
                var rented = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(value.Length));
                try
                {
                    if (Encoding.UTF8.TryGetBytes(value, rented, out int bytesWritten))
                    {
                        ReadOnlySpan<byte> utf8text = new ReadOnlySpan<byte>(rented, 0, bytesWritten);

                        // 右詰め
                        if (alignment > 0)
                        {
                            var spaceLen = alignment - charLen;
                            SpacePush(spaceLen);
                            Push(utf8text);
                        }
                        // 左詰め
                        else if (alignment < 0)
                        {
                            var spaceLen = (0 - alignment) - charLen;
                            Push(utf8text);
                            SpacePush(spaceLen);
                        }
                        else
                        {
                            Push(utf8text);
                        }
                        return true;
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(rented);
                }

                throw new InvalidOperationException($"string のフォーマットに失敗しました。");
            }
            catch
            {
                if (_rented != null)
                    ArrayPool<byte>.Shared.Return(_rented!);
                _rented = null;
                throw;
            }
        }

        /// <summary>
        /// Appends a formatted value that implements <see cref="IUtf8SpanFormattable" /> to the buffer.<br/>
        /// <see cref="IUtf8SpanFormattable" /> を実装する書式設定された値をバッファーに追加します。
        /// </summary>
        /// <param name="value">The value to format and append.<br/>
        /// 書式設定して追加する値。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">The format string to use for formatting the value.<br/>
        /// 値の書式設定に使用する書式文字列。</param>
        /// <returns><see langword="true" /> if the value was successfully appended; otherwise, <see langword="false" />.<br/>
        /// 値が正常に追加された場合は <see langword="true" />、それ以外は <see langword="false" />。</returns>
        /// <typeparam name="T">The type of the value to format, which must implement <see cref="IUtf8SpanFormattable" />.<br/>
        /// 書式設定する値の型で、<see cref="IUtf8SpanFormattable" /> を実装している必要があります。</typeparam>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool AppendFormatted<T>(T value, int alignment = 0, ReadOnlySpan<char> format = default) where T : IUtf8SpanFormattable, allows ref struct
        {
            try
            {
                const int MaxBufferSize = 1024 * 1024;
                int size = 128;
                while (size <= MaxBufferSize)
                {
                    var rented = ArrayPool<byte>.Shared.Rent(size);
                    try
                    {
                        if (value.TryFormat(rented, out int bytesWritten, format, null))
                        {
                            ReadOnlySpan<byte> utf8text = new ReadOnlySpan<byte>(rented, 0, bytesWritten);

                            // 右詰め
                            if (alignment > 0)
                            {
                                var charLen = Encoding.UTF8.GetCharCount(utf8text);
                                var spaceLen = alignment - charLen;
                                SpacePush(spaceLen);
                                Push(utf8text);
                            }
                            // 左詰め
                            else if (alignment < 0)
                            {
                                var charLen = Encoding.UTF8.GetCharCount(utf8text);
                                var spaceLen = (0 - alignment) - charLen;
                                Push(utf8text);
                                SpacePush(spaceLen);
                            }
                            else
                            {
                                Push(utf8text);
                            }
                            return true;
                        }
                    }
                    finally
                    {
                        size = rented.Length * 2;
                        ArrayPool<byte>.Shared.Return(rented);
                    }
                }

                throw new InternalBufferOverflowException($"型 '{typeof(T).Name}' のフォーマットに失敗しました。");
            }
            catch
            {
                if(_rented != null)
                    ArrayPool<byte>.Shared.Return(_rented!);
                _rented = null;
                throw;
            }
        }

        /// <summary>
        /// Appends a string value as UTF-8 encoded bytes to the buffer, or skips if null.<br/>
        /// 文字列値を UTF-8 エンコードされたバイトとしてバッファーに追加するか、null の場合はスキップします。
        /// </summary>
        /// <param name="value">The string value to append, or <see langword="null" /> to skip.<br/>
        /// 追加する文字列値、またはスキップするには <see langword="null" />。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">The format string to use for formatting the value.<br/>
        /// 値の書式設定に使用する書式文字列。</param>
        /// <returns><see langword="true" /> if the value was successfully appended or skipped; otherwise, <see langword="false" />.<br/>
        /// 値が正常に追加されたかスキップされた場合は <see langword="true" />、それ以外は <see langword="false" />。</returns>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        /// <exception cref="FormatException"/>
        /// <exception cref="OverflowException"/>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool AppendFormatted(string? value, int alignment = 0, ReadOnlySpan<char> format = default)
        {
            if (value is null) return true;
            return AppendLiteral(value, alignment, format);
        }

        /// <summary>
        /// Appends a character span as UTF-8 encoded bytes to the buffer.<br/>
        /// 文字スパンを UTF-8 エンコードされたバイトとしてバッファーに追加します。
        /// </summary>
        /// <param name="value">The character span to append.<br/>
        /// 追加する文字スパン。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">This parameter is ignored.<br/>
        /// このパラメーターは無視されます。</param>
        /// <returns><see langword="true" /> if the value was successfully appended; otherwise, <see langword="false"/>.<br/>
        /// 値が正常に追加された場合は <see langword="true" />、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="InvalidOperationException">The value could not be encoded as UTF-8.</exception>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, ReadOnlySpan<char> format = default)
        {
            try
            {
                var rented = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(value.Length));
                try
                {
                    if (!Encoding.UTF8.TryGetBytes(value, rented, out int bytesWritten))
                    {
                        throw new InvalidOperationException($"ReadOnlySpan<char> のフォーマットに失敗しました。");
                    }

                    ReadOnlySpan<byte> utf8text = new ReadOnlySpan<byte>(rented, 0, bytesWritten);

                    // 右詰め
                    if (alignment > 0)
                    {
                        SpacePush(alignment - value.Length);
                        Push(utf8text);
                    }
                    // 左詰め
                    else if (alignment < 0)
                    {
                        Push(utf8text);
                        SpacePush((0 - alignment) - value.Length);
                    }
                    else
                    {
                        Push(utf8text);
                    }

                    return true;
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(rented);
                }
            }
            catch
            {
                if (_rented != null)
                    ArrayPool<byte>.Shared.Return(_rented!);
                _rented = null;
                throw;
            }
        }

        /// <summary>
        /// Appends a <see cref="bool" /> value to the buffer as <c>True</c> or <c>False</c>.<br/>
        /// <see cref="bool" /> 値を <c>True</c> または <c>False</c> としてバッファーに追加します。
        /// </summary>
        /// <param name="value">The value to append.<br/>追加する値。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">This parameter is ignored because <see cref="bool" /> has no formats.<br/>
        /// <see cref="bool" /> には書式がないため、このパラメーターは無視されます。</param>
        /// <returns><see langword="true" /> if the value was successfully appended; otherwise, <see langword="false"/>.<br/>
        /// 値が正常に追加された場合は <see langword="true" />、それ以外は <see langword="false"/>。</returns>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool AppendFormatted(bool value, int alignment = 0, ReadOnlySpan<char> format = default)
            => AppendLiteral(value ? "True" : "False", alignment, format);

        /// <summary>
        /// Appends an arbitrary object to the buffer, or skips if <see langword="null" />.<br/>
        /// 任意のオブジェクトをバッファーに追加します。null の場合はスキップします。
        /// </summary>
        /// <param name="value">The value to append, or <see langword="null" /> to skip.<br/>
        /// 追加する値、またはスキップするには <see langword="null" />。</param>
        /// <param name="alignment"><br/>
        /// この値に対して書き込む必要がある最小文字数。 値が負の場合は左揃えを示し、必要な最小値は絶対値です。</param>
        /// <param name="format">The format string passed to <see cref="IFormattable" /> when available.<br/>
        /// 利用可能な場合 <see cref="IFormattable" /> に渡される書式文字列。</param>
        /// <returns><see langword="true" /> if the value was successfully appended or skipped; otherwise, <see langword="false"/><br/>
        /// 値が正常に追加されたかスキップされた場合は <see langword="true" />、それ以外は <see langword="false"/>。</returns>
        /// <remarks>
        /// This is the fallback overload for values that do not implement <see cref="IUtf8SpanFormattable" />,
        /// such as enumerations, boxed nullable value types, and arbitrary reference types. The value is boxed
        /// and rendered through <see cref="object.ToString()" /> or <see cref="IFormattable" />.<br/>
        /// このオーバーロードは <see cref="IUtf8SpanFormattable" /> を実装していない値（列挙体、ボックス化された
        /// Null 許容値型、任意の参照型など）向けの最終手段です。値はボックス化され、
        /// <see cref="object.ToString()" /> または <see cref="IFormattable" /> で文字列化されます。
        /// </remarks>
        /// <exception cref="InternalBufferOverflowException">
        /// The buffer is too small.
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool AppendFormatted(object? value, int alignment = 0, ReadOnlySpan<char> format = default)
        {
            if (value is null)
            {
                return true;
            }

            if (value is IFormattable formattable)
            {
                var text = format.IsEmpty
                    ? formattable.ToString(null, null)
                    : formattable.ToString(format.ToString(), null);
                return AppendLiteral(text ?? string.Empty, alignment, format);
            }

            return AppendLiteral(value.ToString() ?? string.Empty, alignment, format);
        }

    }
}
