using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ExemploCSsharp
{
    internal class Multiplicacao
    {
        public static void Main(String[] args)
        {
            Console.WriteLine("Programa de Multiplicação");
            Console.WriteLine("----------------");
            Console.WriteLine("Digite o primeiro número: ");
            int numero01 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite o segundo número: ");
            int numero02 = Convert.ToInt32(Console.ReadLine());
            int Multiplicacao = numero01 * numero02;
            Console.WriteLine("A multiplicação dos números é: " + Multiplicacao);
        }
    }
}
