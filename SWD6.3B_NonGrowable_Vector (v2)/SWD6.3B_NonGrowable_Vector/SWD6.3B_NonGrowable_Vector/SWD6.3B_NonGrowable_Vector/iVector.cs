using System;
using System.Collections.Generic;
using System.Text;

namespace SWD6._3B_NonGrowable_Vector
{
    /// <summary>
    /// Abstract Data Type (ADT) defining the behaviours 
    /// of a Vector Data Structure
    /// </summary>
    internal interface iVector<T>
    {
        int Size();
        bool IsEmpty();
        T GetElementAtRank(int index);
        void ReplaceElementAtRank(int index, T updatedElement);
        void InsertElementAtRank(int index, T newElement);
        T RemoveElementAtRank(int index);
    }
}
