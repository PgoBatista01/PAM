using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace area_circunferencia
{
    class Program
    {
        static void Main(string[] args)
        {
            double raio,area;
           Console.WriteLine("Digite o valor do raio da circunferencia");
            raio=double.Parse(Console.ReadLine());
            area = (3.14 * (raio * raio));
            Console.WriteLine("A area da circunferência é de:" + area);
            Console.ReadKey();
        }
    }
}
