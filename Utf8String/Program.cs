
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace Utf8String.Tests
{
    using System.Buffers;
    using YuuSaku.Text;

    class Program
    {
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentThread();

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool QueryThreadCycleTime(IntPtr threadHandle, out ulong cycleTime);

        ref struct AA
        {
            private readonly Utf8StringSpan _value;
            private readonly Utf8StringSpanStringSplitEnumerable e1;
            private readonly Utf8StringSpanStringSplitEnumerable.Enumerator e2;

            public AA(Utf8StringSpan value)
            {
                _value = value.Trim(""u8);
                e1 = value.Split(""u8);
                e2 = e1.GetEnumerator();
                _value = e2.Current;
                _value = value.TrimPrefix(""u8);
                _value = _value.PadLeft(1);
            }
        }

        static void Main(string[] args)
        {
            PerformanceString();
            PerformanceUtf8();
        }

        static void PerformanceString()
        {
            var input = new char[1024 * 1024];
            var values = new char[5];
            var sum = 0;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < 1024; i++)
            {
                Random.Shared.NextBytes(MemoryMarshal.Cast<char, byte>(new Span<char>(input)));
                Random.Shared.NextBytes(MemoryMarshal.Cast<char, byte>(new Span<char>(values)));
                var sep = SearchValues.Create(values);

                foreach (var sub in input.SplitAny(sep))
                {
                    sum += sub.End.Value;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms       {sum}");
        }

        static void PerformanceUtf8()
        {
            var input = new byte[32];
            var span = new Utf8StringSpan(input);
            var values = new byte[16];
            var strings = new Utf8StringMemory[4];
            var sum = 0;
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            for (int i = 0; i < 1024 * 1024; i++)
            {
                Random.Shared.NextBytes(input);
                Random.Shared.NextBytes(values);

                var sep = new Utf8SearchValues(values);

                foreach (var sub in span.SplitAny(sep))
                {
                    sum += sub.Length;
                }
            }

            stopwatch.Stop();
            Console.WriteLine($"Elapsed time: {stopwatch.ElapsedMilliseconds} ms       {sum}");
        }

        [SkipLocalsInit]
        internal static int IndexOfAny(ReadOnlySpan<byte> source, ReadOnlySpan<byte> searchValues, Span<bool> resultValues)
        {
            resultValues.Clear();

            var buffer = (stackalloc byte[16]);
            var chunkCount = (searchValues.Length + 7) / 8;

            for (int j = 0; j < source.Length; j++)
            {
                var match = false;
                var target = Vector128.Create(source[j]);
                for (int chunkIndex = 0; chunkIndex < chunkCount; chunkIndex++)
                {
                    var remainingCount = Math.Min(16, searchValues.Length - chunkIndex * 16);

                    searchValues.Slice(chunkIndex * 16, remainingCount).CopyTo(buffer);

                    var ans = Vector128.Equals(Vector128.LoadUnsafe(in buffer[0]), target);

                    if (!Vector128.EqualsAll(ans, Vector128<byte>.Zero))
                    {
                        for (int k = 0; k < remainingCount; k++)
                        {
                            resultValues[chunkIndex * 16 + k] = ans.GetElement(k) != 0 ? true : false;
                        }
                        match = true;
                    }
                }
                if (match) return j;
            }

            return -1;
        }

    }
}
