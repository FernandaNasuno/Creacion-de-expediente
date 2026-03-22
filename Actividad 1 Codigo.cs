using System;

class Program
{
    static void Main(string[] args)
    {
        // Declaración de variables
        string nombre;
        string edad;
        string fechaNac;
        string carrera;
        string salir;

        Console.WriteLine("Bienvenidos a UMI/Universidad Corporativa Coppel");
        Console.WriteLine("\nIngresa los datos Correspondientes.");

        Console.Write("\nNombre completo: ");
        nombre = Console.ReadLine();

        Console.Write("Edad: ");
        edad = Console.ReadLine();

        Console.Write("Fecha de nacimiento (DD/MM/AAAA): ");
        fechaNac = Console.ReadLine();

        Console.Write("Carrera a la que deseas ingresar: ");
        carrera = Console.ReadLine();

        Console.WriteLine("\n\nGracias " + nombre + " Por Formar Parte de UMI/Universidad Corporativa Coppel.");
        Console.WriteLine("Bienvenido a la carrera de " + carrera + ".");

        Console.WriteLine("\n--- Datos capturados ---");
        Console.WriteLine("Nombre: " + nombre);
        Console.WriteLine("Edad: " + edad);
        Console.WriteLine("Fecha de nacimiento: " + fechaNac);
        Console.WriteLine("Carrera asignada: " + carrera);

        Console.WriteLine("\nPresione Enter para salir.");
        salir = Console.ReadLine();
    }
}
