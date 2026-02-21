namespace Clave
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Faltan llenar espacios");
            }
            Clave miClave = new Clave();
            miClave.Nombre = textBox1.Text;
            miClave.Apellido = textBox2.Text;
            miClave.Dia = textBox3.Text;
            miClave.Mes = textBox4.Text;
            miClave.Año = textBox5.Text;

            string resultadoClave = miClave.GenerarClave();
            MessageBox.Show("Clave Generada" + resultadoClave);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }
    }
}
