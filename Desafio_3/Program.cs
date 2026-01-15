using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Desafio_3
{
    public class Program
    {
        static void Main(string[] args)
        {
            var calculadora = new Calculadora();

            Console.Write("Digite o primeiro número: ");
            var string1 = Console.ReadLine();

            double valor1;

            while (!double.TryParse(string1, out valor1))
            {
                Console.Write("Digite apenas numeros: ");
                string1 = Console.ReadLine();
            }

            Console.Write("Digite o segundo número: ");
            var string2 = Console.ReadLine();

            double valor2;

            while (!double.TryParse(string2, out valor2))
            {
                Console.Write("Digite apenas numeros: ");
                string2 = Console.ReadLine();
            }

            Console.WriteLine("O resultado da soma é: "+calculadora.Soma(valor1, valor2));
            Console.WriteLine("O resultado da subtração é: " + calculadora.Subtracao(valor1, valor2));
            Console.WriteLine("O resultado da multiplicação é: " + calculadora.Multiplicacao(valor1, valor2));
            Console.WriteLine("O resultado da divisão é: " + calculadora.Divisao(valor1, valor2));
        }
    }
}
