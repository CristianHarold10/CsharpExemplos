using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploCSsharp
{
    internal class Soma
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Programa de Soma");
            Console.WriteLine("----------------");
            Console.Write("Digite o primeiro número: ");
            int numero01 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            int numero02 = Convert.ToInt32(Console.ReadLine());
            int soma = numero01 + numero02;
            Console.WriteLine("A soma dos números é: " + soma);
        }
    }
}