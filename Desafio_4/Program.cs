namespace Desafio_4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite uma palavra ou frase: ");
            var frase = Console.ReadLine();

            var fraseFormatada = frase?.Replace(" ", "");

            Console.WriteLine("A quantidade de caracteres que tem na sua frase é: "+ fraseFormatada?.Count());
        }
    }
}
