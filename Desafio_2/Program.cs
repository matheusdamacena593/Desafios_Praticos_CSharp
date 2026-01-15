namespace Desafio_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite o seu primeiro nome: ");
            var primeiroNome = Console.ReadLine();

            Console.Write("Digite o seu segundo nome: ");
            var segundoNome = Console.ReadLine();

            var nomeCompleto = primeiroNome+" "+segundoNome;

            Console.WriteLine("Nome completo é: "+nomeCompleto);
        }
    }
}
