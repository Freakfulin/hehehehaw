namespace ukol_1_prace_s_jednorozmernym_polem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int[] pole = new int[10];

            for (int i = 0; i < pole.Length; i++)
            {
                pole[i] = rnd.Next(0,101);
            }

            foreach (int i in pole)
            {
                Console.Write(i + " ");
            }

            int max = int.MinValue;
            int min = int.MaxValue;

            for (int i = 0; i < pole.Length; i++)
            {
                if (pole[i] > max)
                {
                    max = pole[i];
                }
                else if (pole[i] < min)
                {
                    min = pole[i];
                }
            }

            Console.WriteLine();
            Console.WriteLine("Maximum: " + max);
            Console.WriteLine("Minimum: " + min);

            int soucet = 0;

            for (int i = 0; i < pole.Length; i++)
            {
                soucet += pole[i];
            }

            int prumer = soucet / pole.Length;
            Console.WriteLine("Prumer: " + prumer);

            int pom;
            int minindex;

            for (int i = 0; i < pole.Length - 1; i++) 
            {
                minindex = i;

                for (int j = i + 1;j < pole.Length; j++)
                {
                    if (pole[j] < pole[minindex])
                    {
                        minindex = j;
                    }
                }

                if(minindex != i)
                {
                    pom = pole[i];
                    pole[i] = pole[minindex];
                    pole[minindex] = pom;
                }
            }


            Console.WriteLine("Serazeny vzestupne:");
            foreach(int i  in pole)
            {
                Console.Write(i + " ");
            }
        }
    }
}
