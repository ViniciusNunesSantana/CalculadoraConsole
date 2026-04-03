
using CalculadoraApp;

internal class Program
{
    private static void Main(string[] args)
    {
       Menu();
    }

    public static void Menu()
    {
        Calculadora calc = new Calculadora();
        double resultado, n1, n2;

        while (true)
        {
            Console.WriteLine("Calculadora");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtrair");
            Console.WriteLine("3 - Multiplicar");
            Console.WriteLine("4 - Dividir");

            Console.Write("Qual e a operacao: ");
            if (!int.TryParse(Console.ReadLine(), out int escolha))
            {
                Console.WriteLine("Somente numeros sao aceitos");
                continue;
            }

            switch (escolha)
            {
                case 0:
                    Console.WriteLine("Saindo...");
                    return;
                case 1:
                    if(Calculo(out n1, out n2))
                    {
                        resultado = calc.Somar(n1, n2);
                        Console.WriteLine(resultado);
                    }
                    break;
                case 2:
                    if (Calculo(out n1, out n2))
                    {
                        resultado = calc.Subtrair(n1, n2);
                        Console.WriteLine(resultado);
                    }
                    break;
                case 3:
                    if (Calculo(out n1, out n2))
                    {
                        resultado = calc.Multiplicar(n1, n2);
                        Console.WriteLine(resultado);
                    }
                    break;
                case 4:
                    try
                    {
                        if (Calculo(out n1, out n2))
                        {
                            resultado = calc.Dividir(n1, n2);
                            Console.WriteLine(resultado);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                default:
                    Console.WriteLine("Somente as opcoes que estao no menu sao validas");
                    break;
            }
            Console.WriteLine("Aperte enter para continuar");
            Console.ReadLine();
            Console.Clear();
        }
    }

    public static bool Calculo(out double n1, out double n2)
    {
       
        n2 = 0;

        Console.Write("Informe um numero: ");
        if (!double.TryParse(Console.ReadLine(), out n1))
        {
            Console.WriteLine("Tipo de dado invalido");
            return false;
        }

        Console.Write("Informe outro numero: ");
        if (!double.TryParse(Console.ReadLine(), out  n2))
        {
            Console.WriteLine("Tipo de dado invalido");
            return false;
        }

        return true;
    }
}