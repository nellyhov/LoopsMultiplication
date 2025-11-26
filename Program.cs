namespace LoopsMultiplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for(int i = 1; i <= 5; i++) {
                for (int g = 1; g <= 5; g++)
                {
                    Console.WriteLine(i * g);
                }

            }
        }
    }
}
