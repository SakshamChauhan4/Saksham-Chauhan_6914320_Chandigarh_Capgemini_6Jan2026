// See https://aka.ms/new-console-template for more information
using System;

class CountOccurrences
{
    static int Count(int[] arr, int size, int search)
    {
        if (size < 0)
            return -2;

        if (search < 0)
            return -3;

        int count = 0;

        for (int i = 0; i < size; i++)
        {
            if (arr[i] < 0)
                return -1;

            if (arr[i] == search)
                count++;
        }
        return count;
    }

    static void Main()
    {
        int[] arr = { 1, 2, 2, 3, 3 };
        int size = 5;
        int search = 2;

        int result = Count(arr, size, search);
        Console.WriteLine(result);
    }
}

