using pruebaventas;
using SistemaDeVentas.Logica;
using pruebaventas.Logica_de_negocios;
using SistemaDeVentas.Models;
using System.Runtime.Serialization;
using SistemaDeVentas;
using System.Drawing.Printing;
namespace pruebaventas
{
    public partial class Form1 : Form
    {
        private string tipoUsuario;
        private bool cerrarSesion = false;
        public Form1(string tipoUsuario)
        {
            InitializeComponent();

            this.FormClosing += Form1_FormClosing;
            this.tipoUsuario = tipoUsuario;
            if (tipoUsuario == "Vendedor")
            {
                linkLReportes.Visible = false;
                pictureBox4.Visible = false;
                linkDeudas.Visible = false;
                linkLInventario.Visible = false;
                pictureBox1.Visible = true;
                pictureBox4.Visible = false;
                pictureBox2.Visible = false;
            }


        }
        private void Form1_Load(object sender, EventArgs e)
        {   //Maximizar el formulario completo (Pendiente)
            this.WindowState = FormWindowState.Maximized; // Maximiza el formulario




            // Configura panelVentas (área principal) para ocupar el resto del espacio disponible


        }

        public void actualizarnombre(string usuario)
        {
            label1.Text = usuario;
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void linkLVenta_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new FormVentas());
        }

        private void AbrirFormVentas(object FormVentas)
        {
            if (this.panelVentas.Controls.Count > 0)
                this.panelVentas.Controls.RemoveAt(0);
            Form v = FormVentas as Form;
            v.TopLevel = false;
            v.Dock = DockStyle.Fill;
            this.panelVentas.Controls.Add(v);
            this.panelVentas.Tag = v;
            v.Show();

        }

        private void panelVentas_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLReportes_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new Registro());
        }

        private void linkLCerrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            cerrarSesion = true;
            Session.cerrarsesión();

            this.Close();


        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void linkLInventario_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new FormInventario());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            AbrirFormVentas(new FormInventario());
        }

        private void linkDeudas_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new BusquedaDeuda());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void linkLAgregar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new FormAgregar());
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!cerrarSesion) // Si el usuario hizo clic en la "X"
            {
                Application.Exit(); // Cerrar toda la aplicación
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new Cotizacion());
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            AbrirFormVentas(new Cotizacion());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            AbrirFormVentas(new FormAgregar());
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            AbrirFormVentas(new FormVentas());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AbrirFormVentas(new BusquedaDeuda());
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void linkLReportes_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AbrirFormVentas(new Registro());
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            AbrirFormVentas(new Registro());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cerrarSesion = true;
            Session.cerrarsesión();

            this.Close();
        }
    }
}
