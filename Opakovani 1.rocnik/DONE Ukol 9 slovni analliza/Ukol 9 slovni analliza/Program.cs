namespace Ukol_9_slovni_analliza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<char, int> pismena = new Dictionary<char, int>();

            Console.WriteLine("Napiste slovo: ");
            string slovo = Console.ReadLine();

            foreach (char p in slovo)
            {
                if (pismena.ContainsKey(p))
                {
                    pismena[p] += 1;
                }
                else
                {
                    pismena.Add(p, 1);
                }
            }

            foreach (char p in pismena.Keys)
            {
                Console.WriteLine(p + " : " + pismena[p]);
            }
        }
    }
}
