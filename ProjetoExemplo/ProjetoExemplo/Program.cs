using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoExemplo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*
            Console.WriteLine("Olá");
            Console.WriteLine(10.9);
            Console.WriteLine(100);
            Console.WriteLine
            */

            int Número1; // Primeiro Valor
            int Número2; // Segundo Valor
            int Resultado; // Resultado da Soma

            Console.Write("Digite o primeiro número: ");
            Número1 = int.Parse(Console.ReadLine());


            Console.Write("Digite o primeiro número: ");
            Número2 = int.Parse(Console.ReadLine());

            Resultado = Número1 + Número2;
            Console.Write("O Resultado é: ");
            Console.WriteLine(Resultado);

            Console.WriteLine("O Resultado da soma de {0} com {1} é {2}", Número1, Número2, Resultado);




        }
    }
}
