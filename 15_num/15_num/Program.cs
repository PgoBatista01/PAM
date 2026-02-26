using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_num
{
    class Program
    {
        static void Main(string[] args)
        {
            int cont = 1, n,quant=0;
            double par;

            while(cont <= 15)
            {
                Console.WriteLine("Digite um número:");
                n = int.Parse(Console.ReadLine());
                par=n%2;

                if(par ==0)
                {
                    Console.WriteLine("O número " + n + " é par");
                    quant = quant + 1;

                }
                else
                {
                    Console.WriteLine("Esse número é impar");
                }
                Console.WriteLine("A quantidade de números pares é " + quant);
                cont++;
            }
            Console.ReadKey();

        }
    }
}
