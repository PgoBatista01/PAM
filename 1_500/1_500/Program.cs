using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_500
{
    class Program
    {
        static void Main(string[] args)
        {
            int cont = 1;
            double resto;

            while(cont <= 500)
            {
                resto = cont % 2;
                 
                if(resto!=0)
                {
                    Console.WriteLine("O número " + cont + " é impar");
                }
                cont++;
            }
            Console.ReadKey();
        }
    }
}
