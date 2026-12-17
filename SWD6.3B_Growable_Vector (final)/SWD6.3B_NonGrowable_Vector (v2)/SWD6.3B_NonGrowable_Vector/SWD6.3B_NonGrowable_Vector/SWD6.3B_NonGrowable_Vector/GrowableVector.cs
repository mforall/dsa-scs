using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_NonGrowable_Vector
{
    internal class GrowableVector<T> : NonGrowableVector<T>
    {
        public GrowableVector(int initialCapacity) : base(initialCapacity)
        {
        }

        public override void InsertElementAtRank(int index, T newElement)
        {
            //Check if the vector is full
            if (Size() == this.vectorElements.Length)
            {
                grow();
            }

            base.InsertElementAtRank(index, newElement);
        }

        private void grow()
        {
            //Create an array which is larger than the current vector_elements array
            // T[] grownVectorArray = new T[this.vectorElements.Length+1]; //Incremental Strategy +1
            T[] grownVectorArray = new T[this.vectorElements.Length*2]; //Doubling Strategy

            //Copy all elements in the vector array into the larger array
            Array.Copy(vectorElements, grownVectorArray, Size());

            //Update pointers so that vector_array points to the larger array
            this.vectorElements = grownVectorArray;
        }
    }
}
