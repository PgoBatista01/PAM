using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace contagem_233
{
    class Program
    {
        static void Main(string[] args)
        {
            int cont = 233;
            
            while(cont <= 456)
            {
                Console.WriteLine("Nº=" + cont);
                cont++;
            }
            Console.ReadKey();
        }
    }
}
