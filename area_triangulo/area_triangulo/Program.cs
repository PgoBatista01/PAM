using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace area_triangulo
{
    class Program
    {
        static void Main(string[] args)
        {
           double area,ba,altura;
           Console.WriteLine("Digite o valor da base do triângulo:");
           ba = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite o valor da altura do triângulo:");
            altura=double.Parse(Console.ReadLine());
            area = (ba * altura) / 2;
            Console.WriteLine("A area do triângulo é de:"+area);
            Console.ReadKey();


        }
    }
}
