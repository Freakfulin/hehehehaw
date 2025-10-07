namespace Ukol_8_Matice_a_soucty_radku
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] pole = new int[4,4];
            int[] soucet = new int[pole.GetLength(0)];

            Random random = new Random();

            for (int i = 0; i < pole.GetLength(0); i++)
            {
                for(int j = 0; j < pole.GetLength(1); j++)
                {
                    pole[i, j] = random.Next(0, 100);
                    soucet[i] += pole[i, j];
                }
            }

            int max = int.MinValue;
            int indexMax = 0;

            for(int i = 0;i < pole.GetLength(0); i++)
            {
                if(soucet[i] > max)
                {
                    max = soucet[i];
                    indexMax = i;
                }
            }

            for (int i = 0; i < soucet.Length; i++)
            {
                Console.WriteLine($"{i + 1}. radek soucet: {soucet[i]}");
            }

            Console.WriteLine($"Nejvetsi soucet na {indexMax + 1}. radku: " + max);
        }
    }
}
