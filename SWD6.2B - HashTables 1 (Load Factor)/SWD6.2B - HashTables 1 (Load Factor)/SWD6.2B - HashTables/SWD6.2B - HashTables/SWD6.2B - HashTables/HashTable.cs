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
        public int ItemCounter { get; private set; }

        public HashTable(iHashFunction<K> chosenHashFunc)
        {
            this.hashFunction = chosenHashFunc;
        }

        public void Insert(K key, V value)
        {
            //Check that the key is valid i.e. not null & not duplicate
            if (key != null)
            {
                //Check if the hash table has become too full
                if(getLoadFactor() > 0.6)
                {
                    grow_rehash();
                }

                //Create a new KeyValuePair based on the parameters given
                KeyValuePair<K, V> item = new KeyValuePair<K, V>(key,value);

                //Relate the key to an index in the array items
                int index = hashFunction.Hash(key, items.Length);

                //if the index is free
                if (items[index]==null)
                {
                    //Insert KeyValuePair in items array at index
                    items[index] = item;
                    this.ItemCounter++;
                }
                else
                {
                    //Collsion has occured - HANDLE IT
                    grow_rehash();
                    Insert(key, value);
                }
            }
            else
                throw new InvalidOperationException("NULL or DUPLICATE KEY");
        }

        private double getLoadFactor()
        {
            return this.ItemCounter / (double)this.items.Length;
        }

        private void grow_rehash()
        {
            //Reset the item counter to 0
            this.ItemCounter = 0;

            //Get a pointer to the current items array to keep track of it
            KeyValuePair<K, V>?[] old_array = this.items;

            //Create an array 2x the size of the current one
            KeyValuePair<K, V>?[] larger_array = new KeyValuePair<K, V>?[items.Length*2];

            //Update the items pointer to point to the new larger array
            this.items = larger_array;

            //Re-Insert (re-hash) all elements in the current array into the larger one
            for(int i =0; i<old_array.Length;i++)
            {
                if (old_array[i].HasValue)
                {
                    K key = old_array[i].Value.Key;
                    V val = old_array[i].Value.Value;
                    Insert(key, val);
                }
            }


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
