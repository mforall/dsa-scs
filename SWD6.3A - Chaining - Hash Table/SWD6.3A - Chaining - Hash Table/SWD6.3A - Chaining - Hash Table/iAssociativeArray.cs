using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Text;

namespace SWD6._2B___HashTables
{
    /// <summary>
    /// ADT defining the behaviours of Hash Tables
    /// </summary>
    internal interface iAssociativeArray<K,V>
    {
        /// <summary>
        /// Inserts a new KeyValuePair in the hash table
        /// </summary>
        /// <param name="key">K unique key associated to a value</param>
        /// <param name="value">V value associated to the given key</param>
        void Insert(K key,V value);

        /// <summary>
        /// Updates the Value for the element with the given Key.
        /// Invalid Keys throw an exception.
        /// </summary>
        /// <param name="key">K unique key associated with the value to update</param>
        /// <param name="updatedValue">V updatedValue taht must replace the current one</param>
        void Update(K key, V updatedValue);

        /// <summary>
        /// Removes the element associated to the given key from the hashTable
        /// and returns its value.  Invalid keys throw an exception
        /// </summary>
        /// <param name="key">K key associated with the element to be removed</param>
        /// <returns>V value of the removed element</returns>
        V Remove(K key);

        /// <summary>
        /// Retrieved the element associated to the given key from the hashTable
        /// and returns its value.  Invalid keys throw an exception
        /// </summary>
        /// <param name="key">K key associated with the element to be retrieved</param>
        /// <returns>V value of the retrieved element</returns>
        V Get(K key);
    }
}
