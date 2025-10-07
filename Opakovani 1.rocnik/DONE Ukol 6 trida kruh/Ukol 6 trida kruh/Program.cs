namespace Ukol_6_trida_kruh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kruh kruh = new Kruh(5);

            double obvod = kruh.VypocitejObvod(kruh.Polomer);
            double obsah = kruh.VypocitejObsah(kruh.Polomer);

            Console.WriteLine("Obvod: " + obvod);
            Console.WriteLine("Obsah: " + obsah);
        }
    }
}
