using System;
using System.Collections.Generic;
using System.Text;

namespace YuuSaku.Text
{
    internal struct Fnv1aHash
    {
        private uint _hash;

        private const uint OffsetBasis = 2166136261u;
        private const uint Prime = 16777619u;

        public void AddBytes(ReadOnlySpan<byte> bytes)
        {
            uint h = _hash ^ OffsetBasis;
            foreach (byte b in bytes)
            {
                h ^= b;
                h *= Prime;
            }
            _hash = h ^ OffsetBasis;
        }

        public int ToHashCode() => (int)(_hash ^ OffsetBasis);
    }
}
