namespace Ukol_2_matice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matice = new int[5, 5];
            Random random = new Random();

            for (int i = 0; i < matice.GetLength(0); i++)
            {
                for(int j = 0; j < matice.GetLength(1); j++)
                {
                    matice[i, j] = random.Next(1, 51);
                }
            }

            int max = int.MinValue;
            int min = int.MaxValue;
            int soucet = 0;

            for (int i = 0; i < matice.GetLength(0); i++)
            {
                for(int j = 0;j < matice.GetLength(1); j++)
                {
                    soucet += matice[i, j];

                    if(matice[i, j] > max)
                    {
                        max = matice[i, j];
                    }
                    else if(matice[i, j] < min)
                    {
                        min = matice[i, j];
                    }
                }
            }

            for (int i = 0;i < matice.GetLength(0); i++)
            {
                for (int j = 0; j < matice.GetLength(1); j++)
                {
                    Console.Write("{0,-5}", matice[i,j]);
                }
                Console.WriteLine();
            }


            Console.WriteLine("Nejvetsi hodnota: " + max);
            Console.WriteLine("Nejmensi hodnota: " + min);
            Console.WriteLine("Soucet hodnot: " + soucet);

            for (int i = 0;i < matice.GetLength(0); i++)
            {
                for (int j = 0; j < matice.GetLength(1); j++)
                {
                    if(i == j)
                    {
                        Console.Write("{0,-5}", matice[i,j]);
                    }
                    else
                    {
                        Console.Write($"{0,-5}");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
