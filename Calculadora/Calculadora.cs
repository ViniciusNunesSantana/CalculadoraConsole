namespace CalculadoraApp;
internal class Calculadora
{
    public double Somar(double n1, double n2)
    {
        return n1 + n2;
    }

    public double Subtrair(double n1, double n2)
    {
        return n1 - n2;
    }

    public double Multiplicar(double n1, double n2)
    {
        return n1 * n2;
    }

    public double Dividir(double n1, double n2)
    {
        if (n2 == 0)
            throw new Exception($"O dividendo nao pode ser 0");

        return n1 / n2;
    }

}
