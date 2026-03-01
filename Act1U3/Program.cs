using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Función que valida y retorna la cantidad
        int cantidad = SolicitarCantidadPersonas();

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Procedimiento que llena las listas
        SolicitarDatosPersonas(cantidad, nombres, edades);

        Console.WriteLine("\n===== RESULTADOS =====");

        // Si es uno
        if (cantidad == 1)
        {
            if (edades[0] >= 18)
                Console.WriteLine($"{nombres[0]} es mayor de edad.");
            else
                Console.WriteLine($"{nombres[0]} es menor de edad.");
        }
        else
        {
            // Lista general (procedimiento)
            MostrarListaGeneral(nombres, edades);

            // Clasificación (procedimiento)
            MostrarClasificacion(nombres, edades);
        }

        Console.WriteLine("\nPrograma finalizado.");
        Console.ReadKey();
    }

    //FUNCIONES

    static int SolicitarCantidadPersonas()
    {
        int cantidad;

        while (true)
        {
            Console.Write("Ingrese la cantidad de personas (mínimo 1): ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidad) && cantidad >= 1)
                return cantidad;
            else
                Console.WriteLine("Valor inválido. Intente nuevamente.\n");
        }
    }

    static int SolicitarEdad()
    {
        int edad;

        while (true)
        {
            Console.Write("Edad: ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out edad) && edad >= 0)
                return edad;
            else
                Console.WriteLine("Edad inválida. Ingrese un número válido.");
        }
    }

    //PROCEDIMIENTOS

    static void SolicitarDatosPersonas(int cantidad, List<string> nombres, List<int> edades)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            nombres.Add(nombre);

            int edad = SolicitarEdad(); 
            edades.Add(edad);
        }
    }

    static void MostrarListaGeneral(List<string> nombres, List<int> edades)
    {
        Console.WriteLine("\nLista general de personas:");
        for (int i = 0; i < nombres.Count; i++)
        {
            Console.WriteLine($"- {nombres[i]} ({edades[i]} años)");
        }
    }

    static void MostrarClasificacion(List<string> nombres, List<int> edades)
    {
        List<string> mayores = new List<string>();
        List<string> menores = new List<string>();

        for (int i = 0; i < nombres.Count; i++)
        {
            if (edades[i] >= 18)
                mayores.Add($"{nombres[i]} ({edades[i]} años)");
            else
                menores.Add($"{nombres[i]} ({edades[i]} años)");
        }

        if (mayores.Count > 0)
        {
            Console.WriteLine("\nMayores de edad:");
            foreach (var persona in mayores)
                Console.WriteLine("- " + persona);
        }

        if (menores.Count > 0)
        {
            Console.WriteLine("\nMenores de edad:");
            foreach (var persona in menores)
                Console.WriteLine("- " + persona);
        }
    }
}