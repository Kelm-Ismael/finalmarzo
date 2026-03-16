using System;
using System.Collections.Generic;

namespace Entidades
{
    public static class Comercio
    {
        private static List<Empleado> empleados = new();
        private static List<Venta> ventas = new();

        internal static void AddEmpleado(Empleado empleado)
        {
            if (empleado is null)
                throw new ArgumentNullException(nameof(empleado));

            empleados.Add(empleado);
        }

        internal static void AddVenta(Venta venta)
        {
            if (venta is null)
                throw new ArgumentNullException(nameof(venta));

            ventas.Add(venta);
        }

        public static List<Empleado> GetEmpleados()
        {
            return new List<Empleado>(empleados); // evita modificar la lista interna
        }

        public static List<Venta> GetVentas(DateTime fechainicial, DateTime fechafinal)
        {
            if (fechainicial > fechafinal)
                throw new ArgumentException("La fecha inicial debe ser menor a la fecha final");

            List<Venta> resultado = new();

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

//using Entidades;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Entidades
//{
//    public static class Comercio
//    {
//        private static List<Empleado> empleados = new List<Empleado>();
//        private static List<Venta> ventas = new List<Venta>();

//        internal static void AddEmpleado(Empleado empleado)
//        {
//            empleados.Add(empleado);
//        }

//        internal static void AddVenta(Venta venta)
//        {
//            ventas.Add(venta);
//        }

//        public static List<Empleado> GetEmpleados()
//        {
//            return empleados;
//        }



//        public static List<Venta> GetVentas(DateTime fechainicial, DateTime fechafinal)
//        {
//            if (fechainicial > fechafinal)
//                throw new ArgumentException("La fecha inicial debe ser menor a la fecha final");

//            List<Venta> resultado = new List<Venta>();

//            foreach (Venta venta in ventas)
//            {
//                if (venta.Fecha >= fechainicial && venta.Fecha <= fechafinal)
//                {
//                    resultado.Add(venta);
//                }

//            }
//            return resultado;
//        }



//    }
//}
