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
                //Check if the key is unique by attempting to retrieve it's value using Get()
                try
                {
                    Get(key); //if this operation executes successfully, the key is already there!
                    throw new InvalidOperationException("Duplicate Key"); //stop the method by throwing an exception
                }
                catch (Exception e)
                {
                    //Check which exception was thrown, if it was one for a duplicate key, exit the method
                    if(e.Message.Equals("Duplicate Key"))
                        return;
                }


                //Check if the hash table has become too full
                if(getLoadFactor() > 0.6)
                {
                    grow_rehash();
                }

                //Create a new KeyValuePair based on the parameters given
                KeyValuePair<K, V> item = new KeyValuePair<K, V>(key,value);

                //Relate the key to an index in the array items
                int original_index = hashFunction.Hash(key, items.Length);

                //if the index is free
                if (items[original_index]==null)
                {
                    //Insert KeyValuePair in items array at index
                    items[original_index] = item;
                    this.ItemCounter++;
                }
                else
                {
                    //Collsion has occured - HANDLE IT USING SIMPLE LINEAR PROBING
                    for(int probed_Index=original_index+1;probed_Index<items.Length ; probed_Index++)
                    {
                        //Check if the prpbed index is free
                        if (items[probed_Index] == null)
                        {
                            //Insert KeyValuePair in items array at the free probed index
                            items[probed_Index] = item;
                            this.ItemCounter++;

                            //Stop the insertion operation (exit method) as the key value pair has found its place
                            return;
                        }
                    }
                      
                    //Code is only reachable if the loop runs it's full course without being interrupted
                    //This means that the looped stopped as the probed_Index was no longer < items.length
                    //If this happened, none of th eindexes probed were free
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
            //Check that the key is not null
                // Retrieve the index where the key should be stored using the hash function
                // if items[index] has a value and items[index].Value.Key is equal to key
                //      item found - return items[index].Value.Value
                //else if items[index] has no value i.e. it is null
                //      key is cannot be found - throw an exception
                //else if items[index] has a value but the key stored there doesn't match the one passed as parameter
                //      Check the next free location until you reach the end of the hash table or a null location,
                //              if the key matches the one passed as parameter, item found -- return value of the element at this index
                //       if the loop ends and we did not find a matching key, the key is not there, throw an exception
            //else
                //throw an exception
            throw new NotImplementedException(); //-->Remove when above code is implemented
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
