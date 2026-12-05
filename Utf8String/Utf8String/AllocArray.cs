// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace YuuSaku.Text
{
    internal ref struct AllocChars : IDisposable
    {
        public const int CharsStackAllocLength = 1024 / sizeof(char);
        private const int CharsPoolSharedThreshold = 1024 * 1024 / sizeof(char);

        public Span<char> Span { get; private set; }
        private char[]? _arrayPool = null;
        private Span<char> _native = default;

        public AllocChars(int length, Span<char> stackBuffer)
        {
            if (CharsPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                Span = stackBuffer;
            }

            Span = Span.Slice(0, length);
        }

        public AllocChars(int length)
        {
            if (CharsPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }

            Span = Span.Slice(0, length);
        }

        public void Dispose()
        {
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }
            if (_arrayPool != null)
            {
                ArrayPool<char>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }
            Span = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<char> AllocNativeMemory(int size)
        {
            void* ptr = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size * sizeof(char));
            return new Span<char>(ptr, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<char> span)
        {
            ref char firstElement = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(span);
            char* ptr = (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref firstElement);
            System.Runtime.InteropServices.NativeMemory.Free(ptr);
        }
    }

    internal ref struct AllocBytes : IDisposable
    {
        public const int BytesStackAllocLength = 1024 / sizeof(byte);
        private const int BytesPoolSharedThreshold = 1024 * 1024 / sizeof(byte);

        public Span<byte> Span { get; private set; }
        private byte[]? _arrayPool = null;
        private Span<byte> _native = default;

        public AllocBytes(int length, Span<byte> stackBuffer)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                Span = stackBuffer;
            }

            Span = Span.Slice(0, length);
        }

        public AllocBytes(int length)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }

            Span = Span.Slice(0, length);
        }

        public void Dispose()
        {
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }
            if (_arrayPool != null)
            {
                ArrayPool<byte>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }
            Span = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<byte> AllocNativeMemory(int size)
        {
            void* ptr = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size * sizeof(byte));
            return new Span<byte>(ptr, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<byte> span)
        {
            ref byte firstElement = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(span);
            byte* ptr = (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref firstElement);
            System.Runtime.InteropServices.NativeMemory.Free(ptr);
        }
    }

    internal ref struct AllocInts : IDisposable
    {
        public const int BytesStackAllocLength = 1024 / sizeof(int);
        private const int BytesPoolSharedThreshold = 1024 * 1024 / sizeof(int);

        public Span<int> Span { get; private set; }
        private int[]? _arrayPool = null;
        private Span<int> _native = default;

        public AllocInts(int length, Span<int> stackBuffer)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                _arrayPool = ArrayPool<int>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                Span = stackBuffer;
            }

            Span = Span.Slice(0, length);
        }

        public AllocInts(int length)
        {
            if (BytesPoolSharedThreshold < length)
            {
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                _arrayPool = ArrayPool<int>.Shared.Rent(length);
                Span = _arrayPool;
            }

            Span = Span.Slice(0, length);
        }

        public void Dispose()
        {
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }
            if (_arrayPool != null)
            {
                ArrayPool<int>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }
            Span = default;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<int> AllocNativeMemory(int size)
        {
            void* ptr = System.Runtime.InteropServices.NativeMemory.Alloc((nuint)size * sizeof(int));
            return new Span<int>(ptr, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<int> span)
        {
            ref int firstElement = ref System.Runtime.InteropServices.MemoryMarshal.GetReference(span);
            int* ptr = (int*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref firstElement);
            System.Runtime.InteropServices.NativeMemory.Free(ptr);
        }
    }
}
