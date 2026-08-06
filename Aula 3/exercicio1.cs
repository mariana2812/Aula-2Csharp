using System;
class Program2
{
    static void main2()
    {
        Console.WriteLine("Quantos termos da seuquencia deseja ver?");
        int n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Erro: o número tem que ser maior que zero");
            Console.ReadKey();
        }

        int anterior = 0;
        int atual = 1;
        int soma = 0;

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(anterior);

            soma += anterior;

            if (i < n - 1)
                Console.WriteLine(" ");

            int proximo = anterior + atual;
            anterior = atual;
            atual = proximo;
        }


        Console.WriteLine("Soma dos termos: " + soma);


        Console.ReadKey();
        
    }
}