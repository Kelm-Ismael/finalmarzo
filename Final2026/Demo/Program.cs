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

            // Crear vendedores
            Vendedor v1 = new("Juan", gerente);
            Vendedor v2 = new("Ana", gerente);
            Vendedor v3 = new("Luis", gerente);

            // mostrar vendedores
            Console.WriteLine("VENDEDORES\n");
            foreach (Vendedor vendedor in gerente.GetVendedor())
            {
                Console.WriteLine(vendedor);
                Console.WriteLine();
            }



            // Crear ventas
            Venta venta1 = new(new DateTime(2025, 5, 10), 500m, v1);
            Venta venta2 = new(new DateTime(2025, 5, 12), 300m, v2);
            Venta venta3 = new(new DateTime(2025, 5, 15), 400m, v3);
            Venta venta4 = new(new DateTime(2025, 5, 20), 250m, v1);
            Venta venta5 = new(new DateTime(2025, 5, 25), 350m, v2);

            // Registrar ventas en el comercio

            //Comercio.AddEmpleado(gerente);
            //Comercio.AddEmpleado(v1);
            //Comercio.AddEmpleado(v2);
            //Comercio.AddEmpleado(v3);



            // ----- GERENTE -----
            Console.WriteLine("GERENTE\n");
            Console.WriteLine(gerente);
            Console.WriteLine();

            //// ----- VENDEDORES -----
            //Console.WriteLine("VENDEDORES\n");

            //foreach (Vendedor vendedor in gerente.GetVendedores())
            //{
            //    Console.WriteLine(vendedor);
            //    Console.WriteLine();
            //}

            // ----- EMPLEADOS -----
            Console.WriteLine("EMPLEADOS\n");

            foreach (Empleado empleado in Comercio.GetEmpleados())
            {
                Console.WriteLine(empleado);
                Console.WriteLine("Mensualidad: " + empleado.Mensualidad(2025, 5));
                Console.WriteLine();
            }

            // ----- VENTAS -----
            Console.WriteLine("VENTAS\n");

            foreach (Venta venta in Comercio.GetVentas(
                new DateTime(2025, 5, 1),
                new DateTime(2025, 5, 31)))
            {
                Console.WriteLine(venta);
            }

            // ----- PRUEBA EXCEPCION -----
            Vendedor error = new("Jo", gerente);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}