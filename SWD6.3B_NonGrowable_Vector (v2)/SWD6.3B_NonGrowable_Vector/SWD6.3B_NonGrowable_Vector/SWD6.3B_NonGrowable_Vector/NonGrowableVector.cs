using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_NonGrowable_Vector
{
    /// <summary>
    /// Data structure representing a non-growable array based 
    /// vector with a fixed size
    /// </summary>
    internal class NonGrowableVector<T>:iVector<T>
    {
        private T[] vectorElements;
        private int countOfElements = 0;

        public NonGrowableVector(int maxCapacity)
        {
            this.vectorElements = new T[maxCapacity];
        }

        public void InsertElementAtRank(int index, T newElement)
        {
            this.countOfElements++;
            throw new NotImplementedException();
        }

        public bool IsEmpty()
        {
            if (this.countOfElements == 0)
                return true;
            else
                return false;
        }

        public T RemoveElementAtRank(int index)
        {
            this.countOfElements--;
            throw new NotImplementedException();
        }

        public int Size()
        {
            return this.countOfElements;
        }

        public void ReplaceElementAtRank(int index, T updatedElement)
        {
            if (index >= 0 && index < Size())
                this.vectorElements[index] = updatedElement;
            else
                throw new IndexOutOfRangeException("Invalid Rank");
        }

        public T GetElementAtRank(int index)
        {
            if(index>=0 && index<Size())
                return this.vectorElements[index];
            else
                throw new IndexOutOfRangeException("Invalid Rank");
        }
    }
}
