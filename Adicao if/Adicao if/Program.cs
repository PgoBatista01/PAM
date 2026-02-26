using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adicao_if
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1, num2, adicao;
            Console.WriteLine("Digite o primeiro número:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número:");
            num2 = int.Parse(Console.ReadLine());
            adicao = num1 + num2;

            if (adicao > 30)
            {
                Console.WriteLine("O número é maior que 30");
            }
            else if (adicao ==  30)
            {
                Console.WriteLine("O número é igual a 30");
            }
            else
            {
                Console.WriteLine("O número é menor que 30");
            }
            Console.ReadKey();
        }
    }
}
