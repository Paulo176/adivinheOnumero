System.Console.WriteLine("Bem-vindo ao jogo de adivinhação! Tente adivinhar o número entre 1 e 100.\n");

Random random = new Random();

bool jogarNovamente = true;

int min = 1;
int max = 100;
int chute;
int numero;
int tentativas;
char resposta;

while (jogarNovamente)
{
    chute = 0;
    tentativas = 0;
    numero = random.Next(min, max+1);



    while (chute != numero)
    {
        Console.Write($"Tente adivinhar o número entre {min} e {max}: ");
        chute = Convert.ToInt32(Console.ReadLine());
       

        if (chute < numero)
        {
            Console.WriteLine($"\nMuito baixo! Tente novamente: O numero é menor que {chute}");
        }
        else if (chute > numero)
        {
            Console.WriteLine($"\nMuito alto! Tente novamente: O numero é maior que {chute}");
        }
        else
        {
            Console.WriteLine($"\nParabéns! Você acertou o número {numero} em {tentativas} tentativas.");
        }
        tentativas++;
    }
    Console.WriteLine("Você gostaria de jogar novamente? (s/n)");
    resposta = Convert.ToChar(Console.ReadLine().ToLower());

    if (resposta == 's')
    {
        jogarNovamente = true;
    }
    else if (resposta == 'n')
    {
        jogarNovamente = false;
    }
    else 
    {
        Console.WriteLine("Resposta inválida. Digite a letra s (sim) ou n (não)!.");
    }
    
}

Console.WriteLine("\nObrigado por jogar! Até a próxima!");
Console.ReadKey();
