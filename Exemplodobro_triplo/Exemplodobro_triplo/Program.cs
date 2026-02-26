using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplodobro_triplo
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, dobro, triplo;
            Console.WriteLine("Digite o primeiro número");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número");
            n2 = int.Parse(Console.ReadLine());
            dobro = n1 * 2;
            triplo = n2 * 3;
            Console.WriteLine("O dobro do primeiro número é:" + dobro);
            Console.WriteLine("O triplo do segundo número é:" + triplo);
            Console.ReadKey();
        }
    }
}
