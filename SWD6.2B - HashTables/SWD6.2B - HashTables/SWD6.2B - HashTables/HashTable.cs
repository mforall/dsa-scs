using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._2B___HashTables
{
    internal class HashTable<K, V> : iAssociativeArray<K, V>
    {
        private KeyValuePair<K, V>[] items = new KeyValuePair<K, V>[10];

        public void Insert(K key, V value)
        {
            //Check that the key is valid i.e. not null & not duplicate
            if (key != null)
            {
                //Create a new KeyValuePair based on the parameters given
                KeyValuePair<K, V> item = new KeyValuePair<K, V>(key,value); 
                
                //Relate the key to an index in the array items
              

                //if the index is free
                //Insert KeyValuePair in items array at index
                //else
                //Collsion has occured - HANDLE IT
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
