using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace althomens
{
    class Program
    {
        static void Main(string[] args)
        {
            string genero;
            int qtd = 0, alt;
            for (int i = 1; i <=4; i++)
            {
                Console.WriteLine("Digite a sua altura");
                alt = int.Parse(Console.ReadLine());
                Console.WriteLine("Digite F para mulher e M para Homem");
                genero = Console.ReadLine();
                if (genero == "M")
                {
                    qtd++;
                }
                else
                {
                    Console.WriteLine("A Altura é " + alt + "cm");
                }
                   
            }
            Console.WriteLine("A quantidade de homens é "+qtd);
            Console.ReadKey();
        }
    }
}
