namespace Ukol_7_Auto_garaz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AutoPark autoPark = new AutoPark();

            Console.WriteLine("napis: ");
            string bleh = Console.ReadLine();

            autoPark.PridejVozidlo("ford", "150", 1978, 10000);
            autoPark.PridejVozidlo(bleh, "afrika", 1526, 200000);

            string znacka = "ford";
            string model = "150";

            autoPark.OdeberVozidlo(znacka, model);

            autoPark.VypsaniVozidel();
        }
    }
}
