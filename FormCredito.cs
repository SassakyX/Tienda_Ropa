using pruebaventas.Models;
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
using System.Configuration;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;

namespace pruebaventas
{
    public partial class FormCredito : Form
    { 
        sistemadeventasrepository repositorio = new sistemadeventasrepository();
        private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;
        // Propiedad pública para recibir el texto
        public string TotalCredito { get; set; }

        public event EventHandler EditVentaRequested;
        public FormCredito()
        {
            InitializeComponent();
            
            
        }

        public DataGridView dgvCreditoPublic
        {
            get { return dgvCredito; }
        }


        private void btCerrarCredito_Click(object sender, EventArgs e)
        {
            LimpiarCampos(); // Llama al método de limpieza
            this.Close(); // Cierra el formulario
        }

        public void ActualizarTotal(string nuevoTotal)
        {
            txtTotalCredito.Text = nuevoTotal;
            TotalCredito = nuevoTotal;  // Actualizar también la propiedad
        }
        private void btConfCredito_Click(object sender, EventArgs e)
        {
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                SqlTransaction transaction = conexion.BeginTransaction();
                try
                {
                    // Insertar en VENTA con los valores de los TextBox y DateTimePicker
                    string consultaVenta = @"
                    INSERT INTO VENTA 
                    (DNI, DEUDA, NOMBRE_CLIENTE, ESTADO_PAGO, FECHA_DEUDA, TELEFONO, FECHA, METODO_PAGO) 
                    VALUES 
                    (@DNI, @Deuda, @NombreCliente, 'Pendiente', @FechaDeuda, @Telefono, GETDATE(), 'Efectivo'); 
                    SELECT SCOPE_IDENTITY()";

                    int ventaId;
                    using (SqlCommand comandoVenta = new SqlCommand(consultaVenta, conexion, transaction))
                    {
                        // Convertir el valor de txtTotalCredito.Text a decimal correctamente
                        decimal deuda;
                        if (!decimal.TryParse(txtTotalCredito.Text, out deuda))
                        {
                            throw new Exception("El valor del total no es válido.");
                        }

                        comandoVenta.Parameters.AddWithValue("@DNI", txtDNICredito.Text);
                        comandoVenta.Parameters.AddWithValue("@Deuda", decimal.Parse(txtTotalCredito.Text, CultureInfo.InvariantCulture));
                        comandoVenta.Parameters.AddWithValue("@NombreCliente", $"{txtNombreCredito.Text} {txtApellidoCredito.Text}");
                        comandoVenta.Parameters.AddWithValue("@FechaDeuda", dateTimePicker1.Value);
                        comandoVenta.Parameters.AddWithValue("@Telefono", txtNumTeleCredito.Text);

                        ventaId = Convert.ToInt32(comandoVenta.ExecuteScalar());
                    }

                    // Insertar cada producto del DataGridView en VENTA_PRODUCTOS
                    foreach (DataGridViewRow row in dgvCredito.Rows)
                    {
                        // Asegurarse de no procesar la fila nueva vacía
                        if (!row.IsNewRow)
                        {
                            string nombreProducto = row.Cells["ColProducto"].Value.ToString(); // Ajusta el nombre de la columna
                            decimal cantidadVendida = Convert.ToDecimal(row.Cells["colCant"].Value); // Ajusta el nombre de la columna
                            decimal stockRestante = Convert.ToDecimal(row.Cells["colDespues"].Value); // Ajusta el nombre de la columna

                            // Obtener el ID del producto
                            string consultaProductoId = "SELECT ID FROM PRODUCTOS WHERE NOMBRE = @Nombre";
                            int productoId;
                            using (SqlCommand cmdProductoId = new SqlCommand(consultaProductoId, conexion, transaction))
                            {
                                cmdProductoId.Parameters.AddWithValue("@Nombre", nombreProducto);
                                object resultado = cmdProductoId.ExecuteScalar();
                                if (resultado == null)
                                {
                                    throw new Exception($"No se encontró el producto: {nombreProducto}");
                                }
                                productoId = Convert.ToInt32(resultado);
                            }

                            // Insertar en VENTA_PRODUCTOS
                            string consultaProductos = @"
                                INSERT INTO VENTA_PRODUCTOS 
                                (VENTA_ID, PRODUCTO_ID, CANTIDAD_VENDIDA) 
                                VALUES 
                                (@VentaId, @ProductoId, @CantidadVendida)";

                            using (SqlCommand comandoProductos = new SqlCommand(consultaProductos, conexion, transaction))
                            {
                                comandoProductos.Parameters.AddWithValue("@VentaId", ventaId);
                                comandoProductos.Parameters.AddWithValue("@ProductoId", productoId);
                                comandoProductos.Parameters.AddWithValue("@CantidadVendida", cantidadVendida);
                                comandoProductos.ExecuteNonQuery();
                            }
                            string ActualizarStock = "UPDATE PRODUCTOS SET STOCK = STOCK - @CantidadVendida WHERE ID = @ProductoId";
                            using (SqlCommand Actualizar = new SqlCommand(ActualizarStock, conexion, transaction))
                            {
                                Actualizar.Parameters.AddWithValue("@CantidadVendida", cantidadVendida);
                                Actualizar.Parameters.AddWithValue("@ProductoId", productoId);
                                Actualizar.ExecuteNonQuery();
                            }
                        }
                    }

                    // Confirmar la transacción
                    transaction.Commit();

                    // Limpiar el DataGridView
                    dgvCredito.Rows.Clear();
                    MessageBox.Show("Venta guardada exitosamente");
            
                    // **LIMPIAR FORMULARIO ACTUAL**
                    LimpiarCampos();
                    this.Close(); // Cierra el FormCredito

                    // **LIMPIAR FORMVENTAS**
                    LimpiarFormVentas();
                }
                catch (Exception ex)
                {
                    // Revertir la transacción en caso de error
                    transaction.Rollback();
                    MessageBox.Show("Error al guardar la venta: " + ex.Message);
                }
            }
        }
        // Método para limpiar FormCredito
        private void LimpiarCampos()
        {

            txtDNICredito.Clear();
            txtTotalCredito.Clear();
            txtNombreCredito.Clear();
            txtApellidoCredito.Clear();
            txtNumTeleCredito.Clear();
            dgvCredito.Rows.Clear();


        }

        // Método para limpiar FormVentas
        private void LimpiarFormVentas()
        {
            FormVentas formVentas = Application.OpenForms.OfType<FormVentas>().FirstOrDefault();
            if (formVentas != null)
            {
                formVentas.LimpiarCampos();
            }
        }
        private void FormCredito_Load(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            EditVentaRequested?.Invoke(this, EventArgs.Empty);

        }


        private void FormCredito_FormClosing(object sender, FormClosingEventArgs e)
        {


        }




        private void txtNombreCredito_TextChanged(object sender, EventArgs e)
        {

            //Cambiar la primera letra a mayusculas 
            if (!string.IsNullOrEmpty(txtNombreCredito.Text))
            {


                // Convertir la primera letra a mayúscula y el resto mantenerlo igual
                txtNombreCredito.Text = char.ToUpper(txtNombreCredito.Text[0]) + txtNombreCredito.Text.Substring(1);

                // Mover el cursor al final del texto
                txtNombreCredito.SelectionStart = txtNombreCredito.Text.Length;

                Cliente cliente = repositorio.Obtenernombres(txtNombreCredito.Text);
                if (cliente != null)
                {
                    string[] nombreCompleto = cliente.Nombre.Split(' ');
                    if (nombreCompleto.Length > 0)
                    {
                        txtNombreCredito.Text = nombreCompleto[0];
                        if (nombreCompleto.Length > 1)
                        {
                            txtApellidoCredito.Text = nombreCompleto[1];
                        }
                        txtApellidoCredito.Text = nombreCompleto[1];
                        txtNumTeleCredito.Text = cliente.Telefono;
                        txtDNICredito.Text = cliente.DNI;
                    }
                    else
                    {
                        txtDNICredito.Clear();
                        txtNumTeleCredito.Clear();
                        txtApellidoCredito.Clear();
                        
                    }
                }
            }
        }

        

        private void txtApellidoCredito_TextChanged(object sender, EventArgs e)
        {
            //Cambiar la primera letra a mayusculas 
            if (!string.IsNullOrEmpty(txtApellidoCredito.Text))
            {
                // Convertir la primera letra a mayúscula y el resto mantenerlo igual
                txtApellidoCredito.Text = char.ToUpper(txtApellidoCredito.Text[0]) + txtApellidoCredito.Text.Substring(1);
                
                // Mover el cursor al final del texto
                txtApellidoCredito.SelectionStart = txtApellidoCredito.Text.Length;
            }
        }

        private void txtNombreCredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras y teclas de control (como Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Bloquea el ingreso de caracteres no válidos
            }
        }

        private void txtApellidoCredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras y teclas de control (como Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Bloquea el ingreso de caracteres no válidos
            }
        }

        private void txtNumTeleCredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números (0-9) y la tecla de retroceso (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es un número
            }

            // Restringir a 9 dígitos
            if (char.IsDigit(e.KeyChar) && txtNumTeleCredito.Text.Length >= 9)
            {
                e.Handled = true; // Bloquea la entrada si ya tiene 9 dígitos
            }

        }

        private void txtDNICredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números (0-9) y la tecla de retroceso (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla si no es un número
            }

            // Restringir a 8 dígitos
            if (char.IsDigit(e.KeyChar) && txtDNICredito.Text.Length >= 8)
            {
                e.Handled = true; // Bloquea la entrada si ya tiene 8 dígitos
            }
        }

        private void dgvCredito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
