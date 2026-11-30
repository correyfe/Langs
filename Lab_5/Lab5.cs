using System;

//Реализовать действия над массивами.

class Program
{
    static void Main()
    {
        Random r = new Random();
        int n, temp;
        int[] a;

        // 1. REVERSE
        Console.WriteLine("Reverse");

        Console.Write("Длина массива: ");
        n = Convert.ToInt32(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.WriteLine("Массив: " + string.Join(" ", a));

        for (int i = 0; i < n / 2; i++)
        {
            temp = a[i];
            a[i] = a[n - 1 - i];
            a[n - 1 - i] = temp;
        }

        Console.WriteLine("Reverse: " + string.Join(" ", a));


        // 2. SORT
        Console.WriteLine("\nSort");

        Console.Write("Длина массива: ");
        n = Convert.ToInt32(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.WriteLine("Массив: " + string.Join(" ", a));

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (a[i] > a[j])
                {
                    temp = a[i];
                    a[i] = a[j];
                    a[j] = temp;
                }
            }
        }

        Console.WriteLine("Sort: " + string.Join(" ", a));


        // 3. CLEAR
        Console.WriteLine("\nClear");

        Console.Write("Длина массива: ");
        n = Convert.ToInt32(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.WriteLine("Массив: " + string.Join(" ", a));

        Console.Write("Количество элементов: ");
        int count = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < count; i++)
            a[i] = 0;

        Console.WriteLine("Clear: " + string.Join(" ", a));


        // 4. COPY
        Console.WriteLine("\nCopy");

        Console.Write("Длина массивов: ");
        n = Convert.ToInt32(Console.ReadLine());

        a = new int[n];
        int[] b = new int[n];

        for (int i = 0; i < n; i++)
        {
            a[i] = r.Next(-15, 16);
            b[i] = r.Next(-15, 16);
        }

        Console.WriteLine("Массив 1: " + string.Join(" ", a));
        Console.WriteLine("Массив 2: " + string.Join(" ", b));

        Console.Write("Сколько копировать: ");
        count = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i < count; i++)
            b[i] = a[i];

        Console.WriteLine("Copy: " + string.Join(" ", b));


        // 5. INDEXOF
        Console.WriteLine("\nIndexOf");

        Console.Write("Длина массива: ");
        n = Convert.ToInt32(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.WriteLine("Массив: " + string.Join(" ", a));

        Console.Write("Число: ");
        int x = Convert.ToInt32(Console.ReadLine());
        int index = -1;

        for (int i = 0; i < n; i++)
        {
            if (a[i] == x)
            {
                index = i;
                break;
            }
        }

        Console.WriteLine("IndexOf: " + index);


        // 6. LASTINDEXOF
        Console.WriteLine("\nLastIndexOf");

        Console.Write("Длина массива: ");
        n = Convert.ToInt32(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.WriteLine("Массив: " + string.Join(" ", a));

        Console.Write("Число: ");
        x = Convert.ToInt32(Console.ReadLine());
        index = -1;

        for (int i = n - 1; i >= 0; i--)
        {
            if (a[i] == x)
            {
                index = i;
                break;
            }
        }

        Console.WriteLine("LastIndexOf: " + index);
    }
}
