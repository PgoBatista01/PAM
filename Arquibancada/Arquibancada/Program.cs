using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arquibancada
{
    class Program
    {
        static void Main(string[] args)
        {
            int pessoas;
            Console.WriteLine("Digite a quantidade de pessoas que foram assistir o jogo:");
            pessoas = int.Parse(Console.ReadLine());

            if ((pessoas >= 100) && (pessoas <= 1000))
            {
                Console.WriteLine("Arquibancada vazia");
            }
            else if ((pessoas >= 1001) && (pessoas <= 15000))
            {
                Console.WriteLine("Arquibancada média");
            }
            else
            {
                Console.WriteLine("Arquibancada lotada");
            }
            Console.ReadKey();
        }
    }
}
