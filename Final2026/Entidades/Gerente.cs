using Entidades;

namespace Entidades
{
    public class Gerente : Empleado
    {

        private List<Vendedor> vendedores;
        private Vendedor vendedor;
        public Vendedor Vendedor
        {
            get => vendedor;
            set
            {
                if (value == null)
                    throw new ArgumentException("El vendedor no puede ser nulo");
                vendedor = value;
            }
        }

        public Gerente(string nombre, decimal sueldobase, decimal porcentajecomision) : base(nombre, sueldobase, porcentajecomision)
        {
            vendedores = new List<Vendedor>();
        }

        internal void AddVendedor(Vendedor vendedor)
        {
            vendedores.Add(vendedor);
        }

        public List<Vendedor> GetVendedor()
        {
            return vendedores;
        }

        private decimal CalcularComision(DateTime fechaInicial, DateTime FechaFinal)
        {
            decimal totalVentas = 0;

            foreach (Vendedor vendedor in vendedores)
            {
                foreach (Venta venta in vendedor.GetVentas(fechaInicial,FechaFinal))
                {
                    totalVentas += venta.Monto;
                }
            }

            return totalVentas * PorcentajeComision;
        }

        public override decimal Mensualidad(ushort año, byte mes)
        {

            DateTime inicio = new DateTime(año, mes, 1);
            DateTime fin = inicio.AddMonths(1).AddDays(-1);

            return SueldoBase + CalcularComision(inicio, fin);

        }

        //public override string ToString()
        //{
        //    return $"Nombre: {base.ToString()} | Gerente";
        //}
        public override string ToString()
        {
            return $"{base.ToString()} | Gerente";
        }

    }
}

