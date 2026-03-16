using System;
using System.Collections.Generic;

namespace Entidades
{
    public class Vendedor : Empleado
    {
        private Gerente gerente;
        private List<Venta> ventas;

        public Gerente Gerente
        {
            get => gerente;
            set
            {
                gerente = value;

            }
        }

        public Vendedor(string nombre, Gerente gerente) : base(nombre)
        {
            Gerente = gerente;
            ventas = new List<Venta>();
            gerente.AddVendedor(this);
        }

        public Vendedor(string nombre, decimal sueldoBase, decimal comision)
            : base(nombre, sueldoBase, comision)
        {
            ventas = new List<Venta>();
        }


        internal void AddVenta(Venta venta)
        {
            ventas.Add(venta);
        }

        public List<Venta> GetVentas(DateTime fechainicial, DateTime fechafinal)
        {
            if (fechainicial > fechafinal)
                throw new ArgumentException("La fecha inicial debe ser menor a la final");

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

        private decimal CalcularComision(DateTime fechainicial, DateTime fechafinal)
        {
            decimal total = 0;

            foreach (Venta venta in GetVentas(fechainicial, fechafinal))
            {
                total += venta.Monto;
            }

            return total * PorcentajeComision;
        }

        public override decimal Mensualidad(ushort año, byte mes)
        {
            DateTime inicio = new DateTime(año, mes, 1);
            DateTime fin = inicio.AddMonths(1).AddDays(-1);

            return SueldoBase + CalcularComision(inicio, fin);
        }

        public override string ToString()
        {
            return base.ToString() + " | Vendedor";
        }
    }
}