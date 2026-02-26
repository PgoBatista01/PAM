using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ezemplo_media
{
    class Program
    {
        static void Main(string[] args)
        {
            double nota1, nota2, media;
            Console.WriteLine("Digite a primeira nota:");
            nota1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a segunda nota:");
            nota2 = double.Parse(Console.ReadLine());
            media = (nota1 + nota2) / 2;

            if (media >=6)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("A média é " + media + " ,Aprovado");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("A média é " + media + ", Reprovado");
            }
            Console.ReadKey();
        }
    }
}
