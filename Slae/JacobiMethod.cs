using System;
using System.Diagnostics;

namespace Slae
{
    public class JacobiMethod
    {
        // Реалізація  методу Якобі
        public Result Solve(LinearSystem system, double eps, int maxSteps)
        {
            Result result = new Result();
            
            int n = system.N;
            double[,] a = system.Matrix;
            double[] b = system.Vector;
            
            double[] x = new double[n];
            double[] xOld = new double[n];
            
            Stopwatch timer = new Stopwatch();
            timer.Start();

            int step = 0;
            bool converged = false;
            
            while (step < maxSteps && !converged)
            {
                // Для Якобі важливо зберігати значення з попереднього кроку окремо
                for (int i = 0; i < n; i++) xOld[i] = x[i];

                for (int i = 0; i < n; i++)
                {
                    double sum = 0;
                    for (int j = 0; j < n; j++)
                    {
                        if (i != j)
                        {
                            sum += a[i, j] * xOld[j];
                        }
                    }
                    x[i] = (b[i] - sum) / a[i, i]; // Розрахунок нового ікса
                }
                
                // Перевіряємо різницю між поточним і минулим кроком
                double maxDiff = 0;
                for (int i = 0; i < n; i++)
                {
                    double diff = Math.Abs(x[i] - xOld[i]);
                    if (diff > maxDiff) maxDiff = diff;
                }

                step++;

                if (maxDiff < eps)
                {
                    converged = true; // Якщо похибка менша за задану виходимо
                }
            }

            timer.Stop();
            
            result.Answers = x;
            result.Iterations = step;
            result.Time = timer.ElapsedMilliseconds;
            result.Success = converged;

            if (!converged)
            {
                result.Info = "Метод не зійшовся за відведену кількість ітерацій.";
            }

            return result;
        }
    }
}