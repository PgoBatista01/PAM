using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exemplo_if_operadorlogico_ou
{
    class Program
    {
        static void Main(string[] args)
        {
            double nota;
            Console.WriteLine("Digite a nota do aluno:");
            nota = double.Parse(Console.ReadLine());

            if ((nota >= 8.0) || (nota == 7.9))
            {
                Console.WriteLine("Aprovado");
            }
            else
            {
                Console.WriteLine("Reprovado");
            }
            Console.ReadKey();
        }
    }
}
