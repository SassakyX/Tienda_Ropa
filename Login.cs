using System;
using System.Diagnostics.Eventing.Reader;
using Azure.Identity;
using pruebaventas;
using pruebaventas.Logica_de_negocios;
using SistemaDeVentas.Logica;
namespace SistemaDeVentas
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
            panel1.BackColor = Color.FromArgb(128, Color.White);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Resize += Form1_Resize;


            ///////////////////////////////////////

            var (usuario, contrasenahash, tipousuario) = Session.GetSession();
            var loginServicio = new SistemaDeVentasLog.LoginServicio();

            if (!string.IsNullOrEmpty(usuario) && !string.IsNullOrEmpty(tipousuario) && !string.IsNullOrEmpty(contrasenahash))
            {
                if (loginServicio.ValidarSesionAutomatica(contrasenahash, usuario))
                {
                    Form1 sistemaventas = null;
                    if (tipousuario == "Admin")
                    {
                        sistemaventas = new Form1("Admin");

                        
                    }
                    else
                    {
                        sistemaventas = new Form1("Vendedor");

                       
                    }
                    if (sistemaventas != null)
                    {
                        sistemaventas.actualizarnombre(usuario);
                        this.Hide();
                        sistemaventas.ShowDialog();
                       
                    }
                }
                else
                {
                    MessageBox.Show("\"Error al validar la sesión. Contraseña incorrecta.\", \"Error\", MessageBoxButtons.OK, MessageBoxIcon.Error");
                }

            }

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

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Usuario = textBox1.Text;
            string contraseña = textBox2.Text;
            var loginServicio = new SistemaDeVentasLog.LoginServicio();


            bool loginValido = loginServicio.ValidarLog(Usuario, contraseña);


            if (loginValido)
            {
                var usuarioactual = loginServicio.UsuarioRep.ObtenerUsuarioPorNombre(Usuario);


                if (usuarioactual != null)
                {
                    Session.GuardarSesion(usuarioactual.Usuario, usuarioactual.Contraseña, usuarioactual.TipoUsuario);
                    Form1 sistemaventas = null;
                    if (usuarioactual.TipoUsuario == "Admin")
                    {   
                       sistemaventas = new Form1("Admin");
                        MessageBox.Show("Login Admin Exitoso", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                       
                    }
                    else if (usuarioactual.TipoUsuario == "Vendedor")
                    {   
                        sistemaventas = new Form1("Vendedor");
                        MessageBox.Show("Login vendedor Exitoso", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                    }
                    if (sistemaventas != null)
                    {
                        sistemaventas.actualizarnombre(Usuario);
                        this.Hide();
                        textBox1.Clear();
                        textBox2.Clear();
                        sistemaventas.ShowDialog();

                        this.Show();    

                        
                    }
                }
            
            }
            else
            {
                //Fallo del login 
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registro_de_usuario registro = new Registro_de_usuario();
            registro.Show();
        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }
    }
}   
