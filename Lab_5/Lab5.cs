using System.Globalization;

class Program
{
    static void Main()
    {
        Random r = new Random();
        int n, temp;
        int[] a;

        // 1
        Console.WriteLine("Reverse");

        Console.Write("Длина массива: ");
        n = int.Parse(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.Write("Массив: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

        for (int i = 0; i < n / 2; i++)
        {
            temp = a[i];
            a[i] = a[n - 1 - i];
            a[n - 1 - i] = temp;
        }

        Console.Write("Reverse: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();


        // 2
        Console.WriteLine("\nSort");

        Console.Write("Длина массива: ");
        n = int.Parse(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.Write("Массив: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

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

        Console.Write("Sort: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();


        // 3
        Console.WriteLine("\nClear");

        Console.Write("Длина массива: ");
        n = int.Parse(Console.ReadLine());
        Console.Write("с какого эл: ");
        int kl = 0;
        kl = int.Parse(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.Write("Массив: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

        Console.Write("Количество элементов: ");
        int count = int.Parse(Console.ReadLine());

        for (int i = kl; i < count + kl; i++)
            a[i] = 0;

        Console.Write("Clear: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();


        // 4
        Console.WriteLine("\nCopy");

        Console.Write("Длина массивов: ");
        n = int.Parse(Console.ReadLine());

        a = new int[n];
        int[] b = new int[n];

        for (int i = 0; i < n; i++)
        {
            a[i] = r.Next(-15, 16);
            b[i] = r.Next(-15, 16);
        }

        Console.Write("Массив 1: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();
        Console.Write("Массив 2: ");
        for (int i = 0; i < b.Length; i++) Console.Write(b[i] + " ");
        Console.WriteLine();

        Console.Write("Сколько копировать: ");
        count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
            b[i] = a[i];

        Console.Write("Copy: ");
        for (int i = 0; i < b.Length; i++) Console.Write(b[i] + " ");
        Console.WriteLine();


        // 5
        Console.WriteLine("\nIndexOf");

        Console.Write("Длина массива: ");
        n = int.Parse(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.Write("Массив: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

        Console.Write("Число: ");
        int x = int.Parse(Console.ReadLine());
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


        // 6
        Console.WriteLine("\nLastIndexOf");

        Console.Write("Длина массива: ");
        n = int.Parse(Console.ReadLine());
        a = new int[n];

        for (int i = 0; i < n; i++)
            a[i] = r.Next(-15, 16);

        Console.Write("Массив: ");
        for (int i = 0; i < a.Length; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

        Console.Write("Число: ");
        x = int.Parse(Console.ReadLine());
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
