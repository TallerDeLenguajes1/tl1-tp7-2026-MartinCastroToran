namespace EspacioCalculadora;

public class Calculadora
{
    public double dato = 0;
    public double Resultado
    {
        get => dato;
    }

    public void Sumar(double termino)
    {
        dato += termino;
    }
    public void Restar(double termino)
    {
        dato -= termino;
    }
    public void Multiplicar(double termino)
    {
        dato *= termino;
    }
    public void Dividir(double termino)
    {
        dato = (double) dato / termino;
    }
    public void Limpiar(double termino)
    {
        dato = 0;
    }
    public void Menu()
    {
        
        Console.WriteLine("Seleccione la operacion que desea Realizar ingresando el numero correspondiente:");
        Console.WriteLine("1.Sumar");
        Console.WriteLine("2.Restar");
        Console.WriteLine("3.Multiplicar");
        Console.WriteLine("4.Dividir");
        Console.WriteLine("5.Limpiar");
    }
}