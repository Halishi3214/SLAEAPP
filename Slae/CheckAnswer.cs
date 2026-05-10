using System;

namespace Slae
{
    public class SolutionChecker
    {
        // Перевірка знайденого розв'язку шляхом підстановки коренів у вихідну систему
        public double[] CalculateErrors(LinearSystem system, Result result)
        {
            int n = system.N;
            double[] errors = new double[n];
            
            if (!result.Success || result.Answers == null)
            {
                return errors; 
            }

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                
                for (int j = 0; j < n; j++)
                {
                    sum += system.Matrix[i, j] * result.Answers[j];
                }
                
                errors[i] = Math.Abs(sum - system.Vector[i]);
            }

            return errors;
        }
    }
}