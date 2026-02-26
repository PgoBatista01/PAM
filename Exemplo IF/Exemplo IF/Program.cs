using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_IF
{
    class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine("Digite um número:");
            numero = int.Parse(Console.ReadLine());

            if (numero > 100)
            {
                Console.WriteLine("O número é maior que 100");
            }
            else if (numero == 100)
            {
                Console.WriteLine("O número é igual a 100");
            }
            else
            {
                Console.WriteLine("O número é menor que 100");
            }
            Console.ReadKey();
        }
    }
}
