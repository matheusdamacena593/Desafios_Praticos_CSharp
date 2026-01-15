namespace Desafio_3
{
    public class Calculadora
    {
        public double Soma(double valor1, double valor2) => valor1 + valor2;
        public double Subtracao(double valor1, double valor2) => valor1 - valor2;
        public double Multiplicacao(double valor1, double valor2) => valor1 * valor2;
        public double Divisao(double valor1, double valor2) => valor2 == 0 ? 0 : valor1 / valor2;
    }
}
