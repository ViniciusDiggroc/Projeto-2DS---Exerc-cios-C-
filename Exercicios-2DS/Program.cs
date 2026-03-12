using System;
using Projeto.Temperatura;
using Projeto.Retangulo;
using Projeto.Aluno;
using Projeto.Produto;
using Projeto.Contagem;

namespace Projeto
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Conversão de Temperatura");
            Console.WriteLine("2 - Área do Retângulo");
            Console.WriteLine("3 - Média do Aluno");
            Console.WriteLine("4 - Desconto de Produto");
            Console.WriteLine("5 - Contagem regressiva");

            Console.Write("Digite o número da opção: ");
            int opcao = int.Parse(Console.ReadLine()!);

            if (opcao == 1)
            {
              temperatura_conv.Executar();
            }
            else if (opcao == 2)
            {
               retangulo_area.Executar();
            }
            else if (opcao == 3)
            {
                aluno_media.Executar();
            }
            else if (opcao == 4)
            {
              produto_desconto.Executar();
            }
            else if (opcao == 5)
            {
               contagem_regressiva.Executar();
            }
            else
            {
                Console.WriteLine("Opção inválida.");
            }
        }
    }
}