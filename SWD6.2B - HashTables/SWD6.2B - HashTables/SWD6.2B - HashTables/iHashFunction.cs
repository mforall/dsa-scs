using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._2B___HashTables
{
    internal interface iHashFunction<K>
    {
        /// <summary>
        /// Returns an index in the range 0 to m-1
        /// based on the key passed as parameter
        /// </summary>
        /// <param name="key">K key to be hashed to an index</param>
        /// <param name="m">int the siz eof the hashTable were the key will be inserted</param>
        /// <returns>int index in the range 0 to m-1 where to store the key</returns>
        int Hash(K key, int m);
    }
}
