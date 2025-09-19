using System;

namespace b
{
    class Program
    {
        static void Main(string[]args)
        {
            Console.WriteLine("Hur långt har Elin hoppat");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine(a + " meter");

            Console.WriteLine("Hur långt hopade Alme");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine(b + " meter");

            if (a > b)
            {
                Console.WriteLine($"{a} är störe än {b}");
            }

        }
    }
}
