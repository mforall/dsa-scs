using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._2B___HashTables
{
    internal class HashTable<K, V> : iAssociativeArray<K, V>
    {
        //PLEASE DO NOT FORGET THE ? :')
        private KeyValuePair<K, V>?[] items = new KeyValuePair<K, V>?[10];
        private iHashFunction<K> hashFunction;
        public int CollisionCounter { get; private set; }

        public HashTable(iHashFunction<K> chosenHashFunc)
        {
            this.hashFunction = chosenHashFunc;
        }

        public void Insert(K key, V value)
        {
            //Check that the key is valid i.e. not null & not duplicate
            if (key != null)
            {
                //Create a new KeyValuePair based on the parameters given
                KeyValuePair<K, V> item = new KeyValuePair<K, V>(key,value);

                //Relate the key to an index in the array items
                int index = hashFunction.Hash(key, items.Length);

                //if the index is free
                if (items[index]==null)
                {
                    //Insert KeyValuePair in items array at index
                    items[index] = item;
                }
                else
                {
                    //Collsion has occured - HANDLE IT
                    this.CollisionCounter++;
                }
            }
            else
                throw new InvalidOperationException("NULL or DUPLICATE KEY");
        }
        
        public V Get(K key)
        {
            throw new NotImplementedException();
        }

        //ToDo : Implement at home

        public V Remove(K key)
        {
            throw new NotImplementedException();
        }

        public void Update(K key, V updatedValue)
        {
            throw new NotImplementedException();
        }
    }
}
