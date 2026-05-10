namespace Slae
{
    public class Result
    {
        public double[] Answers { get; set; }
        public int Iterations { get; set; }
        public long Time { get; set; }
        public bool Success { get; set; }
        public string Info { get; set; }

        public Result()
        {
            Success = true;
            Info = "Ок";
        }
    }
}