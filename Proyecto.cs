using System;

class Program
{
    static void Main()
    {
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("  1. Ficha Médica del Paciente            ");
            Console.WriteLine("  2. Sistema de Triaje Médico             ");
            Console.WriteLine("  3. Menú de Servicios Clínicos           ");
            Console.WriteLine("  4. Control de Vacunación Semanal        ");
            Console.WriteLine("  5. Registro de Turnos                   ");
            Console.WriteLine("  6. Inventario de Medicamentos           ");
            Console.WriteLine("  7. Calculadora de Dosis Médica          ");
            Console.WriteLine("  8. Registro de Historia Clínica         ");
            Console.WriteLine("  9. Perfil de Pacientes                  ");
            Console.WriteLine(" 10. Sistema de Citas con Login           ");
            Console.WriteLine("  0. Salir                                ");
            Console.Write("\n> Seleccione una opción: ");

            try { opcion = int.Parse(Console.ReadLine()!); }
            catch { Console.WriteLine("Error: Solo números."); Console.ReadKey(); continue; }

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    Console.WriteLine(@"
using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        string nombre;
        int edad;
        double peso, estatura;
        DateTime fechaRegistro = DateTime.Now;

        Console.Write(""Ingrese el nombre del paciente: "");
        nombre = Console.ReadLine()!;

        Console.Write(""Ingrese la edad: "");
        edad = int.Parse(Console.ReadLine()!);

        Console.Write(""Ingrese el peso del paciente: "");
        peso = double.Parse(Console.ReadLine()!.Replace("","", "".""), CultureInfo.InvariantCulture);

        Console.Write(""Ingrese la estatura del paciente: "");
        estatura = double.Parse(Console.ReadLine()!.Replace("","", "".""), CultureInfo.InvariantCulture);

        Console.Write(""¿El paciente cuenta con seguro? (S/N): "");
        string respuesta = Console.ReadLine()!.ToUpper();
        bool tieneSeguro = respuesta == ""S"";

        double imc = peso / (estatura * estatura);
        string clasificacion;

        if (imc < 18.5) clasificacion = ""Bajo peso"";
        else if (imc < 25) clasificacion = ""Peso normal"";
        else if (imc < 30) clasificacion = ""Sobrepeso"";
        else clasificacion = ""Obesidad"";

        Console.WriteLine(""Fecha: "" + fechaRegistro);
        Console.WriteLine(""Nombre: "" + nombre);
        Console.WriteLine(""Edad: "" + edad + "" años"");
        Console.WriteLine(""IMC: "" + imc.ToString(""0.0"") + "" ("" + clasificacion + "")"");
        Console.WriteLine(""Seguro: "" + (tieneSeguro ? ""Sí"" : ""No""));
    }
}");
                    break;

                case 2:
                    Console.WriteLine(@"
using System;

class TriajeSystem
{
    static void Main()
    {
        Console.WriteLine(""== SISTEMA DE TRIAJE MÉDICO =="");

        Console.Write(""Ingrese la temperatura del paciente (°C): "");
        double temperatura = double.Parse(Console.ReadLine());

        Console.Write(""Ingrese la presión sistólica (mmHg): "");
        double presion = double.Parse(Console.ReadLine());

        string color, recomendacion;

        if (temperatura >= 39 || presion < 90)
        {
            color = ""ROJO (CRITICO)"";
            recomendacion = ""Requiere atención inmediata."";
        }
        else if (temperatura >= 37.5 || presion < 120)
        {
            color = ""AMARILLO (Urgente)"";
            recomendacion = ""Consultar con el médico lo antes posible."";
        }
        else
        {
            color = ""VERDE (Estable)"";
            recomendacion = ""Paciente estable. Monitoreo de rutina."";
        }

        Console.WriteLine($""Temperatura: {temperatura} °C"");
        Console.WriteLine($""Presión: {presion} mmHg"");
        Console.WriteLine($""Clasificación: {color}"");
        Console.WriteLine($""Recomendación: {recomendacion}"");
    }
}");
                    break;

                case 3:
                    Console.WriteLine(@"
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(""1. Consulta"");
        Console.WriteLine(""2. Laboratorio"");
        Console.WriteLine(""3. Rayos X"");
        Console.WriteLine(""4. Farmacia"");
        Console.WriteLine(""5. Salir"");

        int opcion = Convert.ToInt32(Console.ReadLine());

        switch (opcion)
        {
            case 1: Console.WriteLine(""Consulta - $50 - 20 min""); break;
            case 2: Console.WriteLine(""Laboratorio - $80 - 30 min""); break;
            case 3: Console.WriteLine(""Rayos X - $120 - 40 min""); break;
            case 4: Console.WriteLine(""Farmacia - Según medicamento - 10 min""); break;
            case 5: Console.WriteLine(""Saliendo...""); break;
            default: Console.WriteLine(""Opción inválida.""); break;
        }
    }
}");
                    break;

                case 4:
                    Console.WriteLine(@"
using System;

class Program
{
    static void Main()
    {
        int total = 0;
        string[] dias = { ""Lunes"", ""Martes"", ""Miércoles"", ""Jueves"", ""Viernes"", ""Sábado"", ""Domingo"" };

        for (int i = 0; i < 7; i++)
        {
            Console.Write($""Vacunas el {dias[i]}: "");
            int vacunas = int.Parse(Console.ReadLine());
            total += vacunas;
        }

        double promedio = total / 7.0;
        Console.WriteLine($""Total: {total}"");
        Console.WriteLine($""Promedio diario: {promedio:F2}"");
    }
}");
                    break;

                case 5:
                    Console.WriteLine(@"
using System;

class Program
{
    static void Main()
    {
        string continuar = ""S"";

        while (continuar.ToUpper() == ""S"")
        {
            Console.Write(""Ingrese número de turno: "");
            int turno = int.Parse(Console.ReadLine()!);

            while (turno <= 0)
            {
                Console.WriteLine(""Error: El turno debe ser mayor a 0."");
                Console.Write(""Ingrese número de turno: "");
                turno = int.Parse(Console.ReadLine()!);
            }

            Console.WriteLine(""Turno "" + turno + "" registrado."");
            Console.Write(""¿Desea continuar? (S/N): "");
            continuar = Console.ReadLine()!;
        }

        Console.WriteLine(""Programa finalizado."");
    }
}");
                    break;

                case 6:
                    Console.WriteLine(@"
using System;

class Program
{
    static void Main()
    {
        string[] medicamentos = new string[5];
        int[] cantidades = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write(""Medicamento "" + (i + 1) + "": "");
            medicamentos[i] = Console.ReadLine();
            Console.Write(""Cantidad: "");
            cantidades[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine(""===== INVENTARIO ====="");
        for (int i = 0; i < 5; i++)
            Console.WriteLine(medicamentos[i] + "" - Stock: "" + cantidades[i]);

        int menorStock = cantidades[0];
        int posicionMenor = 0;

        for (int i = 1; i < 5; i++)
            if (cantidades[i] < menorStock)
            {
                menorStock = cantidades[i];
                posicionMenor = i;
            }

        Console.WriteLine(""Menor stock: "" + medicamentos[posicionMenor] + "" - "" + menorStock);
    }
}");
                    break;

                case 7:
                    Console.WriteLine(@"
using System;

class Program
{
    static double CalcularDosis(double peso, double dosisPorKg)
    {
        return peso * dosisPorKg;
    }

    static void MostrarResultado(string nombre, double dosis)
    {
        Console.WriteLine(""Paciente: "" + nombre);
        Console.WriteLine(""Dosis recomendada: "" + dosis + "" mg"");
    }

    static void Main()
    {
        Console.Write(""Nombre del paciente: "");
        string nombre = Console.ReadLine();

        Console.Write(""Peso (kg): "");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.Write(""Dosis por kg (mg): "");
        double dosisPorKg = Convert.ToDouble(Console.ReadLine());

        double dosisFinal = CalcularDosis(peso, dosisPorKg);
        MostrarResultado(nombre, dosisFinal);
    }
}");
                    break;

                case 8:
                    Console.WriteLine(@"
using System;

class Program
{
    static int LeerHistoriaClinica()
    {
        int numero;
        bool valido = false;

        do
        {
            try
            {
                Console.Write(""Ingrese el número de historia clínica: "");
                numero = Convert.ToInt32(Console.ReadLine());
                valido = true;
                return numero;
            }
            catch
            {
                Console.WriteLine(""Error: Debe ingresar solo números."");
            }
        } while (!valido);

        return 0;
    }

    static void Main()
    {
        int historia = LeerHistoriaClinica();
        Console.WriteLine(""Historia clínica registrada: "" + historia);
    }
}");
                    break;

                case 9:
                    Console.WriteLine(@"
using System;

class Paciente
{
    private string nombre;
    private int edad;
    private string genero;

    public string GetNombre() { return nombre; }
    public void SetNombre(string nombre) { this.nombre = nombre; }
    public int GetEdad() { return edad; }
    public void SetEdad(int edad) { this.edad = edad; }
    public string GetGenero() { return genero; }
    public void SetGenero(string genero) { this.genero = genero; }

    public void MostrarPerfil()
    {
        Console.WriteLine(""Nombre: "" + nombre);
        Console.WriteLine(""Edad: "" + edad + "" años"");
        Console.WriteLine(""Género: "" + genero);
    }
}

class Program
{
    static void Main()
    {
        Paciente p1 = new Paciente();
        Paciente p2 = new Paciente();

        Console.Write(""Nombre p1: ""); p1.SetNombre(Console.ReadLine());
        Console.Write(""Edad p1: "");  p1.SetEdad(int.Parse(Console.ReadLine()));
        Console.Write(""Género p1: ""); p1.SetGenero(Console.ReadLine());

        Console.Write(""Nombre p2: ""); p2.SetNombre(Console.ReadLine());
        Console.Write(""Edad p2: "");  p2.SetEdad(int.Parse(Console.ReadLine()));
        Console.Write(""Género p2: ""); p2.SetGenero(Console.ReadLine());

        p1.MostrarPerfil();
        p2.MostrarPerfil();
    }
}");
                    break;

                case 10:
                    Console.WriteLine(@"
using System;
using System.Collections.Generic;

class Usuario { public string user; public string pass; }
class Cita    { public string paciente; public string fecha; }

class Program
{
    static void Main()
    {
        Usuario u = new Usuario();
        List<Cita> citas = new List<Cita>();

        Console.Write(""Cree su usuario: "");    u.user = Console.ReadLine();
        Console.Write(""Cree su contraseña: ""); u.pass = Console.ReadLine();

        Console.Write(""Usuario: "");    string user = Console.ReadLine();
        Console.Write(""Contraseña: ""); string pass = Console.ReadLine();

        if (user != u.user || pass != u.pass)
        {
            Console.WriteLine(""Credenciales incorrectas."");
            return;
        }

        int opcion = 0;
        do
        {
            Console.WriteLine(""1. Registrar Cita"");
            Console.WriteLine(""2. Ver Citas"");
            Console.WriteLine(""3. Salir"");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Cita c = new Cita();
                Console.Write(""Paciente: ""); c.paciente = Console.ReadLine();
                Console.Write(""Fecha: "");    c.fecha    = Console.ReadLine();
                citas.Add(c);
                Console.WriteLine(""Cita registrada."");
            }
            else if (opcion == 2)
            {
                foreach (var c in citas)
                    Console.WriteLine(""Paciente: "" + c.paciente + "" | Fecha: "" + c.fecha);
            }
        } while (opcion != 3);
    }
}");
                    break;

                case 0:
                    Console.WriteLine("¡Hasta luego!");
                    break;

                default:
                    Console.WriteLine("Opción inválida. Ingrese un número del 0 al 10.");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }
}
