using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaSlario.Clases
{
    internal class Empleado_tiempo_completo:Empleado
    {
        public double salario;
        public int dias_trabajados;
        public override double calcularSalario()
        {
            salario =  salario_base + (salario_base * 0.10);
            return salario;
        }
        public override string mostrarInfo()
        {
            return "nombre: " + nombre + "Id: " + id + "dias trabajados: " + dias_trabajados + "Salario: " + salario;
        }
    }
}
