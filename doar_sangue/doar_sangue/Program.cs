using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace doar_sangue
{
    class Program
    {
        static void Main(string[] args)
        {
            string nome;
            int idade;
            Console.WriteLine("Digite seu nome:");
            nome = Console.ReadLine();
            Console.WriteLine("Digite sua idade:");
            idade = int.Parse(Console.ReadLine());

            if ((idade >= 18) && (idade <= 65))
            {
                Console.WriteLine("O " + nome + " poderá doar sangue,pois tem " + idade + " anos");
            }
            else
            {
                Console.WriteLine("O " + nome + " não poderá doar sangue, pois tem " + idade + " anos");
            }
            Console.ReadKey();
        }
    }
}
