using System;

namespace Projeto.Produto
{
    public static class produto_desconto
    {
        public static void Executar()
        {
            double preco, desconto, formula, subtracao_desconto;
            Console.Write("\n===Desconto do Produto===");
            Console.Write("\n\nDigite o preço do produto: ");
            preco = double.Parse(Console.ReadLine()!);

            Console.Write("Digite o valor do desconto (%): ");
            desconto = double.Parse(Console.ReadLine()!);

            formula = preco * (desconto / 100);
            subtracao_desconto = preco - formula;

            Console.WriteLine($"\nCom o desconto ativo, o preço do produto mudou de {preco} para {subtracao_desconto}");
        }
    }
}