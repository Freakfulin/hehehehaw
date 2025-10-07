namespace Ukol_4_prace_s_listem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            Random random = new Random();

            for(int i = 0; i < 20; i++)
            {
                list.Add(random.Next(0, 101));
            }

            for(int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i] + " ");
            }
            Console.WriteLine();

            list.Add(random.Next(1, 101));

            for(int i = 0; i < list.Count; i++)
            {
                if(list[i] % 2 == 0)
                {
                    list.RemoveAt(i);
                    i--;
                }
            }

            Console.WriteLine("Finalni obsah:");

            for(int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i] + " ");
            }
        }
    }
}
