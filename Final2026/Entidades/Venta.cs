using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Venta
    {
        private DateTime fecha;
        private decimal monto;
        private Vendedor vendedor;

        public DateTime Fecha
        {
            get => fecha;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("La fecha no puede ser futura");
                fecha = value;
            }
        }
        public decimal Monto
        {
            get => monto;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El monto no puede ser negativo");
                monto = value;

            }
        }
        public Vendedor Vendedor
        {
            get => vendedor;
            set
            {
                value.AddVenta(this);
                
                vendedor = value;
            }
        }
        


        public Venta(DateTime fecha, decimal monto, Vendedor vendedor)
        {
            Fecha = fecha;
            Monto = monto;
            Vendedor = vendedor;
            vendedor.AddVenta(this);
            Comercio.AddVenta(this);

        }


        public override string ToString()
        {
            return $"fecha: {Fecha} - Monto: {Monto}";
        }



    }
}
