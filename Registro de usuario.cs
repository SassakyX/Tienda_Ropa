using SistemaDeVentas.Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SistemaDeVentas
{
    public partial class Registro_de_usuario : Form
    {
        public Registro_de_usuario()
        {
            InitializeComponent();
            panel1.BackColor = Color.FromArgb(128, Color.White);

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Resize += Form1_Resize;
            comboBox1.Items.Add("Vendedor");
            comboBox1.Items.Add("Admin");
            comboBox1.SelectedIndex = 0;
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            // Centrar el panel dentro del formulario
            CenterPanel();
        }
  
        // Método que centra el panel dentro del formulario
        private void CenterPanel()
        {
            // Calcular la posición para centrar el panel dentro del formulario
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;

            // Establecer la nueva posición del panel
            panel1.Location = new Point(x, y);
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.White, 2))
            {
                e.Graphics.DrawRectangle(pen, panel1.ClientRectangle);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar= '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = textBox1.Text;
            string contraseña = textBox2.Text;
            string TipoUsuario = comboBox1.Text;
            //Verificarcion de campos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña) || string.IsNullOrWhiteSpace(TipoUsuario))
            {
                MessageBox.Show("Por favor complete todos los campos");
                return;
            }
            var loginServicio = new SistemaDeVentasLog.LoginServicio();
            bool exito = loginServicio.registrarusuario(usuario, contraseña, TipoUsuario);
            if (exito)
            {
                MessageBox.Show("Usario Registrado de manera exitosa");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al registrar usuario");
            }
     
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
    
            string tipoUsuario = comboBox1.SelectedItem.ToString();
            if (string.IsNullOrEmpty(tipoUsuario))
            {
                MessageBox.Show("Por favor, seleccione un tipo de usuario.");
                return;
            }
        }
    }
}
