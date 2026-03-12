using System;

namespace Projeto.Retangulo
{
    public static class retangulo_area
    {
        public static void Executar()
        {
            int ValorB;
            int ValorL;

            Console.Write("\n\n===Área do Retângulo===");

            Console.Write("\n\nDigite o valor da base do retângulo: ");
            ValorB = int.Parse(Console.ReadLine()!);

            Console.Write("\nDigite o valor da altura do retângulo: ");
            ValorL = int.Parse(Console.ReadLine()!);

            int area = ValorB * ValorL;

            Console.WriteLine($"\nA área do retângulo é: {area}");
        }
    }
}

