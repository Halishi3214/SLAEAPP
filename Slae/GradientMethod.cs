using System;
using System.Diagnostics;

namespace Slae
{
    public class GradientMethod
    {
        // Метод найшвидшого градієнтного спуску
        public Result Solve(LinearSystem system, double eps, int maxSteps)
        {
            Result result = new Result();
            
            int n = system.N;
            double[,] a = system.Matrix;
            double[] b = system.Vector;
            
            double[] x = new double[n];
            double[] r = new double[n];
            double[] v = new double[n];

            Stopwatch timer = new Stopwatch();
            timer.Start();
            
            for (int i = 0; i < n; i++)
            {
                double ax = 0;
                for (int j = 0; j < n; j++)
                {
                    ax += a[i, j] * x[j];
                }
                r[i] = ax - b[i];
            }

            int step = 0;
            bool converged = false;
            
            while (step < maxSteps && !converged)
            {
                // Розрахунок норми нев'язки
                double rNorm = 0;
                for (int i = 0; i < n; i++) 
                {
                    rNorm += r[i] * r[i];
                }
                rNorm = Math.Sqrt(rNorm);

                if (rNorm <= eps)
                {
                    converged = true;
                    break; 
                }
                
                // Обчислення допоміжного вектора v = A * r
                for (int i = 0; i < n; i++)
                {
                    v[i] = 0;
                    for (int j = 0; j < n; j++)
                    {
                        v[i] += a[i, j] * r[j];
                    }
                }
                
                // Рахуємо крок спуску через скалярні добутки
                double rr = 0;
                double vr = 0;
                for (int i = 0; i < n; i++)
                {
                    rr += r[i] * r[i];
                    vr += v[i] * r[i];
                }
                
                if (Math.Abs(vr) < 1e-15) break; 

                double tau = rr / vr;
                
                // Робимо крок у бік мінімізації похибки
                for (int i = 0; i < n; i++)
                {
                    x[i] = x[i] - tau * r[i];
                    r[i] = r[i] - tau * v[i];
                }

                step++;
            }

            timer.Stop();
            
            result.Answers = x;
            result.Iterations = step;
            result.Time = timer.ElapsedMilliseconds;
            result.Success = converged;

            if (!converged)
            {
                result.Info = "Метод найшвидшого спуску не зійшовся за відведену кількість ітерацій.";
            }

            return result;
        }
    }
}