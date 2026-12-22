using System;

namespace Tyuiu.FrezeTK.Sprint6.Review.V12.Lib
{
    public class DataService
    {
        public int[,] GenerateMatrix(int n, int m, int n1, int n2)
        {
            if (n <= 1 || m <= 1)
            {
                throw new ArgumentException("Размеры массива N и M должны быть больше 1.");
            }
            if (n1 >= n2)
            {
                throw new ArgumentException("Начало диапазона n1 должно быть меньше конца диапазона n2.");
            }

            Random rnd = new Random();
            int[,] matrix = new int[n, m];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if ((j + 1) % 4 == 0)
                    {
                        matrix[i, j] = matrix[i, j - 1] + matrix[i, j - 2] + matrix[i, j - 3];
                    }
                    else
                    {
                        matrix[i, j] = rnd.Next(n1, n2 + 1);
                    }
                }
            }

            return matrix;
        }

        public int GetMatrix(int[,] array, int n1, int n2, int c, int k, int l)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array), "Матрица не задана.");
            }

            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            if (rows <= 1 || cols <= 1)
            {
                throw new ArgumentException("Размеры массива N и M должны быть больше 1.");
            }
            if (n1 >= n2)
            {
                throw new ArgumentException("Начало диапазона n1 должно быть меньше конца диапазона n2.");
            }
            if (c < 0 || c >= cols)
            {
                throw new ArgumentException($"Индекс столбца C должен быть в диапазоне от 0 до {cols - 1}.");
            }
            if (k < 0 || l >= rows || k > l)
            {
                throw new ArgumentException($"Интервал строк [K; L] некорректен (должно выполняться 0 <= K <= L <= {rows - 1}).");
            }

            int count = 0;
            for (int i = k; i <= l; i++)
            {
                if (i % 2 != 0)
                {
                    count++;
                }
            }

            return count;
        }
    }
}