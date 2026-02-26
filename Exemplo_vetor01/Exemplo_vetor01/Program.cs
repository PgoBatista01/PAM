using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_vetor01
{
    class Program
    {
        static void Main(string[] args)
        {
            
            int[] vetor = new int[4];
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine("Digite o valor da posição " + i + "º do vetor");
                vetor[i] = int.Parse(Console.ReadLine());
            }
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine("O valor da posição " + i + "º do vetor é = " + vetor[i]);
            }
            Console.ReadKey();
        }
    }
}
