using System;

class HalfAscendingHalfDescending
{
    static int[] SortArray(int[] arr, int size)
    {
        if (size < 0)
            return new int[] { -1 };

        int mid = size / 2;

        Array.Sort(arr, 0, mid);               // First half ascending
        Array.Sort(arr, mid, size - mid);      // Second half ascending
        Array.Reverse(arr, mid, size - mid);   // Second half descending

        return arr;
    }

    static void Main()
    {
        int[] arr = { 9, 3, 5, 1, 8, 6 };
        int size = arr.Length;

        int[] result = SortArray(arr, size);

        foreach (int i in result)
            Console.Write(i + " ");
    }
}

