using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dia_semana
{
    class Program
    {
        static void Main(string[] args)
        {
            int x;
            Console.WriteLine("Digite um número de um dia da semana:");
            x = int.Parse(Console.ReadLine());
            switch (x)
            {
                case 1:
                    Console.WriteLine("Esse número corresponde ao Domingo");
                    break;
                case 2:
                    Console.WriteLine("Esse número corresponde a Segunda-feira");
                    break;
                case 3:
                    Console.WriteLine("Esse número corresponde a Terça-feira");
                    break;
                case 4:
                    Console.WriteLine("Esse número corresponde a Quarta-feira");
                    break;
                case 5:
                    Console.WriteLine("Esse número corresponde a Quinta-feira");
                    break;
                case 6:
                    Console.WriteLine("Esse número corresponde a Sexta-feira");
                    break;
                case 7:
                    Console.WriteLine("Esse número corresponde ao Sábado");
                    break;
                default:
                    Console.WriteLine("Dia da semana incorreto");
                    break;
            }
            Console.ReadKey();
        }
    }
}
