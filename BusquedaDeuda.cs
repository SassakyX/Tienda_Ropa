using pruebaventas.Models;
using SistemaDeVentas.Logica;
using SistemaDeVentas.Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SistemaDeVentas.Logica.SistemaDeVentasLog;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;

namespace pruebaventas
{
    public partial class BusquedaDeuda : Form
    {
        sistemadeventasrepository deudas = new sistemadeventasrepository();
        public TextBox TextBoxDeuda => textBox5; // Propiedad pública
        public DataGridView DataGridProductos => dataGridViewProductosV;
        public BusquedaDeuda()
        {

            InitializeComponent();

        }

        private void busquedadeuda_Load(object sender, EventArgs e)
        {
            
            deudas.CargarClientes(comboBoxDeudas);
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nombrecliente = comboBoxDeudas.SelectedItem.ToString();
        
            Deuda deuda = deudas.obtenerdatospordeuda(nombrecliente);
            if (deuda != null)
            {
                textBox1.Text = deuda.FechaDeuda.ToString("dd/MM/yyyy");
                textBox3.Text = deuda.Telefono;
                textBox4.Text = deuda.Dni;
                textBox5.Text = deuda.Deudatotal.ToString("C2",CultureInfo.CreateSpecificCulture("es-PE"));
                deudas.CargarProductosPorCliente(dataGridViewProductosV, nombrecliente);
                deudas.cargarpagoscliente(dataGridView2, nombrecliente);


            }
            else
            {
                MessageBox.Show("No se encontraron deudas");
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {   if (comboBoxDeudas.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccióne un cliente");
                return;
            }
            else
            {
                string nombrecliente = comboBoxDeudas.SelectedItem.ToString();

                Pagos pagos = new Pagos(nombrecliente, dataGridViewProductosV);
                pagos.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBoxDeudas.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione un usuario");
                return ;
            }
            else
            { 

                string nombrecliente = comboBoxDeudas.SelectedItem.ToString();

            Deuda deuda = deudas.obtenerdatospordeuda(nombrecliente);
            if (deuda != null)
            {
                textBox5.Text = deuda.Deudatotal.ToString("C2",CultureInfo.CreateSpecificCulture("es-PE"));
            }
            deudas.cargarpagoscliente(dataGridView2, nombrecliente);
        }
        }
    }
}
