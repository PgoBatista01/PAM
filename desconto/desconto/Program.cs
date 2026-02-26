using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace desconto
{
    class Program
    {
        static void Main(string[] args)
        {
            string produto;
            int quant;
            double preco, total, desconto;
            Console.WriteLine("Digite o nome do produto:");
            produto = Console.ReadLine();
            Console.WriteLine("Digite o preço desse produto:");
            preco = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a quantidade comprada desse produto:");
            quant = int.Parse(Console.ReadLine());
            total = preco * quant;
            desconto = total - (total * 3 / 100);
            Console.WriteLine("O valor total a ser pago com o desconto é de " + desconto);
            Console.ReadKey();
        }
    }
}
