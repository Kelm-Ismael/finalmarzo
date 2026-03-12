using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public static class Comercio
    {
        private static List<Empleado> empleados = new List<Empleado>();
        private static List<Venta> ventas = new List<Venta>();

        internal static void AddEmpleado(Empleado empleado)
        {
            empleados.Add(empleado);
        }

        internal static void AddVenta(Venta venta)
        {
            ventas.Add(venta);
        }

        public static List<Empleado> GetEmpleados()
        {
            return empleados;
        }



        public static List<Venta> GetVentas(DateTime fechainicial, DateTime fechafinal)
        {
            if (fechainicial > fechafinal)
                throw new ArgumentException("La fecha inicial debe ser menor a la fecha final");

            List<Venta> resultado = new List<Venta>();

            foreach (Venta venta in ventas)
            {
                if (venta.Fecha >= fechainicial && venta.Fecha <= fechafinal)
                {
                    resultado.Add(venta);
                }

            }
            return resultado;
        }



    }
}
