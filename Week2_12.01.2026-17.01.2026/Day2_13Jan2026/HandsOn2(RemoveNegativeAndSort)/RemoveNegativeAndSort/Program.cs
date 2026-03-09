// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class RemoveNegativeAndSort
{
    static int[] Process(int[] arr, int size)
    {
        if (size < 0)
            return new int[] { -1 };

        List<int> list = new List<int>();

        for (int i = 0; i < size; i++)
        {
            if (arr[i] >= 0)
                list.Add(arr[i]);
        }

        list.Sort();
        return list.ToArray();
    }

    static void Main()
    {
        int[] arr = { -2, 4, 1, -3, 5 };
        int size = arr.Length;

        int[] result = Process(arr, size);

        foreach (int i in result)
            Console.Write(i + " ");
    }
}

