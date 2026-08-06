using System;
class Program
{
	static void Main()
	{
		Random sorteio = new Random();
		int numeroSecreto= sorteio.Next(1, 101);

		int palpite;
		int tentativas = 0;
        const int maxTentativas = 3;

		Console.WriteLine("Adivinhe o numero secreto : (entre 1 a 100)");

        do
        {
            Console.WriteLine("Seu palpite: ");
            palpite = int.Parse(Console.ReadLine());

            tentativas++;

            if (palpite < numeroSecreto && tentativas < maxTentativas)
            {
                Console.WriteLine ("Muito baixo! Tente um número maior.");
            }
            else if (palpite > numeroSecreto && tentativas < maxTentativas)
            {
                Console.WriteLine("Muito alto! Tente um número menor.");
            }
        }
        while (palpite != numeroSecreto && tentativas < maxTentativas);

        Console.WriteLine();

        if (palpite==numeroSecreto)
        {
            Console.WriteLine($"Parabéns! Você acertou o número secreto {numeroSecreto} em {tentativas} tentativas.");
          
        }
        else
        {
            Console.WriteLine("Você perdeu!");
            Console.WriteLine($"Suas tentativas acabaram! O número secreto era {numeroSecreto}.");
        
        }
        Console.ReadKey();
    }
}
