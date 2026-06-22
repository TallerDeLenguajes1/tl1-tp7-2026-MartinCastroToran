using EspacioPersonal;
using Microsoft.Win32.SafeHandles;

internal class Program
{
    private static void Main(string[] args)
    {
        Personal[] listaEmpleados = new Personal[3];

        // Juan Perez
        listaEmpleados[0] = new Personal();
        listaEmpleados[0].Nombre = "Juan";
        listaEmpleados[0].Apellido = "Pérez";
        listaEmpleados[0].FechaDeNacimiento = new DateTime(1990, 5, 12);
        listaEmpleados[0].EstadoCivil = 'S'; // Soltero
        listaEmpleados[0].FechaIngreso = new DateTime(2022, 3, 1); // Hace más de 4 años en 2026
        listaEmpleados[0].SueldoBasico = 1500.00;
        listaEmpleados[0].Cargo = Personal.Cargos.Ingeniero;

        // Maria Gomez
        listaEmpleados[1] = new Personal();
        listaEmpleados[1].Nombre = "María";
        listaEmpleados[1].Apellido = "Gómez";
        listaEmpleados[1].FechaDeNacimiento = new DateTime(1985, 11, 23);
        listaEmpleados[1].EstadoCivil = 'C'; // Casada
        listaEmpleados[1].FechaIngreso = new DateTime(2025, 1, 15); // Hace poco más de un año
        listaEmpleados[1].SueldoBasico = 1200.00;
        listaEmpleados[1].Cargo = Personal.Cargos.Administrativo;

        //Carlos Lopez
        listaEmpleados[2] = new Personal();
        listaEmpleados[2].Nombre = "Carlos";
        listaEmpleados[2].Apellido = "López";
        listaEmpleados[2].FechaDeNacimiento = new DateTime(1995, 2, 8);
        listaEmpleados[2].EstadoCivil = 'D'; // Divorciado
        listaEmpleados[2].FechaIngreso = new DateTime(2026, 2, 10); // Ingreso reciente (unos meses)
        listaEmpleados[2].SueldoBasico = 2000.00;
        listaEmpleados[2].Cargo = Personal.Cargos.Especialista;

        double totalSueldos = CalcularSalarios(listaEmpleados);
        Console.WriteLine("Total de sueldos a pagar: $" + totalSueldos);

        MostrarProximoAJubilar(listaEmpleados);
    }

    public static void MostrarProximoAJubilar(Personal[] listaPersonal)
    {
        Personal proximoAJubilar = listaPersonal[0];

        foreach (var empleado in listaPersonal)
        {
            if(empleado.AniosParaJubilarse > proximoAJubilar.AniosParaJubilarse)
            {
                proximoAJubilar = empleado;
            }
        }
        Console.WriteLine("Datos del empleado mas proximo a jubilarse: ");
        Console.WriteLine("Antiguedad: " + proximoAJubilar.Antiguedad);
        Console.WriteLine("Edad: " + proximoAJubilar.Edad);
        Console.WriteLine("Años para jubilarse: " + proximoAJubilar.AniosParaJubilarse);
        Console.WriteLine("Salario Mensual: " + proximoAJubilar.CalcularSalario());

    }

    public static double CalcularSalarios(Personal[] listaPersonal)
    {
        double total = 0;
        foreach (var empleado in listaPersonal)
        {
            total += empleado.CalcularSalario();
        }
        return total;
    }
}