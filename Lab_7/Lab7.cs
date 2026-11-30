using System;

class Program
{

    // Лабораторная работа No7
    // Элементы массива вводить с помощью генератора случайных чисел.
    // Задание 1.
    // 1. Скорректировать массив А= (a1, a2, an), переписав в начало массива группу, содержащую наибольшее число подряд идущих положительных элементов.

    static void Main()
    {
        Console.Write("Введите размер массива: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] A = new int[n];
        Random rnd = new Random();

        int count = 0, m = 0, start = 0;

        Console.WriteLine("Изначальный массив:");

        for (int i = 0; i < n; i++)
        {
            A[i] = rnd.Next(-10, 11);
            Console.Write(A[i] + " ");
        }

        // Поиск максимальной группы
        for (int i = 0; i < n; i++)
        {
            if (A[i] >= 0)
                count++;
            else
                count = 0;

            if (count > m)
            {
                m = count;
                start = i - count + 1;
            }
        }

        // Перенос группы в начало массива
        for (int i = 0; i < m; i++)
        {
            int temp = A[start + i];

            for (int j = start + i; j > i; j--)
            {
                A[j] = A[j - 1];
            }

            A[i] = temp;
        }

        Console.WriteLine("\nНовый массив:");

        for (int i = 0; i < n; i++)
        {
            Console.Write(A[i] + " ");
        }
    }


    // Задание 2.
    // 2. Отправить все отрицательные элементы в конец массива


    //static void Main()
    //{
    //    Console.Write("Размер массива: ");
    //    int n = Convert.ToInt32(Console.ReadLine());

    //    int[] A = new int[n];
    //    Random rnd = new Random();

    //    Console.WriteLine("Исходный массив:");

    //    for (int i = 0; i < n; i++)
    //    {
    //        A[i] = rnd.Next(-10, 11);
    //        Console.Write(A[i] + " ");
    //    }

    //    for (int i = 0; i < n - 1; i++)
    //    {
    //        for (int j = 0; j < n - 1; j++)
    //        {
    //            if (A[j] < 0 && A[j + 1] >= 0)
    //            {
    //                int t = A[j];
    //                A[j] = A[j + 1];
    //                A[j + 1] = t;
    //            }
    //        }
    //    }

    //    Console.WriteLine("\nИзменённый массив:");

    //    for (int i = 0; i < n; i++)
    //    {
    //        Console.Write(A[i] + " ");
    //    }
    //}


}