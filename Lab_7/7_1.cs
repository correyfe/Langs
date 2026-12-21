class Program
{

    // Лабораторная работа No7
    // Элементы массива вводить с помощью генератора случайных чисел.
    // Задание 1.
    // 1. Скорректировать массив А= (a1, a2, an), переписав в начало массива группу, содержащую наибольшее число подряд идущих положительных элементов.

    static void Main()
    {
        Console.Write("Введите размер массива: ");
        int n = int.Parse(Console.ReadLine());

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

// -5 -6 -7 1 2 3 4 -7 -8 -8 -16 -56
//          .
//  1  -5  -6 -7 2 3 4 -7 -8 -8 -16 -56
//               .
//  1   2  -5 -6 -7 3 4 -7 -8 -8 -16 -56
        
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
}