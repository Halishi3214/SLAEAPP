using System;
using System.IO;

namespace Slae
{
    // Робота із зовнішніми файлами (читання матриць та запис звітів)
    public class FileHandler
    {
        public LinearSystem LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл не знайдено: " + filePath);
            }

            string[] lines = File.ReadAllLines(filePath);
            int n = int.Parse(lines[0].Trim());
            
            // Захист від завеликих даних, щоб програма не зависла
            if (n < 2 || n > 10000)
            {
                throw new Exception("Розмірність у файлі має бути від 2 до 10 000.");
            }
            
            LinearSystem system = new LinearSystem(n);
            
            for (int i = 0; i < n; i++)
            {
                // Розбиваємо рядок по пробілах/табуляції
                string[] parts = lines[i + 1].Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < n; j++)
                {
                    system.SetMatrix(i, j, double.Parse(parts[j]));
                }
                
                system.SetVector(i, double.Parse(parts[n]));
            }

            return system;
        }
        
        public void SaveResult(string filePath, Result result)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                if (!result.Success)
                {
                    writer.WriteLine("Алгоритм завершився з помилкою:");
                    writer.WriteLine(result.Info);
                    return;
                }
                // Записуємо результати
                writer.WriteLine($"Час виконання: {result.Time} мс");
                writer.WriteLine($"Кількість ітерацій: {result.Iterations}");
                writer.WriteLine("Знайдені корені (ікси):");
                
                for (int i = 0; i < result.Answers.Length; i++)
                {
                    writer.WriteLine($"x{i + 1} = {result.Answers[i]}");
                }
            }
        }
    }
}