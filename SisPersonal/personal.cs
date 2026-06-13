using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

namespace EspacioPersonal;

public class Personal
{
    public enum Cargos
    {
        Auxiliar, //0
        Administrativo, //1
        Ingeniero, //2
        Especialista, //3
        Investigador //4
    }


    private string nombre;
    private string apellido;
    private DateTime fechaDeNacimiento;
    private char estadoCivil;
    private DateTime fechaIngreso;
    private double sueldoBasico;
    private Cargos cargo;
    private int antiguedad;
    private int edad;
    private int aniosParaJubilarse;

    public global::System.String Nombre { get => nombre; set => nombre = value; }
    public global::System.String Apellido { get => apellido; set => apellido = value; }
    public DateTime FechaDeNacimiento { get => fechaDeNacimiento; set => fechaDeNacimiento = value; }
    public global::System.Char EstadoCivil { get => estadoCivil; set => estadoCivil = value; }
    public DateTime FechaIngreso { get => fechaIngreso; set => fechaIngreso = value; }
    public global::System.Double SueldoBasico { get => sueldoBasico; set => sueldoBasico = value; }
    public Cargos Cargo { get => cargo; set => cargo = value; }
    public int Antiguedad{
        get
        {
            DateTime diaActual = System.DateTime.Today;
            TimeSpan antiguedad = diaActual  -  this.FechaIngreso;
            int antiguedadEnAnios = (int)(antiguedad.TotalDays / 365);
            return  antiguedadEnAnios;
        }
        
    }
    public int Edad{
        get
        {
            DateTime diaActual = System.DateTime.Today;
            TimeSpan edadEnTiempo = diaActual  -  this.FechaDeNacimiento;
            int edad = (int)(edadEnTiempo.TotalDays / 365);
            return  edad;
        }
    }
    public int AniosParaJubilarse{
        get
        {
            return 65 - this.edad;
        }
    }
    public double CalcularSalario()
    {
        double adicional;
        
        if (this.Antiguedad >= 19)
        {
            adicional = this.SueldoBasico * (0.01 * this.Antiguedad);
        }
        else
        {
            adicional = SueldoBasico * 0.25;
        }
        if (this.Cargo == Cargos.Ingeniero || this.Cargo == Cargos.Especialista)
        {
            adicional *= 1.5;
        }
        if (this.EstadoCivil == 'c')
        {
            adicional += 150000;
        }

        return this.SueldoBasico + adicional;
    }

}