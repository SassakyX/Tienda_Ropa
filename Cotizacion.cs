using DocumentFormat.OpenXml.Drawing;
using pruebaventas.Logica_de_negocios;
using SistemaDeVentas.Logica;
using SistemaDeVentas.Servicios;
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
    //LAPTOP-OM7PO8H9\\SQLEXPRESS
    public partial class Cotizacion : Form
    {
        sistemadeventasrepository rep = new sistemadeventasrepository();
        public Cotizacion()
        {
            // otra forma de instanciar la clase erronea :,v SistemaDeVentaServicios.sistemadeventasrepository rep = new SistemaDeVentaServicios.sistemadeventasrepository();
            InitializeComponent();

            rep.cargarproductoscot(dataGridView1);
        }

        private void Cotizacion_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void Buscar_Click(object sender, EventArgs e)
        {
            if (Buscar.Text == "Buscar")
            {
                Buscar.Text = string.Empty;
            }
        }

        private void Buscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Buscar.Text))
            {
                Buscar.Text = "Buscar";
                rep.cargarproductoscot(dataGridView1);
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == -1)
            {
                dataGridView2.Rows.RemoveAt(e.RowIndex);
                rep.calculartotal(dataGridView2, label1);
            }
        }

        private void dataGridView2_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView2.Columns[2].Index)
            {

                rep.calculartotal(dataGridView2, label1);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExportarPDF pdf = new ExportarPDF();
            pdf.exportar(dataGridView2, label1.Text);
        }

        private void Buscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = Buscar.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(busqueda))
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = $"PRODUCTO like '%{busqueda}%'";
            }
            else
            {
                rep.cargarproductoscot(dataGridView1);
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = new DataGridViewRow();

                foreach (DataGridViewCell cell in dataGridView1.Rows[e.RowIndex].Cells)
                {
                    row.Cells.Add(new DataGridViewTextBoxCell { Value = cell.Value });
                }
                dataGridView2.Rows.Add(row);
            }

        }

        private void Buscar_Click_1(object sender, EventArgs e)
        {
            if (Buscar.Text == "Buscar")
            {
                Buscar.Text = string.Empty;
            }
        }

        private void Buscar_Leave_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Buscar.Text))
            {
                Buscar.Text = "Buscar";
                rep.cargarproductoscot(dataGridView1);
            }
        }
    }
}
