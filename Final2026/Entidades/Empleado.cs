using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public abstract class Empleado
    {
        private string nombre;
        private decimal sueldoBase;
        private decimal porcentajeComision;
        

        public string Nombre
        {
            get => nombre;
            set 
            {
                if (value.Length < 3)
                    throw new ArgumentException("El nombre debe tener al menos 3 caracteres");

                nombre = value;
            }
        }

        public decimal SueldoBase
        {
            get => sueldoBase;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El sueldo base no puede ser negativo");
                sueldoBase = value;
            }

        }

        public decimal PorcentajeComision
        {
            get => porcentajeComision;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("El porcentaje de comisión debe estar entre 0 y 100");
                porcentajeComision = value;
            }
        }

        public Empleado(string nombre)
        {
            Nombre = nombre;
            Comercio.AddEmpleado(this);
        }

        public Empleado(string nombre, decimal sueldoBase, decimal comision) : this(nombre)
        {
           
            SueldoBase = sueldoBase;
            porcentajeComision = comision;
            //Comercio.AddEmpleado(this);

        }


        public abstract decimal Mensualidad(ushort año, byte mes);
    


        public override string ToString()
        {
            return $"Nombre: {Nombre}";
        }


    }
}
