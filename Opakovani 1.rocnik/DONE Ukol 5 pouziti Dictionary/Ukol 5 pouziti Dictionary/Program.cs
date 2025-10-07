namespace Ukol_5_pouziti_Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> studenti = new Dictionary<string, int>();

            studenti.Add("Pepa", 5);
            studenti.Add("Zlem", 2);
            studenti.Add("Fretka", 4);
            studenti.Add("Velkej nos", 1);
            studenti.Add("Podkarpatska rus", 4);

            for (int i = 0; i < studenti.Count; i++)
            {
                Console.WriteLine(studenti.ElementAt(i));
            }

            Console.WriteLine("Zadejte jmeno studenta: ");
            string jmeno = Console.ReadLine();
            

            int znamka = -1;

            do
            {
                Console.WriteLine("Zadejte na co chcete znamku opravit: ");
            } while (!int.TryParse(Console.ReadLine(), out znamka) || znamka >= 6 || znamka <= 0);

            if (studenti.ContainsKey(jmeno))
            {
                studenti[jmeno] = znamka;
            }

            for (int i = 0; i < studenti.Count; i++)
            {
                Console.WriteLine(studenti.ElementAt(i));
            }
        }
    }
}
