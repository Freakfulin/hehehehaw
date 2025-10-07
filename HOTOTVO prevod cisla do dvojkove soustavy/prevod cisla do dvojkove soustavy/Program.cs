namespace prevod_cisla_do_dvojkove_soustavy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // nacist cislo od uzivatele zavolej metodu co prevede cislo do dvojkove soustavy

            int a = 0;

            do
            {
                Console.Write("Zadejte cislo ktere chcete prevest do dvojkove soustavy: ");
            } while (!int.TryParse(Console.ReadLine(), out a));

            

            Prevod(a);
        }

        public static void Prevod(int a)
        {
            List<int> list = new List<int>();
            int pom;

            while(a > 0)
            {
                pom = a % 2;

                list.Add(pom);

                a = a / 2;
            }

            for(int i = list.Count - 1; i >= 0; i--)
            {
                Console.Write(list[i]);
            }
        }
    }
}
