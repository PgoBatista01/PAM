using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eleiçao
{
    class Program
    {
        static void Main(string[] args)
        {
            int x, somab=0, somac1=0, somac2=0, somac3=0, soman=0;
            Console.WriteLine("Seja bem Vindo a eleição municipal de 2024 siga as intruções abaixo para Votar no seu Candidato");
            Console.WriteLine(" ");
            for (int i = 1; i <=10; i++)
            {
            Console.WriteLine("Digite  0 para Branco 1 para o candidato Henrique 2 para candidata Milena e 3 para a candidata Animilly ou qualquer outro codigo para nulo: ");
            x = int.Parse(Console.ReadLine());
            Console.WriteLine(" ");

            switch (x)
            {
                case 0:
                    somab = somab + 1;
                    break;
                case 1:
                    somac1 = somac1 + 1;
                    break;
                case 2:
                    somac2 = somac2 + 1;
                    break;
                case 3:
                    somac3 = somac3 + 1;
                    break;
                default:
                    soman = soman + 1;
                    break;
            }

            }
            Console.WriteLine("O total de votos para o  candidato Henrique é " + somac1);
            Console.WriteLine(" ");
            Console.WriteLine("O total de votos para o segundo Milena é " + somac2);
            Console.WriteLine(" ");
            Console.WriteLine("O total de votos para o terceiro Animilly é " + somac3);
            Console.WriteLine(" ");
            Console.WriteLine("O total de votos nulos é " + soman);
            Console.WriteLine(" ");
            Console.WriteLine("O total de votos brancos é " + somab);
            Console.WriteLine(" ");
            Console.ReadKey();
        }
    }
}
