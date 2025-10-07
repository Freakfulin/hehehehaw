namespace ukol_3_prace_s_metodami
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int velikost = 10;
            int[] pole = new int[velikost];
            pole = vytvorPole(velikost);
            vypisPole(pole);

            Console.WriteLine("Maximalni hodnota: " + najdiMaximum(pole));
            Console.WriteLine("Minimalni hodnota: " + najdiMinimum(pole));
            Console.WriteLine("Prumer: " + vypocitejPrumer(pole));
        }

        public static int[] vytvorPole(int velikost)
        {
            Random rnd = new Random();

            int[] pole = new int[velikost];

            for (int i = 0; i < velikost; i++)
            {
                pole[i] = rnd.Next(0,101);
            }

            return pole;
        }

        public static void vypisPole(int[] pole)
        {
            foreach (int i in pole)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        public static int najdiMaximum(int[] pole)
        {
            int max = int.MinValue;

            for (int i = 0; i < pole.Length; i++)
            {
                if (pole[i] > max)
                {
                    max = pole[i];
                }
            }

            return max;
        }

        public static int najdiMinimum(int[] pole)
        {
            int min = int.MaxValue;

            for (int i = 0; i < pole.Length; i++)
            {
                if (pole[i] < min)
                {
                    min = pole[i];
                }
            }

            return min;
        }

        public static int vypocitejPrumer(int[] pole)
        {
            int prumer = 0;

            for (int i = 0; i < pole.Length; i++)
            {
                prumer += pole[i];
            }

            prumer = prumer / pole.Length;

            return prumer;
        }
    }
}
