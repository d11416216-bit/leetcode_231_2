namespace leetcode_231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 9; i++)
                {
                    Console.WriteLine("{0}x{1}={2}\t", i, j, i * j);
                    //Console.ReadLine();
                }
            }
        }
    }
}
