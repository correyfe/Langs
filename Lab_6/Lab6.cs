using System;

// Лабораторная работа №6
// Задание 1 — вариант 6
// Задание 2 — для каждого варианта
// Задание 3 — вариант 2

class Program
{
    // Задание 1, вариант 6
    // Количество секунд в t часах
    static int Seconds(int t)
    {
        return t * 3600;
    }

    // Задание 2, пункт 1
    // Сумма элементов части массива
    static int MySum(int[] X, int start, int end)
    {
        int sum = 0;

        for (int i = start; i <= end; i++)
            sum += X[i];

        return sum;
    }

    // Задание 2, пункт a
    // Максимальный элемент части массива
    static int MyMax(int[] X, int start, int end)
    {
        int max = X[start];

        for (int i = start + 1; i <= end; i++)
            if (X[i] > max)
                max = X[i];

        return max;
    }

    // Задание 2, пункт b
    // Минимальный элемент части массива
    static int MyMin(int[] X, int start, int end)
    {
        int min = X[start];

        for (int i = start + 1; i <= end; i++)
            if (X[i] < min)
                min = X[i];

        return min;
    }

    // Задание 3, вариант 2
    // Сумма элементов с четными индексами
    static int EvenSum(int[] A, int n)
    {
        int sum = 0;

        for (int i = 0; i < n; i += 2)
            sum += A[i];

        return sum;
    }

    static void Main()
    {
        // Задание 1, вариант 6
        int t = 2;

        Console.WriteLine("Задание 1, вариант 6");
        Console.WriteLine(Seconds(t));


        // Задание 2, для каждого варианта
        int[] X = { 3, 5, -2, 8, 1, 4, 7, -3, 6, 2, 9, 0 };

        Console.WriteLine("Задание 2");

        // Разность сумм
        Console.WriteLine(MySum(X, 0, 6) - MySum(X, 7, 11));

        // Разность максимумов
        Console.WriteLine(MyMax(X, 0, 5) - MyMax(X, 6, 11));

        // Сумма минимумов
        Console.WriteLine(MyMin(X, 0, 4) + MyMin(X, 5, 11));


        // Задание 3, вариант 2
        int n = 5;

        int[] A = { 1, 2, 3, 4, 5 };
        int[] B = { 6, 7, 8, 9, 10 };

        Console.WriteLine("Задание 3, вариант 2");
        Console.WriteLine(EvenSum(A, n));
        Console.WriteLine(EvenSum(B, n));
    }
}