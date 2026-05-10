using System;

namespace Slae
{
    public class LinearSystem
    {
        public int N { get; private set; } 
        public double[,] Matrix { get; private set; } 
        public double[] Vector { get; private set; } 
        
        public LinearSystem(int size)
        {
            N = size;
            Matrix = new double[N, N];
            Vector = new double[N];
        }
        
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