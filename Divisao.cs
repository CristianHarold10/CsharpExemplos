using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExemploCSsharp
{
    internal class Divisao
    {
        public static void Main(string[]args)
        {
            Console.WriteLine("Programa de Divisão");
            Console.WriteLine("----------------");
            Console.WriteLine("Digite o primeiro número: ");
            float numero01 = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            float numero02 = Convert.ToSingle(Console.ReadLine());
            float Divisao = numero01 / numero02;
            Console.WriteLine("A Divisão dos números é: " + Divisao);
        }
    }
}
