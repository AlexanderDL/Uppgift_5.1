using System;
namespace Uppgift_5._1
{

    class Program
    {
        static void Main(string[] args)
        {
            string[] meningar =
            {
            "Jag gillar att spela fotboll.",
            "Programmering är roligt.",
            "Jag tycker om att spela datorspel.",
            "Det är kul att lära sig nya saker."
        };

            foreach (string mening in meningar)
            {
                Console.WriteLine(mening);
                Console.WriteLine();
            }
        }
    }
}