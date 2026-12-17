using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._2B___HashTables
{
    internal class DivisionalHashFunction<K> : iHashFunction<K>
    {
        public int Hash(K key, int m)
        {
            return Math.Abs(key.GetHashCode()) % m;
        }
    }
}
