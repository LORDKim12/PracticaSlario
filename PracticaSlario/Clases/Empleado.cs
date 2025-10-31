using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaSlario.Clases
{
    internal class Empleado
    {
        public string? nombre;
        public int id;
        public double salario_base;

        public virtual string mostrarInfo()
        {
            return "nombre: " + nombre + "id: " + id; 
        }
        public virtual double calcularSalario()
        {
            return salario_base;
        }

    }
}
