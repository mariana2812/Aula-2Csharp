using System;
class Program3
{
    static void Main3 ()
    {
        Console.WriteLine("Inicio do Intervalo");
        int inicio = int.Parse(Console.ReadLine());

        Console.WriteLine("Fim do Intervalo");
        int Fim = int.Parse(Console.ReadLine());

        int quantidadePrimos = 0;

        Console.WriteLine("Números Primos:");

        for (int numero = inicio; numero <= Fim; numero++)
        {
            if (numero <= 1)
            {
                continue;
            }

            bool ehPrimo = true;

            for (int divisor = 2; divisor < numero; divisor++)
            {
                if (numero % divisor == 0)
                {
                    ehPrimo = false;
                    break;
                }
            }
            if (ehPrimo)
            {
                Console.Write(numero + " ");
                quantidadePrimos++;
            }
        }
        {
            Console.WriteLine();
            Console.WriteLine("Quantidade de números Primos:" + quantidadePrimos);
            Console.ReadKey();
        }
       
    }
}