using EspacioCalculadora;
using System;

public class Program
{
    private static void Main()
    {
        string salida = "N";
        string entradaOp, entradaNum;
        int operacion = 0;
        double num = 0;
        Console.WriteLine("Bienvenido a la Calculadora de Taller!");
        Calculadora calc = new Calculadora();
        while (salida != "Y")
        {
            do
            {
                calc.Menu();
                entradaOp = Console.ReadLine();
            } while (!int.TryParse(entradaOp, out operacion) || (operacion > 6 || operacion < 0));
            if (operacion == 5)
            {
                Console.WriteLine("Calculadora reiniciada!\n");
            }
            else{
                do{
                    Console.WriteLine("Ingrese el termino a operar");
                    entradaNum = Console.ReadLine();
                } while (!double.TryParse(entradaNum, out num));
            }
            
            
            switch (operacion)
            {
                case 1:
                    calc.Sumar(num);
                    break;
                case 2:
                    calc.Restar(num);
                    break;
                case 3:
                    calc.Multiplicar(num);
                    break;
                case 4:
                    calc.Dividir(num);
                    break;
                case 5:
                    calc.Limpiar(num);
                    break;
            }
            Console.WriteLine("\nResultado: " + calc.Resultado);
            Console.WriteLine("\n\nDesea Terminar de operar? (Y/N):");
            salida = Console.ReadLine();
            if (salida == "Y")
            {
                Console.WriteLine("Resultado Final: " + calc.Resultado);
            }
        }
        
    }
    
}