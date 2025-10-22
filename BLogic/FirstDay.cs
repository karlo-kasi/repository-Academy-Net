using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StartAcademy8.BLogic
{
    internal static class FirstDay
    {
        static string rowSeparator = new string('-', 100);
        /// <summary>
        /// Metodo Statico per la demo di acluni statement di base C#
        /// </summary>
        internal static void Welcome()
        {
            Console.WriteLine("Ciao a tutti, benvenutio all'Academy .NET, numero 8!!!");
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("Cambio colore");
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write("Inserisci testo: ");
            
            //string inputConsole = "";

            //inputConsole = Console.ReadLine();
            //Console.WriteLine(inputConsole.ToUpper());

            for (int i = 0; i < 10; i += 2)
            {
                Console.WriteLine("Numero: " + i);
                Console.WriteLine($"Numero: {i}");
            }

            bool status = true;
            while (true)
            {
                Console.WriteLine("Sono in un ciclo while");

                if (Console.ReadLine().Equals("F", StringComparison.CurrentCultureIgnoreCase))
                { break; }
                else
                { Console.WriteLine("Ciclo in continuazione"); }
            }

            do
            {
                Console.WriteLine(status);
                status = false;
            } while (status);

            string sName = "claudio";

            foreach (char c in sName)
            {
                Console.Write(c.ToString().ToUpper() + ',');
            }
        }

        

        internal static void RUnMultiply()
        {
            int n1 = 0;
            int n2 = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine(rowSeparator);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Semplice moltiplicatore di due numeri (S per uscire) ");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(rowSeparator);

                Console.Write("Inserire Numero 1: ");
                if (!int.TryParse(Console.ReadLine(), out n1))
                {
                    Console.Write("Numero non valido!Premi un tasto per continuare");
                    Console.ReadLine();
                }
                Console.Write("Inserire Numero 2: ");
                if (!int.TryParse(Console.ReadLine(), out n2))
                {
                    Console.Write("NUmero non valido!Premi un tasto per continuare");
                    Console.ReadLine();
                    Console.Clear();
                }

                Console.WriteLine(ComputeMultiply(n1, n2));
                Console.WriteLine(rowSeparator);
                Console.Write("Vuoi continuare (S/N) ? ");
                if (Console.ReadLine().Equals("N", StringComparison.CurrentCultureIgnoreCase))
                    break;
            }
        }
        private static int ComputeMultiply(int num1, int num2)
        {
            return (num1 * num2);
        }
    }
}
