using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_if_operadorlogico_e
{
    class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine("Digite um número:");
            numero = int.Parse(Console.ReadLine());

            if ((numero >= 10) && (numero <=40))
            {
                Console.WriteLine("O número está entre 10 e 40");
            }
            else if ((numero > 40) && (numero <= 60))
            {
                Console.WriteLine("O número esta entre 41 e 60");
            }
            else if ((numero > 60) && (numero <=80))
            {
                Console.WriteLine("O número está entre 61 e 80");
            }
            else
            {
                Console.WriteLine("O número é maior que 80");
            }

            Console.ReadKey();
        }
    }
}
