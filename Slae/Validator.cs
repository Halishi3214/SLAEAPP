using System;

namespace Slae
{
    public class MatrixChecker
    {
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
                
                if (Math.Abs(a[i, i]) <= sum)
                {
                    return false;
                }
            }
            return true;
        }
        
        public bool CheckSymmetry(LinearSystem system)
        {
            int n = system.N;
            double[,] a = system.Matrix;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < i; j++)
                {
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