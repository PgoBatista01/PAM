using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consoante
{
    class Program
    {
        static void Main(string[] args)
        {
            string letra;
            Console.WriteLine("Digite uma letra:");
            letra = Console.ReadLine();

            switch (letra)
            {
                case "a":
                case "e":
                case "i":
                case "o":
                case "u":
                case "A":
                case "E":
                case "I":
                case "O":
                case "U":
                    Console.WriteLine("A letra digitada não é uma consoante");
                    break; 
                default:
                    Console.WriteLine("A letra digitada é uma consoante");
                    break;

            }
            Console.ReadKey();
        }
    }
}
