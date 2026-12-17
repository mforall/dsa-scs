using System;

class AmortizedAnalysisDemo
{
    static void Main()
    {
        int capacity = 1;
        int size = 0;
        int[] backingArray = new int[capacity];
        int totalCost = 0;

        int totalOperations = 16; // Number of insertions to demonstrate resizing

        Console.WriteLine("Operation | Element | Cost (Ops) | Total Cost | Array Capacity");
        Console.WriteLine(new string('-', 60));

        for (int i = 1; i <= totalOperations; i++)
        {
            int operationCost = 1; // Standard insertion cost

            // If the array is full, double its capacity and copy elements
            if (size == capacity)
            {
                capacity *= 2;
                int[] newArray = new int[capacity];
                
                // Copy old elements (each copy adds to the cost of this specific operation)
                for (int j = 0; j < size; j++)
                {
                    newArray[j] = backingArray[j];
                    operationCost++; 
                }
                backingArray = newArray;
            }

            backingArray[size++] = i;
            totalCost += operationCost;

            Console.WriteLine($"Insert {i,2}    |   {i,3}   |     {operationCost,2}     |    {totalCost,3}     |       {capacity,2}");
        }

        double amortizedCost = (double)totalCost / totalOperations;
        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"Total Cost for {totalOperations} operations: {totalCost}");
        Console.WriteLine($"Amortized Cost per operation: {amortizedCost:F2} (effectively O(1))");
    }
}