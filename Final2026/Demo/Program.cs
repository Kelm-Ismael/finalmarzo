using System;
using Entidades;

class Program
{
    static void Main()
    {
        try
        {
            // Crear gerente
            Gerente gerente = new("Carlos", 2000m, 0.10m);

            // Crear vendedores (reciben el gerente)
            Vendedor v1 = new("Juan", gerente);
            Vendedor v2 = new("Ana", gerente);
            Vendedor v3 = new("Luis", gerente);

            // Crear ventas (se requiere un vendedor como argumento)
            Venta venta1 = new(new DateTime(2025, 5, 10), 500m, v1);
            Venta venta2 = new(new DateTime(2025, 5, 12), 300m, v2);
            Venta venta3 = new(new DateTime(2025, 5, 15), 400m, v3);
            Venta venta4 = new(new DateTime(2025, 5, 20), 250m, v1);
            Venta venta5 = new(new DateTime(2025, 5, 25), 350m, v2);




            // Mostrar empleados y mensualidad
            Console.WriteLine("EMPLEADOS\n");

            foreach (var emp in Comercio.GetEmpleados())
            {
                Console.WriteLine(emp);
                Console.WriteLine("Mensualidad: " + emp.Mensualidad(2025, 5));
                Console.WriteLine();
            }

            // Mostrar ventas del mes
            Console.WriteLine("VENTAS\n");

            foreach (var venta in Comercio.GetVentas(
                new DateTime(2025, 5, 1),
                new DateTime(2025, 5, 31)))
            {
                Console.WriteLine(venta);
            }

            // Prueba de excepción
            Vendedor error = new("Jo", gerente);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
