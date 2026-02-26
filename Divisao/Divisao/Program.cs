using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Divisao
{
    class Program
    {
        static void Main(string[] args)
        {
            double divisao, num1, num2;
            Console.WriteLine("Digite o primeiro número:");
            num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite o segundo número:");
            num2 = double.Parse(Console.ReadLine());

            if (num1 > num2)
            {
                divisao = num1 / num2;
                Console.WriteLine("O resultado da divisão é " + divisao);
            }
            else if (num1 == num2)
                Console.WriteLine("Os números são iguais");
            else
            {
                divisao = num2 / num1;
                Console.WriteLine("O resultado da divisão é " + divisao);
            }
            Console.ReadKey();
        }
    }
}
