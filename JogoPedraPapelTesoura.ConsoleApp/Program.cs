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
            if (escolhaJogador == ESCOLHA_PEDRA)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine("Pedra vs Pedra");
            }
        else if (escolhaJogador == ESCOLHA_PAPEL)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine("Papel vs Papel");
            }
        else if (escolhaJogador == ESCOLHA_TESOURA)
            {
                Console.WriteLine("-------------------");
                Console.WriteLine("Tesoura vs Tesoura");
            }

            Console.WriteLine("-------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Empate!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("-------------------");
        }
        else if (escolhaJogador == ESCOLHA_PEDRA)
        {
            Console.WriteLine("-------------------");
            Console.Write("Pedra vs ");

            if (escolhaComputador == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("O computador venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
            else if (escolhaComputador == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Você venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
        }
        else if (escolhaJogador == ESCOLHA_PAPEL)
        {
            Console.WriteLine("-------------------");
            Console.Write("Papel vs ");

            if (escolhaComputador == ESCOLHA_TESOURA)
            {
                Console.WriteLine("Tesoura");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("O computador venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
            else if (escolhaComputador == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Você venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
        }
        else if (escolhaJogador == ESCOLHA_TESOURA)
        {
            Console.WriteLine("-------------------");
            Console.Write("Tesoura vs ");

            if (escolhaComputador == ESCOLHA_PEDRA)
            {
                Console.WriteLine("Pedra");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("O computador venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
            else if (escolhaComputador == ESCOLHA_PAPEL)
            {
                Console.WriteLine("Papel");
                Console.WriteLine("-------------------");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Você venceu!");
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("-------------------");
            }
        }    
    }
}

class Program
{   static void Main(string[] args)
    {
        while (true)
        {
            ExibirTitulo();

            int escolhaJogador = Jogador.ObterEscolha();
            
            int escolhaComputador = Computador.ObterEscolha();

            Jogo.CompararEscolhas(escolhaJogador, escolhaComputador);

            if (!JogadorDesejaContinuar())
                break;
                        
        } 
    } 
    static void ExibirTitulo()
    {        
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("-----------------------");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("PEDRA ");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("PAPEL ");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("TESOURA");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("-----------------------");
        Console.ForegroundColor = ConsoleColor.White;
    }

    static bool JogadorDesejaContinuar()
    {
        Console.Write("Deseja continuar? (S/N) ");
        if (Console.ReadLine()?.ToUpper() != "S")
            return false;

        return true;
    }    
}
