using System;

namespace Projeto.Aluno
{
    public static class aluno_media
    {
        public static void Executar()
        {
            Console.Write("\n\n===Média do Aluno===");
            Console.Write("\n\nDigite a primeira nota: ");
            double nota1 = double.Parse(Console.ReadLine()!);

            Console.Write("Digite a segunda nota: ");
            double nota2 = double.Parse(Console.ReadLine()!);

            Console.Write("Digite a terceira nota: ");
            double nota3 = double.Parse(Console.ReadLine()!);

            if (nota1 < 0 || nota2 < 0 || nota3 < 0 || nota1 > 10 || nota2 > 10 || nota3 > 10)
            {
                Console.WriteLine("\nNotas inválidas! Digite números entre 0 e 10.");
                return;
            }

            double media = (nota1 + nota2 + nota3) / 3;
            Console.WriteLine($"\nA média do aluno é: {media}");

            if (media >= 7)
                Console.WriteLine("Aluno aprovado!");
            else
                Console.WriteLine("Aluno reprovado!");
        }
    }
}