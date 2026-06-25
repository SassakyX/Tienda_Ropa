using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;
using static SistemaDeVentas.Models.Producto;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace pruebaventas
{
    public partial class FormEditar : Form
    {
        private int idProducto;
        private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;


        public FormEditar(int id, string nombre, string descripcion,decimal preciom, decimal precio, string codigoBarras, decimal stock)
        {
            InitializeComponent();
            idProducto = id;

            // Cargar datos en los campos del formulario
            txtProducto.Text = nombre;
            txtDetalle.Text = descripcion;
            txtMayo.Text = preciom.ToString();
            txtUnit.Text = precio.ToString();
            txtCodigo.Text = codigoBarras;
            txtCantidad.Text = stock.ToString();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Productos SET NOMBRE = @nombre, DESCRIPCIÓN = @descripcion, 
                                   PRECIO_MAYOR = @preciom, PRECIO = @precioUni, 
                                   CODIGO_BARRAS = @codigo, STOCK = @stock
                                   WHERE ID = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", txtProducto.Text);
                    cmd.Parameters.AddWithValue("@descripcion", txtDetalle.Text);
                    cmd.Parameters.AddWithValue("@preciom", Convert.ToDecimal(txtMayo.Text));
                    cmd.Parameters.AddWithValue("@precioUni", Convert.ToDecimal(txtUnit.Text));
                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@stock", Convert.ToDecimal(txtCantidad.Text));
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    // Si hay una imagen seleccionada, la actualiza; si no, la deja como estaba.

                    conn.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BttX_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormEditar_Load(object sender, EventArgs e)
        {

        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMayo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
