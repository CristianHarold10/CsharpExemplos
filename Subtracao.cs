using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploCSsharp
{
    internal class Subtracao
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa de Subtração");
            Console.WriteLine("----------------");
            Console.Write("Digite o primeiro número: ");
            int numero01 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            int numero02 = Convert.ToInt32(Console.ReadLine());
            int subtracao = numero01 - numero02;
            Console.WriteLine("A subtração dos números é: " + subtracao);
        }
    }
}
