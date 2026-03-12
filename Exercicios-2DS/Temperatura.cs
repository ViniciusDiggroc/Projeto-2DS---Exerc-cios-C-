using System;

namespace Projeto.Temperatura
{
    public static class temperatura_conv
    {
        public static void Executar()
        {
            double celsius, fahrenheit;
            Console.Write("\n\n===Conversão de Temperatura===");
            Console.WriteLine("\n\nEscolha a temperatura que você vai digitar:");
            Console.WriteLine("C - Celsius");
            Console.WriteLine("F - Fahrenheit");
            Console.Write("Digite sua escolha (C/F): ");

            var escolha = Console.ReadLine()!.ToUpper();

            if (escolha == "C")
            {
                Console.Write("\nDigite a temperatura em Celsius: ");
                celsius = double.Parse(Console.ReadLine()!);
                fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"\nA conversão para Fahrenheit deu: {fahrenheit}");
            }
            else if (escolha == "F")
            {
                Console.Write("\nDigite a temperatura em Fahrenheit: ");
                fahrenheit = double.Parse(Console.ReadLine()!);
                celsius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"\nA conversão para Celsius deu: {celsius}");
            }
            else
            {
                Console.WriteLine("Escolha inválida.");
            }
        }
    }
}