namespace Dedicnost
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student("Pepa");
            Ucitel ucitel = new Ucitel("Matous");
            Osoba osoba = new Osoba();
            osoba.Jmeno = "osoba";

            osoba.Pozdrav();
            student.Pozdrav();
            student.PredstavSe();
            student.NapisTest();
            ucitel.Pozdrav();
            ucitel.OpravTest();
        }
    }
}
