using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_matriz
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] matriz = new int[4, 3];
            for (int linha = 0; linha < 4; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.WriteLine("Digite o valor da linha " + linha + " e a coluna " + coluna + " da matrix");
                    matriz[linha, coluna] = int.Parse(Console.ReadLine());
                }
            }
            for (int linha = 0; linha < 4; linha++)
            {
                for (int coluna = 0; coluna < 3; coluna++)
                {
                    Console.WriteLine("[" + linha + "," + coluna + "] =" + matriz[linha , coluna]);
                }
            }
            Console.ReadKey();
        }
    }
}
