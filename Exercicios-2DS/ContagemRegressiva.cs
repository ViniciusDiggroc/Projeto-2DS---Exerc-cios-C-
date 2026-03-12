using System;

namespace Projeto.Contagem
{
    public static class contagem_regressiva
    {
        public static void Executar()
        {   Console.Write("\n\n===Contagem Regressiva===");
            Console.Write("\n\nDigite um número para a contagem: ");
            int n = int.Parse(Console.ReadLine()!);

            for (int i = n; i >= 0; i--)
             
            Console.WriteLine(i);
        }
    }
}