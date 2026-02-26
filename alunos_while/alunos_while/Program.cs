using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alunos_while
{
    class Program
    {
        static void Main(string[] args)
        {
            string nome;
            int cont=1;
            double nota1, nota2, media;

            while(cont<=5)
            {
                Console.WriteLine("Digite o nome do aluno:");
                nome = Console.ReadLine();
                Console.WriteLine("Digite a primeira nota desse aluno:");
                nota1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Digite a segunda nota desse aluno:");
                nota2 = double.Parse(Console.ReadLine());
                media = (nota1 + nota2) / 2;
                Console.WriteLine("O aluno " + nome + "ficou com " + media + " de nota");
                cont++;
            }
            Console.ReadKey();


        }
    }
}
