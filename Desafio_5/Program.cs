using System.Text.RegularExpressions;

namespace Desafio_5
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite uma placa de um veiculo: ");
            var placa = Console.ReadLine();

            var padraoPlaca = @"^[a-z^A-Z]{3}[0-9]{4}$";

            if (Regex.IsMatch(placa, padraoPlaca))
            {
                Console.WriteLine("Placa válida.");
            }
            else
            {
                Console.WriteLine("Placa inválida.");
            }
        }
    }
}
