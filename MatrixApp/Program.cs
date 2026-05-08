using System;
using MatrixLogic; // Тот самый проект с логикой

namespace MatrixApp
{
    class Program
    {
        static void Main()
        {
            Console.Write("Строк (n): ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Столбцов (m): ");
            int m = int.Parse(Console.ReadLine());

            // Используем класс из другого проекта
            MyMatrix matrix = new MyMatrix(n, m);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"[{i+1},{j+1}]: ");
                    matrix.SetElement(i, j, double.Parse(Console.ReadLine()));
                }
            }

            Console.WriteLine("\nВывод по столбцам:");
            for (int j = 0; j < matrix.Cols; j++)
            {
                for (int i = 0; i < matrix.Rows; i++)
                {
                    Console.Write($"{matrix.GetElement(i, j), 8:F2}");
                }
                Console.WriteLine();
            }
        }
    }
}