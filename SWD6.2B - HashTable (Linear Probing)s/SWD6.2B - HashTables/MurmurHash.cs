using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._2B___HashTables
{
    internal class MurmurHash<K> : iHashFunction<K>
    {
        public int Hash(K key, int m)
        {
            uint h = (uint)key.GetHashCode();
            h ^= h >> 16;
            h *= 0x85ebca6b;
            h ^= h >> 13;
            h *= 0xc2b2ae35;
            h ^= h >> 16;
            return (int)(h % m);
        }
    }
}
