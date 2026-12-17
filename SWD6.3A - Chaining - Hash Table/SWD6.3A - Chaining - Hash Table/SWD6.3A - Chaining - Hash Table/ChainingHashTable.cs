using SWD6._2B___HashTables;
using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3A___Chaining___Hash_Table
{
    /// <summary>
    /// Hash Table that handles collisions using chaining and assigns indexes to keys 
    /// using Murmur Hash
    /// </summary>
    /// <typeparam name="K">Key datatype</typeparam>
    /// <typeparam name="V">Value datatype</typeparam>
    internal class ChainingHashTable<K, V> : iAssociativeArray<K, V>
    {
        private iHashFunction<K> hashFunc = new MurmurHash<K>();

        private List<KeyValuePair<K, V>>[] items = new List<KeyValuePair<K, V>>[10];

        private int usedIndexCount = 0;
        public int ItemCount { get; private set; }


        private double GetLoadFactor()
        {
            return usedIndexCount / (double)items.Length;
        }


        private void grow_rehash()
        {
            //Keep track of the current (old) items array using a pointer
            List<KeyValuePair<K, V>>[] _items = items;

            //Create a larger items array
            List<KeyValuePair<K, V>>[] larger_items = new List<KeyValuePair<K, V>>[_items.Length * 2];

            //Update pointers to that items points to the larger array
            this.items = larger_items;

            //Re-Insert each KeyValuePair in each list in _items into the updated (larger) items array
            for(int i = 0; i <_items.Length;i++)
            {
                //Check that there is something to re-Insert at the current
                if (_items[i]!=null)
                {
                    //Go through each element in the list at the current index
                    foreach(KeyValuePair<K,V> currentItem in _items[i])
                    {
                        //Re-Insert the current element into the larger items array
                        Insert(currentItem.Key, currentItem.Value);
                    }
                }
            }

        }

        public void Insert(K key, V value)
        {
            //Check that the key is not null
            if(key!=null)
            {
                //Check if it is duplicate
                try
                {
                    //Get the Key
                    Get(key);

                    //Throw an exception
                    throw new InvalidOperationException("Cannot Insert Duplicate Key");
                }
                catch (Exception e)
                {
                    //Check if the exception message was due to a duplicate key
                    if (e.Message.Equals("Cannot Insert Duplicate Key"))
                    {
                        return;
                    }
                    else
                    {
                        //0. Check if if the hash table is too full
                        if(GetLoadFactor()>0.99)
                        {
                            grow_rehash();
                        }


                        //1. Get the index where the key should be
                        int index = hashFunc.Hash(key, items.Length);

                        //2. Check if a list at that index has been initialized
                        if (items[index] == null)
                        {
                            items[index] = new List<KeyValuePair<K, V>>();
                            usedIndexCount++;
                        }

                        //3. Add a new key & value pair object to that index
                        items[index].Add(new KeyValuePair<K, V>(key, value));

                        //4.  Increment the item count
                        this.ItemCount++;

                    }
                }

            }
            else
            {
                throw new InvalidOperationException("Cannot Insert NULL Key");
            }
        }

        public V Get(K key)
        {
            //Check that the key is not null
            if(key == null)
            {
                throw new InvalidOperationException("Cannot Get a NULL Key");
            }
            else
            {
                //Get the index where the key should be stored
                int index = hashFunc.Hash(key, items.Length);

                //Check if the key was potentially inserted
                if(items[index] == null || items[index].Count==0)
                {
                    throw new InvalidOperationException($"Key {key} not found");
                }
                else
                {
                    //Search the list for the given key
                    foreach(KeyValuePair<K,V> currentItem in items[index])
                    {
                        if(currentItem.Key.Equals(key))
                        {
                            return currentItem.Value;
                        }
                    }

                    //If this code is reached and all items in the list have been checked
                    // without finding a matching key, then the key is invalid
                    throw new InvalidOperationException($"Key {key} not found");
                }
            }
        }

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
