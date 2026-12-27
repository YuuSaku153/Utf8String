// Copyright (c) 2026 Yuuya Sakurai
// SPDX-License-Identifier: MIT
// See LICENSE file in the project root for full license information.
// このソースコードは、プロジェクトのルートディレクトリにある
// LICENSE ファイルの条件の下で公開されています。

using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace YuuSaku.Text
{
    /// <summary>
    /// Manages character buffer allocation with automatic memory strategy selection.
    /// Allocates from stack (small), ArrayPool (medium), or native memory (large).
    /// Thresholds: stack &lt; 1MB &lt; ArrayPool &lt; native memory
    /// </summary>
    internal ref struct CharsAllocator : IDisposable
    {
        /// <summary>Stack allocation threshold: 512 chars </summary>
        public const int CharsStackAllocLength = 512 / sizeof(char);

        /// <summary>ArrayPool vs native memory threshold: 1MB worth of chars</summary>
        private const int CharsPoolSharedThreshold = 1024 * 1024 / sizeof(char);

        /// <summary>The allocated character buffer</summary>
        public Span<char> Span { get; private set; }

        /// <summary>ArrayPool handle for returning borrowed arrays</summary>
        private char[]? _arrayPool = null;

        /// <summary>Native memory handle for freeing</summary>
        private Span<char> _native = default;

        /// <summary>
        /// Allocates character buffer with optional stack hint.
        /// Strategy: use stack if sufficient, else ArrayPool, else native memory.
        /// </summary>
        /// <param name="length">Number of characters to allocate</param>
        /// <param name="stackBuffer">Stack buffer hint (used if large enough)</param>
        public CharsAllocator(int length, Span<char> stackBuffer)
        {
            if (length < CharsStackAllocLength)
            {
                // Small allocation: use provided stack buffer
                Span = stackBuffer;
            }
            if (length < CharsPoolSharedThreshold)
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Allocates character buffer without stack hint.
        /// Strategy: ArrayPool for medium, native memory for large.
        /// </summary>
        /// <param name="length">Number of characters to allocate</param>
        public CharsAllocator(int length)
        {
            if (length > CharsPoolSharedThreshold)
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<char>.Shared.Rent(length);
                Span = _arrayPool;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Frees all allocated resources. Returns ArrayPool arrays, frees native memory.
        /// </summary>
        public void Dispose()
        {
            // Free native memory if allocated
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }

            // Return ArrayPool array if borrowed
            if (_arrayPool != null)
            {
                ArrayPool<char>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }

            // Reset span
            Span = default;
        }

        /// <summary>Allocates native memory for characters (unmanaged heap).</summary>
        /// <param name="size">Number of characters to allocate</param>
        /// <returns>Span pointing to allocated native memory</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<char> AllocNativeMemory(int size)
        {
            void* ptr = NativeMemory.Alloc((nuint)size * sizeof(char));
            return new Span<char>(ptr, size);
        }

        /// <summary>Frees native memory allocated by AllocNativeMemory.</summary>
        /// <param name="span">Span to free (must point to native memory)</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<char> span)
        {
            ref char firstElement = ref MemoryMarshal.GetReference(span);
            char* ptr = (char*)Unsafe.AsPointer(ref firstElement);
            NativeMemory.Free(ptr);
        }
    }

    internal ref struct BytesAllocator : IDisposable
    {
        /// <summary>Stack allocation threshold: 512 bytes </summary>
        public const int BytesStackAllocLength = 512 / sizeof(byte);

        /// <summary>ArrayPool vs native memory threshold: 1MB worth of chars</summary>
        private const int BytesPoolSharedThreshold = 1024 * 1024 / sizeof(byte);

        public Span<byte> Span { get; private set; }
        private byte[]? _arrayPool = null;
        private Span<byte> _native = default;

        /// <summary>
        /// Allocates byte buffer with optional stack hint.
        /// Strategy: use stack if sufficient, else ArrayPool, else native memory.
        /// </summary>
        /// <param name="length">Number of bytes to allocate</param>
        /// <param name="stackBuffer">Stack buffer hint (used if large enough)</param>
        public BytesAllocator(int length, Span<byte> stackBuffer)
        {
            if (length < BytesStackAllocLength)
            {
                // Small allocation: use provided stack buffer
                Span = stackBuffer;
            }
            else if (length < BytesPoolSharedThreshold)
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Allocates byte buffer without stack hint.
        /// Strategy: ArrayPool for medium, native memory for large.
        /// </summary>
        /// <param name="length">Number of bytes to allocate</param>
        public BytesAllocator(int length)
        {
            if (length > BytesPoolSharedThreshold)
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<byte>.Shared.Rent(length);
                Span = _arrayPool;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Frees all allocated resources. Returns ArrayPool arrays, frees native memory.
        /// </summary>
        public void Dispose()
        {
            // Free native memory if allocated
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }

            // Return ArrayPool array if borrowed
            if (_arrayPool != null)
            {
                ArrayPool<byte>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }

            // Reset span
            Span = default;
        }

        /// <summary>Allocates native memory for bytes (unmanaged heap).</summary>
        /// <param name="size">Number of bytes to allocate</param>
        /// <returns>Span pointing to allocated native memory</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<byte> AllocNativeMemory(int size)
        {
            void* ptr = NativeMemory.Alloc((nuint)size * sizeof(byte));
            return new Span<byte>(ptr, size);
        }

        /// <summary>Frees native memory allocated by AllocNativeMemory.</summary>
        /// <param name="span">Span to free (must point to native memory)</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<byte> span)
        {
            ref byte firstElement = ref MemoryMarshal.GetReference(span);
            byte* ptr = (byte*)Unsafe.AsPointer(ref firstElement);
            NativeMemory.Free(ptr);
        }
    }

    /// <summary>
    /// Manages integer buffer allocation with automatic memory strategy selection.
    /// Allocates from stack (small), ArrayPool (medium), or native memory (large).
    /// Thresholds: stack &lt; 1MB &lt; ArrayPool &lt; native memory
    /// </summary>
    internal ref struct IntsAllocator : IDisposable
    {
        /// <summary>Stack allocation threshold: 512 ints </summary>
        public const int IntsStackAllocLength = 512 / sizeof(int);

        /// <summary>ArrayPool vs native memory threshold: 1MB worth of ints</summary>
        private const int IntsPoolSharedThreshold = 1024 * 1024 / sizeof(int);

        /// <summary>The allocated integer buffer</summary>
        public Span<int> Span { get; private set; }

        /// <summary>ArrayPool handle for returning borrowed arrays</summary>
        private int[]? _arrayPool = null;

        /// <summary>Native memory handle for freeing</summary>
        private Span<int> _native = default;

        /// <summary>
        /// Allocates integer buffer with optional stack hint.
        /// Strategy: use stack if sufficient, else ArrayPool, else native memory.
        /// </summary>
        /// <param name="length">Number of integers to allocate</param>
        /// <param name="stackBuffer">Stack buffer hint (used if large enough)</param>
        public IntsAllocator(int length, Span<int> stackBuffer)
        {
            if (length > IntsPoolSharedThreshold)
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else if (stackBuffer.Length < length)
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<int>.Shared.Rent(length);
                Span = _arrayPool;
            }
            else
            {
                // Small allocation: use provided stack buffer
                Span = stackBuffer;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Allocates integer buffer without stack hint.
        /// Strategy: ArrayPool for medium, native memory for large.
        /// </summary>
        /// <param name="length">Number of integers to allocate</param>
        public IntsAllocator(int length)
        {
            if (length > IntsPoolSharedThreshold)
            {
                // Large allocation: use native memory
                _native = AllocNativeMemory(length);
                Span = _native;
            }
            else
            {
                // Medium allocation: use ArrayPool
                _arrayPool = ArrayPool<int>.Shared.Rent(length);
                Span = _arrayPool;
            }

            // Ensure Span is exactly the requested length
            Span = Span.Slice(0, length);
        }

        /// <summary>
        /// Frees all allocated resources. Returns ArrayPool arrays, frees native memory.
        /// </summary>
        public void Dispose()
        {
            // Free native memory if allocated
            if (!_native.IsEmpty)
            {
                FreeNativeMemory(_native);
                _native = default;
            }

            // Return ArrayPool array if borrowed
            if (_arrayPool != null)
            {
                ArrayPool<int>.Shared.Return(_arrayPool);
                _arrayPool = null;
            }

            // Reset span
            Span = default;
        }

        /// <summary>Allocates native memory for integers (unmanaged heap).</summary>
        /// <param name="size">Number of integers to allocate</param>
        /// <returns>Span pointing to allocated native memory</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe Span<int> AllocNativeMemory(int size)
        {
            void* ptr = NativeMemory.Alloc((nuint)size * sizeof(int));
            return new Span<int>(ptr, size);
        }

        /// <summary>Frees native memory allocated by AllocNativeMemory.</summary>
        /// <param name="span">Span to free (must point to native memory)</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static unsafe void FreeNativeMemory(Span<int> span)
        {
            ref int firstElement = ref MemoryMarshal.GetReference(span);
            int* ptr = (int*)Unsafe.AsPointer(ref firstElement);
            NativeMemory.Free(ptr);
        }
    }
}
