namespace Ukol_10_Sprava_knihovny
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int vyber;
            string nazev;
            string autor;
            int rokVydani;
            int pocetStran;

            Console.WriteLine("Zadejte nazev knihovny: ");
            string nazevKnihovny = Console.ReadLine();

            Knihovna knihovna = new Knihovna(nazevKnihovny);

            do
            {
                do
                {
                    Console.WriteLine("1. pridani knihy\n2. odebrani knihy\n3. vyhledani knihy podle nazvu\n4. vyhledani knih podle autora\n5. zobrazeni vsech knih v knihovne\n6. konec");
                }while(!int.TryParse(Console.ReadLine(), out vyber) || vyber < 0 || vyber > 6);

                switch (vyber)
                {
                    case 1:
                        Console.WriteLine("zadejte nazev knihy: ");
                        nazev = Console.ReadLine();
                        Console.WriteLine("zadejte autora: ");
                        autor = Console.ReadLine();
                        Console.WriteLine("zadejte rok vydani: ");
                        do
                        {

                        } while (!int.TryParse(Console.ReadLine(), out rokVydani));
                        Console.WriteLine("zadejte pocet stran: ");
                        do
                        {

                        }while(!int.TryParse(Console.ReadLine(),out pocetStran));

                        try
                        {
                            knihovna.PridejKnihu(nazev, autor, rokVydani, pocetStran);
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine(ex);
                        }

                        break;
                    case 2:
                        Console.WriteLine("Nazev knihy: ");
                        nazev= Console.ReadLine();
                        knihovna.OdeberKnihu(nazev);
                        break;
                    case 3:
                        Console.WriteLine("Nazev knihy: ");
                        nazev= Console.ReadLine();
                        knihovna.NajdiKnihuPodleNazvu(nazev);
                        break;
                    case 4:
                        Console.WriteLine("Autor knihy: ");
                        autor = Console.ReadLine();
                        knihovna.NajdiKnihuPodleNazvu(autor);
                        break;
                    case 5:
                        knihovna.VypisVsechnyKnihy();
                        break;
                }
            } while (vyber != 6);
        }
    }
}
