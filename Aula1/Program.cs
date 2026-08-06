using System;

class Program4
{
    static void main4()
    {
        Console.WriteLine("Digite seu nome:");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite sua idade:");
        int idade = int.Parse(Console.ReadLine());

        if (idade <= 20)
        {
            Console.WriteLine($"Você é novo. Você tem a idade de {idade}!");
        }
        else
        {
            Console.WriteLine($"Você é veio! Esta com idade de {idade}!");
        }

        Console.WriteLine($"Seu nome é {nome}!");
        Console.WriteLine($"Você possui {idade} anos");
    }
}