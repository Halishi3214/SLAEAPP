namespace Slae
{
    // Об'єкт для передачі результатів обчислень між класами
    public class Result
    {
        public double[] Answers { get; set; } // Масив знайдених іксів
        public int Iterations { get; set; } // Скільки кроків знадобилося
        public long Time { get; set; } // Час роботи алгоритму в мілісекундах
        public bool Success { get; set; } // Чи вдалося знайти розв'язок
        public string Info { get; set; } // Повідомлення про помилки або статус

        public Result()
        {
            Success = true;
            Info = "Ок";
        }
    }
}