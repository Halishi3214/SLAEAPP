using System;

namespace Slae
{
    // Клас для перевірки матриці на придатність до розв'язання
    public class MatrixChecker
    {
        // Перевірка діагонального переважання (якщо воно є, методи Якобі та Зейделя точно зійдуться)
        public bool CheckDiagonalDominance(LinearSystem system)
        {
            int n = system.N;
            double[,] a = system.Matrix;

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < n; j++)
                {
                    if (i != j) 
                    {
                        sum += Math.Abs(a[i, j]);
                    }
                }
                
                // Якщо діагональний елемент менший за суму інших — домінування немає
                if (Math.Abs(a[i, i]) <= sum)
                {
                    return false;
                }
            }
            return true;
        }
        
        // Перевірка на симетрію (необхідна умова для коректної роботи градієнтного спуску)
        public bool CheckSymmetry(LinearSystem system)
        {
            int n = system.N;
            double[,] a = system.Matrix;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    // Порівнюємо елементи відносно головної діагоналі з невеликою похибкою
                    if (Math.Abs(a[i, j] - a[j, i]) > 0.0001) 
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}