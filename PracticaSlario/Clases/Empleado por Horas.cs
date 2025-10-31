using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaSlario.Clases
{
    internal class Empleado_por_Horas:Empleado
    {
        public int horas_trabajadas;
        public double tarifa_por_hora = 50;

        public override double calcularSalario()
        {
            return horas_trabajadas * tarifa_por_hora;
        }

        public override string mostrarInfo()
        {
            return "nombre: " + nombre + "Id: " + id + "Horas Trabajadas: " + horas_trabajadas;
        }
    }
}
