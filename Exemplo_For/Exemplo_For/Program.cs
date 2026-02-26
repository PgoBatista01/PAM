using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_For
{
    class Program
    {
        static void Main(string[] args)
        {
            //Exemplo crescente
            for (int i = 1; i <= 60; i++)
            {
                Console.WriteLine("Numero " + i);
            }

            //Exemplo decrescente
            for (int i = 60; i >= 1; i--)
            {
                Console.WriteLine("Numero " + i);
            }
                Console.ReadKey();
        }
    }
}
