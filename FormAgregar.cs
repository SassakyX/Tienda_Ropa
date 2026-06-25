using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace pruebaventas
{
    public partial class FormAgregar : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;
        public DataGridView Datainven;

        public FormAgregar()
        {
            InitializeComponent();
            Datainven = new DataGridView(); // Inicializar el DataGridView
            label3.Text = "Precio por unidad: ";
            // Asociar eventos de validación
            txtCodigo.KeyPress += ValidarSoloNumeros;
            txtMayo.KeyPress += ValidarSoloNumerosDecimal;
            txtUnit.KeyPress += ValidarSoloNumerosDecimal;
            txtProducto.TextChanged += ValidarLimiteNombreProducto;
            txtCantidad.KeyPress += ValidarSoloNumerosDecimal;
            txtCantidad.TextChanged += ValidarLimiteStock;
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {

            try
            {
                //if (Imaguen.Image == null)
                //{
                //  MessageBox.Show("Por favor, seleccione una imagen antes de guardar.", "Advertencia", MessageBoxButtons.OK, // MessageBoxIcon.Warning);
                //  return;
                //}


                

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Productos WHERE CODIGO_BARRAS = @codigoBarras";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@codigoBarras", txtCodigo.Text);
                        int count = (int)checkCommand.ExecuteScalar();

                        if (count > 0) // Si ya existe, mostrar un mensaje y salir
                        {
                            MessageBox.Show("El código de barras ya está registrado en otro producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    string query = @"INSERT INTO Productos 
                            (NOMBRE, DESCRIPCIÓN, PRECIO, CODIGO_BARRAS, STOCK, PRECIO_MAYOR) 
                            VALUES (@nombre, @descripcion, @precio, @codigoBarras, @stock, @precioMayor)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nombre", txtProducto.Text);
                        command.Parameters.AddWithValue("@descripcion", txtDetalle.Text);
                        command.Parameters.AddWithValue("@codigoBarras", txtCodigo.Text);
                        command.Parameters.AddWithValue("@stock", decimal.Parse(txtCantidad.Text));
                        command.Parameters.AddWithValue("@precioMayor", decimal.Parse(txtMayo.Text));
                        command.Parameters.AddWithValue("@precio", decimal.Parse(txtUnit.Text));
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Producto agregado correctamente.");
                txtProducto.Clear();
                txtDetalle.Clear();
                txtCodigo.Clear();
                txtCantidad.Clear();
                txtMayo.Clear();
                txtUnit.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar el producto: " + ex.Message);
            }
        }


        public void CargarProductos()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, NOMBRE, DESCRIPCIÓN, PRECIO, CODIGO_BARRAS, STOCK, PRECIO_MAYOR FROM Productos";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        Datainven.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);
            }
        }

        private void bttoEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Deseas eliminar el contenido?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                txtCodigo.Clear();
                txtMayo.Clear();
                txtUnit.Clear();
                txtProducto.Clear();
                txtCantidad.Clear();
                txtDetalle.Clear();

                MessageBox.Show("El contenido ha sido eliminado.", "Eliminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        // Métodos de validación
        private void ValidarSoloNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ValidarSoloNumerosDecimal(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && textBox.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void ValidarLimiteNombreProducto(object sender, EventArgs e)
        {
            if (txtProducto.Text.Length > 40)
            {
                txtProducto.Text = txtProducto.Text.Substring(0, 20);
                txtProducto.SelectionStart = txtProducto.Text.Length;
            }
        }

        private bool isUpdating = false;
        private void ValidarLimiteStock(object sender, EventArgs e)
        {
            if (isUpdating) return;

            if (decimal.TryParse(txtCantidad.Text, out decimal stock) && stock > 500)
            {
                isUpdating = true;
                txtCantidad.Text = "500";
                txtCantidad.SelectionStart = txtCantidad.Text.Length;
                isUpdating = false;
            }
            else if (!string.IsNullOrEmpty(txtCantidad.Text) && !decimal.TryParse(txtCantidad.Text, out _))
            {
                isUpdating = true;
                txtCantidad.Clear();
                isUpdating = false;
            }
        }





        private void FormAgregar_Load(object sender, EventArgs e)
        {

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPeso_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtUnit_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtProducto_TextChanged(object sender, EventArgs e)
        {
            if (txtProducto.Text.Length > 0)
            {
                {
                    txtProducto.Text = char.ToUpper(txtProducto.Text[0]) + txtProducto.Text.Substring(1).ToLower();
                    txtProducto.SelectionStart = txtProducto.Text.Length;
                }
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            txtCodigo.MaxLength = 15;
        }

        private void txtDetalle_TextChanged(object sender, EventArgs e)
        {
            if(txtDetalle.Text.Length > 0)
            {
                txtDetalle.Text = char.ToUpper(txtDetalle.Text[0]) + txtDetalle.Text.Substring(1).ToLower();
                txtDetalle.SelectionStart =txtDetalle.Text.Length;
            }
        }
    }
}
