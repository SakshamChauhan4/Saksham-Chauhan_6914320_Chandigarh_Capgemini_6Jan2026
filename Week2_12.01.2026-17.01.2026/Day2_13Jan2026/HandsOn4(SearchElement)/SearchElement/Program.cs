using System;

class SearchElement
{
    static int Search(int[] arr, int size, int search)
    {
        if (size < 0)
            return -2;

        for (int i = 0; i < size; i++)
        {
            if (arr[i] < 0)
                return -1;

            if (arr[i] == search)
                return 1;
        }

        return -3;
    }

    static void Main()
    {
        int[] arr = { 4, 6, 8, 2 };
        int size = arr.Length;
        int search = 8;

        int result = Search(arr, size, search);
        Console.WriteLine(result);
    }
}
