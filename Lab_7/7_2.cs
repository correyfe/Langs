    // Задание 2.
    // 2. Отправить все отрицательные элементы в конец массива

class Program{

    static void Main()
    {
       Console.Write("Размер массива: ");
       int n = int.Parse(Console.ReadLine());

       int[] A = new int[n];
       Random rnd = new Random();

       Console.WriteLine("Исходный массив:");

       for (int i = 0; i < n; i++)
       {
           A[i] = rnd.Next(-10, 11);
           Console.Write(A[i] + " ");
       }

       for (int i = 0; i < n - 1; i++)
       {
           for (int j = 0; j < n - 1; j++)
           {
               if (A[j] < 0 && A[j + 1] >= 0)
               {
                   int temp = A[j];
                   A[j] = A[j + 1];
                   A[j + 1] = temp;
               }
           }
       }

       Console.WriteLine("\nИзменённый массив:");

       for (int i = 0; i < n; i++)
       {
           Console.Write(A[i] + " ");
       }
    }


}