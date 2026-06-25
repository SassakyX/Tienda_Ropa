using pruebaventas.Logica_de_negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;

namespace pruebaventas
{
    public partial class Registro : Form
    {
        private RegistroDeVentas _registroDeVentas;

        decimal totalventa = 0;
        decimal totalganancia = 0;
        public Registro()
        {
            InitializeComponent();


            sistemadeventasrepository ventasRepositorio = new sistemadeventasrepository();

            _registroDeVentas = new RegistroDeVentas(ventasRepositorio, dataGridView1);

        }
        private void Registro_Load(object sender, EventArgs e)
        {
            comboBox1.Items.AddRange(new string[]
            {
        "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
        "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
            });
            comboBox1.SelectedIndex = DateTime.Now.Month - 1;

            totalventa = _registroDeVentas.Calculartotal(dataGridView1, "TOTAL");
            totalganancia = _registroDeVentas.Calculartotal(dataGridView1, "GANANCIA");
            label4.Text = $"S/{totalventa:N2}";
            label5.Text = $"S/{totalganancia:N2}";


        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mesSeleccionado = comboBox1.SelectedIndex + 1; // Índice empieza en 0, los meses en 1
            int añoSeleccionado = dateTimePicker1.Value.Year; // Tomamos el año del DateTimePicker

            string[] meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
                       "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };

            _registroDeVentas.Cargardatosventas(mesSeleccionado, añoSeleccionado);


            if (comboBox1.SelectedIndex >= 0)
            {
                label3.Text = "Ventas del mes: " + meses[comboBox1.SelectedIndex];
                totalventa = _registroDeVentas.Calculartotal(dataGridView1, "TOTAL");
                totalganancia = _registroDeVentas.Calculartotal(dataGridView1, "GANANCIA");
                label4.Text = $"S/{totalventa:N2}";
                label5.Text = $"S/{totalganancia:N2}";
            }

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BuscarPorNombre_TextChanged(object sender, EventArgs e)
        {
            int mesSelect = comboBox1.SelectedIndex + 1;
            int añoselec = dateTimePicker1.Value.Year;
            string busqueda = BuscarPorNombre.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(busqueda))
            {
                _registroDeVentas.Cargardatosventas(mesSelect, añoselec);



            }
            else
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = $"Productos LIKE '%{busqueda}%'";
                totalventa = _registroDeVentas.Calculartotal(dataGridView1, "TOTAL");
                totalganancia = _registroDeVentas.Calculartotal(dataGridView1, "GANANCIA");
                label4.Text = $"S/{totalventa:N2}";
                label5.Text = $"S/{totalganancia:N2}";
            }
        }

        private void BuscarPorNombre_MouseClick(object sender, MouseEventArgs e)
        {
            if (BuscarPorNombre.Text == "Buscar por nombre...")
            {
                BuscarPorNombre.Text = "";

            }
        }

        private void BuscarPorNombre_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(BuscarPorNombre.Text))
            {
                BuscarPorNombre.Text = "Buscar por nombre...";

            }
        }

        private void BuscarPorNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuscarPorNombre.Clear();
                e.SuppressKeyPress = true;

            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectdate = dateTimePicker1.Value.Date;
            string formato = selectdate.ToString("yyyy-MM-dd");

            DataTable dt = (DataTable)dataGridView1.DataSource;

            if (dt != null)
            {
                dt.DefaultView.RowFilter = $"CONVERT(Fecha,'System.DateTime') >= #{formato} 00:00:00# AND CONVERT(Fecha, 'System.DateTime') < #{formato} 23:59:59#";
                totalventa = _registroDeVentas.Calculartotal(dataGridView1, "TOTAL");
                totalganancia = _registroDeVentas.Calculartotal(dataGridView1, "GANANCIA");
                label4.Text = $"S/{totalventa:N2}";
                label5.Text = $"S/{totalganancia:N2}";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                dt.DefaultView.RowFilter = string.Empty;
            }
            comboBox1.SelectedIndex = DateTime.Now.Month - 1;
            totalventa = _registroDeVentas.Calculartotal(dataGridView1, "TOTAL");
            totalganancia = _registroDeVentas.Calculartotal(dataGridView1, "GANANCIA");
            label4.Text = $"S/{totalventa:N2}";
            label5.Text = $"S/{totalganancia:N2}";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string meseleccionado = comboBox1.Text;
            int añoseleccionado = dateTimePicker1.Value.Year;

            string nombrearchivo = "Reporte_de_Ventas_" + meseleccionado;

            ExportarExcel exportar = new ExportarExcel();
            exportar.exportar(dataGridView1, nombrearchivo, label4.Text, label5.Text);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label4_DataContextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
