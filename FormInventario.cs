using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SistemaDeVentas.Models.Producto;
using Microsoft.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using SistemaDeVentas.Models;
using System.Configuration;

namespace pruebaventas
{
    public partial class FormInventario : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;
        public FormInventario()
        {
            InitializeComponent();

        }

        
        // Cambiar el tipo de 'object' a 'TextBox'

        private void FormInventario_Load(object sender, EventArgs e)
        {
            CargarProductos();

        }

        private void Datainven_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, NOMBRE, DESCRIPCIÓN, PRECIO, CODIGO_BARRAS, STOCK, PRECIO_MAYOR FROM Productos WHERE ACTIVO = 1;";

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



            CargarProductos();

            if (Datainven == null)
            {
                MessageBox.Show("El control DataGridView no está inicializado.");
                return;
            }

        }
        public void bttActu_Click(object sender, EventArgs e)
        {
            CargarProductos(); // Llama al método que actualiza la tabla

        }
        public void CargarProductos()
        {
            try
            {
                // Comprobar si el DataGridView existe
                if (Datainven == null)
                {
                    MessageBox.Show("El control DataGridView no está inicializado.");
                    return;
                }

                // Crear conexión y abrirla
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Consulta para obtener los datos
                    string query = @"
                SELECT 
                    ID, 
                    NOMBRE, 
                    [DESCRIPCIÓN], 
                    CODIGO_BARRAS, 
                    STOCK,
                    PRECIO_MAYOR,
                    PRECIO
                    FROM Productos WHERE ACTIVO = 1";
                    //Para peso
                    //WHEN TIPO_UNIDAD = 'Peso' THEN CAST(STOCK AS NVARCHAR) + ' KG'

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        // Llenar los datos en un DataTable
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Asignar los datos al DataGridView
                        Datainven.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos: " + ex.Message);
            }

        }

        private void bttEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                // Verificar si hay una fila seleccionada
                if (Datainven.SelectedRows.Count > 0)
                {
                    // Obtener el ID de la fila seleccionada
                    int idSeleccionado = Convert.ToInt32(Datainven.SelectedRows[0].Cells["ID"].Value);

                    // Confirmar la eliminación
                    DialogResult resultado = MessageBox.Show("¿Estás seguro de que deseas eliminar esta fila?",
                                                             "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        // Conexión a la base de datos
                    
                        using (SqlConnection conexion = new SqlConnection(connectionString))
                        {
                            conexion.Open();

                            // Comando SQL para eliminar la fila
                            string query = @" 
                            UPDATE PRODUCTOS SET ACTIVO = 0 WHERE ID = @ID";

                            using (SqlCommand comando = new SqlCommand(query, conexion))
                            {
                                comando.Parameters.AddWithValue("@ID", idSeleccionado);
                                int filasAfectadas = comando.ExecuteNonQuery();

                                if (filasAfectadas > 0)
                                {
                                    MessageBox.Show("Fila eliminada correctamente.");
                                }
                                else
                                {
                                    MessageBox.Show("No se encontró el registro a eliminar.");
                                }
                            }
                        }

                        // Recargar los datos en el DataGridView después de eliminar en SQL
                        CargarProductos();
                        CargarProductosInactivos();
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, selecciona una fila para eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}");
            }
        }

        private void bttEditar_Click(object sender, EventArgs e)
        {
            if (Datainven.SelectedRows.Count > 0)
            {
                DataGridViewRow fila = Datainven.SelectedRows[0];

                // Obtener datos de la fila seleccionada
                int id = Convert.ToInt32(fila.Cells["ID"].Value);
                string nombre = fila.Cells["NOMBRE"].Value.ToString();
                string descripcion = fila.Cells["DESCRIPCIÓN"].Value.ToString();
                string preciotexto = fila.Cells["PRECIO"].Value.ToString();
                string preciomtext = fila.Cells["PRECIO_MAYOR"].Value.ToString();
                preciotexto = preciotexto.Replace("S/", "").Replace("/KG", "").Trim();
                decimal precio = Convert.ToDecimal(preciotexto, System.Globalization.CultureInfo.InvariantCulture);
                decimal preciom = Convert.ToDecimal(preciomtext, System.Globalization.CultureInfo.InvariantCulture);
                string codigoBarras = fila.Cells["CODIGO_BARRAS"].Value.ToString();
                string StockTexto = fila.Cells["STOCK"].Value.ToString();
                StockTexto = StockTexto.Replace("KG", "").Replace("UNID", "").Trim();
                decimal cantidad = Convert.ToDecimal(StockTexto);

                // Abrir el formulario de edición y pasar los datos
                FormEditar formEditar = new FormEditar(id, nombre, descripcion,preciom, precio,codigoBarras, cantidad);
                formEditar.Show();

                // Actualizar la tabla después de la edición
                //CargarDatos();
            }
            else
            {
                MessageBox.Show("Seleccione un producto para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {

            string filtro = txtBusqueda.Text.Trim();
            (Datainven.DataSource as DataTable).DefaultView.RowFilter =
                string.Format("NOMBRE LIKE '%{0}%' OR CODIGO_BARRAS LIKE '%{0}%'", filtro);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtBusqueda.Clear();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void activarproducto(int productoid)
        {
            string query = "UPDATE PRODUCTOS SET ACTIVO = 1 WHERE ID = @ID";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                using (SqlCommand comando = new SqlCommand(query, con))
                {
                    comando.Parameters.AddWithValue("ID", productoid);
                    int filas = comando.ExecuteNonQuery();
                    if (filas > 0)
                    {
                        MessageBox.Show("El producto fue activado.");
                    }
                    else
                    {
                        MessageBox.Show("No se encuentra el producto. ");
                    }
                }
            }
        }
        public void button2_Click(object sender, EventArgs e)
        {


            if (comboBox1.SelectedItem != null)
            {
                int productoid = (int)comboBox1.SelectedValue;
                activarproducto(productoid);
                CargarProductos();
                CargarProductosInactivos();


            }
            else
            {
                MessageBox.Show("Seleccione un producto para reactivar");
            }
        }

        // Recargar los datos en el DataGridView después de eliminar en SQL


        private void CargarProductosInactivos()
        {
            string query = "SELECT ID,NOMBRE FROM PRODUCTOS WHERE ACTIVO = 0;";
            using (SqlConnection CONEXION = new SqlConnection(connectionString))
            {
                CONEXION.Open();
                using (SqlCommand comando = new SqlCommand(query, CONEXION))
                {
                    using SqlDataReader reader = comando.ExecuteReader();
                    {
                        List<KeyValuePair<int, string>> productos = new List<KeyValuePair<int, string>>();
                        while (reader.Read())
                        {
                            productos.Add(new KeyValuePair<int, string>(
                                Convert.ToInt32(reader["ID"]),
                                reader["NOMBRE"].ToString()
                                ));
                        }
                        comboBox1.DataSource = productos;
                        comboBox1.ValueMember = "Key";
                        comboBox1.DisplayMember = "Value";
                    }
                }
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            CargarProductosInactivos();
        }
    }
}

