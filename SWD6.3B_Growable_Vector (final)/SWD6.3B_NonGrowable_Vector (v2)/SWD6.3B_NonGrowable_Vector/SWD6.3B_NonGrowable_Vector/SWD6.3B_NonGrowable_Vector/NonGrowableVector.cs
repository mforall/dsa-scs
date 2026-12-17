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
        protected T[] vectorElements;
        protected int countOfElements = 0;

        public NonGrowableVector(int maxCapacity)
        {
            this.vectorElements = new T[maxCapacity];
        }

        public virtual void InsertElementAtRank(int index, T newElement)
        {
            //Check if the vector is full
            if(Size() == this.vectorElements.Length)
            {
                throw new InvalidOperationException("Cannot Insert in Full Vector");
            }

            //Check if the rank is valid
            if (index >= 0 && index <= Size())
            {
                //Check if insertion is at the next free location
                if(index == Size())
                {
                    this.vectorElements[index] = newElement;
                }
                else
                {
                    //Shift all elements 1 position back
                    for(int i = Size()-1; i>=index; i--)
                    {
                        this.vectorElements[i + 1] = this.vectorElements[i]; 
                    }
                    //Insert the new element at the required index
                    this.vectorElements[index] = newElement;
                }

                this.countOfElements++;
            }
            else
            {
                throw new InvalidOperationException("Cannot Insert in Invalid Index");
            }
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
