namespace Desafio_6
{
    public class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;

            do
            {
                Console.Write("Bem vindo calendario! \n Opções: \n 1. Data e Hora Atual \n 2. Data Atual " +
                "\n 3. Hora Atual \n 4. Data com Mês por Extenso \n 5. Sair \n Selecione: ");
                var opcaoSemTratamento = Console.ReadLine();

                while (true)
                {
                    if (!int.TryParse(opcaoSemTratamento, out opcao) || (opcao < 1 || opcao > 5))
                    {
                        Console.Write("Digite apenas números validos: ");
                        opcaoSemTratamento = Console.ReadLine();
                    }
                    else
                    {
                        break;
                    }
                }

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine("\nVoce Selecionou Data e Hora Atual!");
                        Console.WriteLine(DateTime.Now+"\n");
                        break;

                    case 2:
                        Console.WriteLine("\nVoce Selecionou Data Atual!");
                        Console.WriteLine(DateTime.Now.ToString("dd/MM/yyyy") + "\n");
                        break;

                    case 3:
                        Console.WriteLine("\nVoce Selecionou Hora Atual!");
                        Console.WriteLine(DateTime.Now.ToString("HH") + "h\n");
                        break;

                    case 4:
                        Console.WriteLine("\nVoce Selecionou Data com Mês por Extenso!");
                        Console.WriteLine(DateTime.Now.ToString("dd/MMMM/yyyy") + "\n");
                        break;

                    case 5:
                        Console.WriteLine("\nEncerrando o programa...");
                        return;

                    default:
                        break;
                }
            } while (opcao != 5);
        }
    }
}
