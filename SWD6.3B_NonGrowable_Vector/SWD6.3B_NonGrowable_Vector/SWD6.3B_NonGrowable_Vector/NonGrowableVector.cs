using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_NonGrowable_Vector
{
    /// <summary>
    /// Data structure representing a non-growable array based 
    /// vector with a fixed size
    /// </summary>
    internal class NonGrowableVector<T>
    {
        private T[] vectorElements;

        public NonGrowableVector(int maxCapacity)
        {
            this.vectorElements = new T[maxCapacity];
        }
    }
}
