using System.Security.Cryptography;

class Jogador
{
    public static int ObterEscolha()
    {
        int escolhaJogador;    
            
        do
        {
            Console.WriteLine("1 - Pedra");
            Console.WriteLine("2 - Papel");
            Console.WriteLine("3 - Tesoura");

            Console.Write("Digite uma opção válida: ");
            string? strEscolhaJogador = Console.ReadLine();

            // se for uma escolha válida
            if (
                    strEscolhaJogador == "1" ||
                    strEscolhaJogador == "2" ||
                    strEscolhaJogador == "3"
            )
            {
                escolhaJogador = Convert.ToInt32(strEscolhaJogador);
                break;
            }
        } while (true);

        return escolhaJogador;    
    }
}

class Computador
{
    public static int ObterEscolha()
    {
        return RandomNumberGenerator.GetInt32(1, 4);
    }
}

class Jogo
{
    public static void CompararEscolhas(int escolhaJogador, int escolhaComputador)
    {
        const int ESCOLHA_PEDRA = 1;
        const int ESCOLHA_PAPEL = 2;
        const int ESCOLHA_TESOURA = 3;
        
        if (escolhaJogador == escolhaComputador)
        {
            Console.WriteLine("Empate!");
        }
        else if (escolhaJogador == ESCOLHA_PEDRA)
        {
            Console.Write("Pedra vs ");

            if (escolhaComputador == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("O computador venceu!");
            }
            else if (escolhaComputador == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("Você venceu!");
            }
        }
        else if (escolhaJogador == ESCOLHA_PAPEL)
        {
            Console.Write("Papel vs ");

            if (escolhaComputador == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("O computador venceu!");
            }
            else if (escolhaComputador == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("Você venceu!");
            }
        }
        else if (escolhaJogador == ESCOLHA_TESOURA)
        {
            Console.Write("Tesoura vs ");

            if (escolhaComputador == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("O computador venceu!");
            }
            else if (escolhaComputador == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("Você venceu!");
            }
        }    
    }
}

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {    
            //Console.Clear();

            // Lógica do Jogo
            //1 .Escolha do Jogador (Input)
            int escolhaJogador = Jogador.ObterEscolha();
            
            //2. Escolha do computador
            int escolhaComputador = Computador.ObterEscolha();

            //3. Comparação do Jogo
            Jogo.CompararEscolhas(escolhaJogador, escolhaComputador);
            
        } 
    }     
}
