using System;

namespace Slae
{
    // Клас, що описує нашу математичну систему (матриця A і вектор b)
    public class LinearSystem
    {
        public int N { get; private set; } // Розмірність системи
        public double[,] Matrix { get; private set; } // Матриця коефіцієнтів
        public double[] Vector { get; private set; } // Вектор вільних членів
        
        public LinearSystem(int size)
        {
            N = size;
            Matrix = new double[N, N];
            Vector = new double[N];
        }
        
        // Методи для зручного заповнення даних
        public void SetMatrix(int row, int col, double val)
        {
            Matrix[row, col] = val;
        }
        
        public void SetVector(int row, double val)
        {
            Vector[row] = val;
        }
    }
}