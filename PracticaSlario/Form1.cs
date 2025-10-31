using PracticaSlario.Clases;

namespace PracticaSlario
{
    public partial class Form1 : Form
    {
        Empleado empleado = new Empleado();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int dias_trabajados;
            if(!int.TryParse(textBox1.Text, out dias_trabajados))
            {
                MessageBox.Show("Ingrese un numero valido en dias trabajados");
                return;
            }
            if (string.IsNullOrEmpty(txtNombre.Text)) {
                MessageBox.Show("Ingrese un nombre ");
                return; }
            }


            else{
                Empleado empleado = new Empleado_tiempo_completo
                {
                    nombre = txtNombre.Text,
                    dias_trabajados = dias_trabajados
                };
            }

            
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {

        }
    }
}
