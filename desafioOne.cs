using System;

public class Program
{
    public static void Main()
    {
        int nivelDificuldade; // 1- Fácil, 2- Médio, 3- Difícil
        int numeroAleatorio;  // Número aleatório a ser adivinhado
        int palpite;          // Chute do usuário
        int tentativas;       // Número de tentativas do usuário
        Random random = new Random(); // Instância única do Random

        Console.WriteLine("############# Bem-vindo ao Jogo de Adivinhação! #############");
        Console.WriteLine("Escolha o nível de dificuldade: 1- Fácil, 2- Médio, 3- Difícil");

        // Evita erro caso o usuário digite uma letra
        if (!int.TryParse(Console.ReadLine(), out nivelDificuldade))
        {
            Console.WriteLine("Entrada inválida. O jogo será encerrado.");
            return;
        }

        if (nivelDificuldade == 1)
        {
            numeroAleatorio = random.Next(1, 11);
            tentativas = 5;
            Console.WriteLine("Você escolheu o nível fácil. Você tem 5 tentativas para adivinhar o número entre 1 e 10.");
        }
        else if (nivelDificuldade == 2)
        {
            numeroAleatorio = random.Next(1, 21); 
            tentativas = 3;
            Console.WriteLine("Você escolheu o nível médio. Você tem 3 tentativas para adivinhar o número entre 1 e 20.");
        }
        else if (nivelDificuldade == 3)
        {
            numeroAleatorio = random.Next(1, 51);
            tentativas = 2;
            Console.WriteLine("Você escolheu o nível difícil. Você tem 2 tentativas para adivinhar o número entre 1 e 50.");
        }
        else
        {
            Console.WriteLine("Nível de dificuldade inválido. O jogo será encerrado.");
            return;
        }

        // Loop para o usuário tentar adivinhar
        while (tentativas > 0)
        {
            Console.Write("\nDigite seu palpite: ");
            if (!int.TryParse(Console.ReadLine(), out palpite))
            {
                Console.WriteLine("Por favor, digite apenas números.");
                continue;
            }

            if (palpite == numeroAleatorio)
            {
                Console.WriteLine("Parabéns! Você acertou o número!");
                return;
            }
            else if (palpite < numeroAleatorio)
            {
                Console.WriteLine("O número secreto é MAIOR.");
            }
            else
            {
                Console.WriteLine("O número secreto é MENOR.");
            }

            tentativas--;
            Console.WriteLine($"Tentativas restantes: {tentativas}");
        }

        Console.WriteLine($"\nSuas tentativas acabaram! O número era {numeroAleatorio}.");
    }
}
