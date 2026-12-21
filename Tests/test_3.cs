using System;

class Program
{
    static void Fill(int[] arr)
    {
        Random rnd = new Random();

        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(-100, 101);
        }
    }

    static void Print(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }

        Console.WriteLine();
    }

    static void SearchAndSwap(int[] arr)
    {
        int min = -1;
        int max = -1;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > 0)
            {
                if (min == -1 || arr[i] < arr[min])
                    min = i;

                if (max == -1 || arr[i] > arr[max])
                    max = i;
            }
        }

        if (min != -1 && max != -1)
        {
            int temp = arr[min];
            arr[min] = arr[max];
            arr[max] = temp;
        }
    }

    static void Main()
    {
        Console.Write("Введите длину массива: ");
        int n = int.Parse(Console.ReadLine());

        int[] arr = new int[n];

        Fill(arr);
        Print(arr);
        SearchAndSwap(arr);
        Print(arr);
    }
}