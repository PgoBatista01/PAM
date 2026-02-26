using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploWhile
{
    class Program
    {
        static void Main(string[] args)
        {
            int cont = 1;
            while(cont <= 1000)
            {
                Console.WriteLine("Num=" + cont);
                cont++;
            }
            int n, cont1 = 1;
            Console.WriteLine("Digite o número final:");
            n = int.Parse(Console.ReadLine());

            while(cont1 <= n)
            {
                Console.WriteLine("Numero=" + cont1);
                cont++;
            }
            Console.ReadKey();
        }
    }
}
