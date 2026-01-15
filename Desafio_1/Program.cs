namespace Desafio_1
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o seu nome:");
            var nomeUsuario = Console.ReadLine();

            var frase = "Olá, "+nomeUsuario+"! Seja muito bem-vindo!";

            Console.WriteLine(frase);
        }
    }
}
