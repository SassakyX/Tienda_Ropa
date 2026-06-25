using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.Configuration.Internal;

namespace pruebaventas
{
    public partial class FormVentas : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;
        decimal descuentoTotal = 0;



        public FormVentas()
        {
            InitializeComponent();

            InitializeProductAutoComplete();
        }
        private FormCredito creditoForm;
        public void LimpiarCampos()
        {
            foreach (Control control in this.Controls)
            {
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is DataGridView dgv)
                {
                    dgv.Rows.Clear();
                }
                else if (control is System.Windows.Forms.CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
            }
        }
        private void CalcularTotalYVuelto()
        {
            // Código existente para calcular sin pesos
            decimal total = 0;

            // Recorrer todas las filas del DataGridView para sumar los subtotales
            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (row.Cells[2].Value != null && row.Cells[5].Value != null)
                {
                    string cantidadStr = row.Cells[2].Value.ToString().Replace(",", ".");
                    string precioStr = row.Cells[5].Value.ToString().Replace(",", ".");
                    string descuentoStr = row.Cells[6].Value?.ToString().Replace(",", ".") ?? "0";
                    decimal descuento = 0;

                    // Validar que los valores sean decimales usando invariant culture
                    if (decimal.TryParse(cantidadStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantidad) &&
                        decimal.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio) &&
                        decimal.TryParse(descuentoStr, NumberStyles.Any, CultureInfo.InvariantCulture, out descuento)
                        )
                    {
                        decimal subtotal = (cantidad * precio) - descuento;
                        if (subtotal < 0) subtotal = 0; // Evitar valores negativos
                        total += subtotal;
                    }
                }
            }

            // Mostrar el total correctamente formateado
            lbTot.Text = total.ToString("N2", CultureInfo.GetCultureInfo("es-PE"));

            // Limpiar el texto de entrada y asegurar el formato correcto
            string montoIngresado = txtbPagaCon.Text.Replace(",", ".");

            // Calcular el vuelto correctamente
            if (decimal.TryParse(montoIngresado, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal pagaCon))
            {
                decimal vuelto = pagaCon - total;
                lbVuel.Text = vuelto >= 0 ?
                    vuelto.ToString("N2", CultureInfo.GetCultureInfo("es-PE")) :
                    "Monto insuficiente";
            }
            else
            {
                lbVuel.Text = "0.00";
            }

        }

        public void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                DialogResult resultado = MessageBox.Show("¿Deseas eliminar esta fila?", "Confirmar eliminación", MessageBoxButtons.YesNo);

                if (resultado == DialogResult.Yes)
                {
                    dgvInfo.Rows.RemoveAt(e.RowIndex);
                    CalcularTotalYVuelto();  //  Recalcular total después de eliminar

                }
            }

            // Asegúrate de que la fila seleccionada sea válida
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvInfo.Rows[e.RowIndex];

                // Carga los valores de la fila seleccionada en los TextBox
                txtbNombre.Text = row.Cells[1].Value?.ToString(); // Primera columna (Producto)
                txtbCant.Text = row.Cells[2].Value?.ToString();   // Segunda columna (Cantidad)
                txtbStock.Text = row.Cells[3].Value?.ToString();  // Tercera columna (Stock) 
                txtbPrecio.Text = row.Cells[5].Value?.ToString(); // Quinta columna (Precio)
                txtDescuento.Text = row.Cells[6].Value?.ToString();

            }
        }

        private void btCredito_Click(object sender, EventArgs e)
        {
            // Crear instancia solo si no existe o fue eliminada
            if (creditoForm == null || creditoForm.IsDisposed)
            {
                creditoForm = new FormCredito();
                creditoForm.EditVentaRequested += CreditoForm_EditVentaRequested;
            }

            // Limpiar el DataGridView antes de copiar nuevas filas
            creditoForm.dgvCreditoPublic.Rows.Clear();

            // Actualizar el total en FormCredito
            creditoForm.ActualizarTotal(lbTot.Text);

            // Copiar filas del DataGridView
            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (!row.IsNewRow)
                {
                    int index = creditoForm.dgvCreditoPublic.Rows.Add();
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        creditoForm.dgvCreditoPublic.Rows[index].Cells[i].Value = row.Cells[i].Value;
                    }
                }
            }


            creditoForm.Show();
        }
        private void CreditoForm_EditVentaRequested(object sender, EventArgs e)
        {
            // Al volver a FormVentas, actualizar el total en FormCredito
            if (creditoForm != null && !creditoForm.IsDisposed)
            {
                creditoForm.ActualizarTotal(lbTot.Text);
            }
            this.Show();
        }

        public void LimpiarCamposC()
        {
            dgvInfo.Rows.Clear();
            // Limpiar otros controles según sea necesario
        }

        private void btAgregarVenta_Click(object sender, EventArgs e)
        {

            // Validar que los campos no estén vacíos
            if (!string.IsNullOrWhiteSpace(txtbNombre.Text))
            {
                // Parsear valores usando InvariantCulture para manejar correctamente los decimales
                bool isValidPrice = decimal.TryParse(txtbPrecio.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio);

                bool isValidQuantity = decimal.TryParse(txtbCant.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantidad);

                bool isValidStock = decimal.TryParse(txtbStock.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal stock);

                bool isValidDiscount = decimal.TryParse(txtDescuento.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal descuento);

                // Si no ingresa nada, asumimos 0
                if (!isValidDiscount) descuento = 0;

                // No permitir que el descuento sea mayor que el precio total del producto
                if (descuento < 0 || descuento > (precio * cantidad))
                {
                    MessageBox.Show("El descuento no puede ser mayor que el subtotal del producto.", "Descuento inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isValidPrice && isValidQuantity && isValidStock)
                {
                    // Validar que la cantidad solicitada no supere el stock disponible
                    if (cantidad > stock)
                    {
                        MessageBox.Show("No hay suficiente stock disponible.", "Stock insuficiente",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else if (cantidad <= 0)
                    {
                        MessageBox.Show("La cantidad debe ser mayor a 0.", "Cantidad inválida",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Agregar el producto al DataGridView con el formato correcto
                    int n = dgvInfo.Rows.Add();
                    dgvInfo.Rows[n].Cells[1].Value = txtbNombre.Text;   // Producto


                    // Para valores enteros
                    dgvInfo.Rows[n].Cells[2].Value = Math.Truncate(cantidad).ToString();
                    dgvInfo.Rows[n].Cells[3].Value = Math.Truncate(stock).ToString();
                    dgvInfo.Rows[n].Cells[4].Value = Math.Truncate(stock - cantidad).ToString();


                    dgvInfo.Rows[n].Cells[5].Value = precio.ToString("F2", CultureInfo.InvariantCulture);

                    dgvInfo.Rows[n].Cells[6].Value = descuento.ToString("F2", CultureInfo.InvariantCulture);

                    // Calcular el total actualizado
                    CalcularTotalYVuelto();

                    // Limpiar los campos de entrada
                    txtbNombre.Clear();
                    txtbCant.Clear();
                    txtbPrecio.Clear();
                    txtbStock.Clear();
                    textcod.Clear();
                    txtDescuento.Clear();
                }
                else
                {
                    MessageBox.Show("Completa correctamente los campos de Nombre, Precio, Cantidad y Stock.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }


        }

        ///////////////bloquear teclas y solo permitir numeros
        private void txtbPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // ❌ Evitar más de un punto decimal
            if (e.KeyChar == '.' && (sender as System.Windows.Forms.TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtbPagaCon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // ❌ Evitar más de un punto decimal
            if (e.KeyChar == '.' && (sender as System.Windows.Forms.TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtbCant_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Permitir solo dígitos y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea cualquier otro carácter
            }

        }



        /////////////////
        //////////////////////////////////////agregar los 00 despues del.  
        private void txtbPrecio_Leave(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Si termina con un punto, agregar dos ceros
                if (txt.Text.EndsWith("."))
                {
                    txt.Text += "00";
                }
                else if (txt.Text.Contains("."))
                {
                    // Si tiene decimales incompletos (ej. 12.5), completar a dos decimales
                    string[] partes = txt.Text.Split('.');
                    if (partes.Length == 2 && partes[1].Length == 1)
                    {
                        txt.Text += "0";
                    }
                }
                else
                {
                    // Si es un número entero, agregar .00
                    txt.Text += ".00";
                }
            }
        }

        private void txtbPagaCon_Leave(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Si termina con un punto, agregar dos ceros
                if (txt.Text.EndsWith("."))
                {
                    txt.Text += "00";
                }
                else if (txt.Text.Contains("."))
                {
                    // Si tiene decimales incompletos (ej. 12.5), completar a dos decimales
                    string[] partes = txt.Text.Split('.');
                    if (partes.Length == 2 && partes[1].Length == 1)
                    {
                        txt.Text += "0";
                    }
                }
                else
                {
                    // Si es un número entero, agregar .00
                    txt.Text += ".00";
                }
            }
        }


        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        private void btCerrar_Click(object sender, EventArgs e)
        {
            this.Close();  // Cierra FormVentas
        }

        private void txtbPrecio_TextChanged(object sender, EventArgs e)
        {
            CalcularTotalYVuelto();
        }

        private void txtbCant_TextChanged(object sender, EventArgs e)
        {
            CalcularTotalYVuelto();
        }

        private void txtbPagaCon_TextChanged(object sender, EventArgs e)
        {
            CalcularTotalYVuelto();
        }

        private void txtbStock_Leave_1(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Si termina con un punto, agregar dos ceros
                if (txt.Text.EndsWith("."))
                {
                    txt.Text += "00";
                }
                else if (txt.Text.Contains("."))
                {
                    // Si tiene decimales incompletos (ej. 12.5), completar a dos decimales
                    string[] partes = txt.Text.Split('.');
                    if (partes.Length == 2 && partes[1].Length == 1)
                    {
                        txt.Text += "0";
                    }
                }
                else
                {
                    // Si es un número entero, agregar .00
                    txt.Text += ".00";
                }
            }
        }

        private void btEditar_Click_1(object sender, EventArgs e)
        {
            // Verifica que haya una fila seleccionada en el DataGridView
            if (dgvInfo.CurrentRow != null)
            {
                // Validar y parsear los valores usando InvariantCulture
                bool isValidQuantity = decimal.TryParse(txtbCant.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantidad);
                bool isValidStock = decimal.TryParse(txtbStock.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal stock);
                bool isValidPrice = decimal.TryParse(txtbPrecio.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio);
                bool isValidDiscount = decimal.TryParse(txtDescuento.Text.Replace(",", "."),
                    NumberStyles.Any, CultureInfo.InvariantCulture, out decimal descuento);

                if (!isValidDiscount) descuento = 0;

                if (isValidQuantity && isValidStock && isValidPrice)
                {
                    if (cantidad > stock)
                    {
                        MessageBox.Show("No hay suficiente stock disponible.", "Stock insuficiente",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    else if (cantidad <= 0)
                    {
                        MessageBox.Show("La cantidad debe ser mayor a 0.", "Cantidad inválida",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DataGridViewRow selectedRow = dgvInfo.CurrentRow;

                    // Actualiza las celdas de la fila seleccionada con los valores de los TextBox
                    selectedRow.Cells[1].Value = txtbNombre.Text; // Nombre del producto


                    // Para valores enteros
                    selectedRow.Cells[2].Value = Math.Round(cantidad).ToString(); // Cantidad
                    selectedRow.Cells[3].Value = Math.Round(stock).ToString(); // Stock original
                    selectedRow.Cells[4].Value = Math.Round(stock - cantidad).ToString(); // Stock después de la venta


                    selectedRow.Cells[5].Value = precio.ToString("F2", CultureInfo.InvariantCulture); // Precio

                    selectedRow.Cells[6].Value = descuento.ToString("F2", CultureInfo.InvariantCulture);

                    // Recalcular el total
                    CalcularTotalYVuelto();

                    // Limpiar los campos de entrada
                    txtbNombre.Clear();
                    txtbCant.Clear();
                    txtbPrecio.Clear();
                    txtbStock.Clear();

                    MessageBox.Show("Los datos han sido actualizados correctamente.", "Edición exitosa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese valores válidos para Cantidad, Stock y Precio.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una fila para editar.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtbCant_Leave_1(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Si termina con un punto, agregar dos ceros
                if (txt.Text.EndsWith("."))
                {
                    txt.Text += "00";
                }
                else if (txt.Text.Contains("."))
                {
                    // Si tiene decimales incompletos (ej. 12.5), completar a dos decimales
                    string[] partes = txt.Text.Split('.');
                    if (partes.Length == 2 && partes[1].Length == 1)
                    {
                        txt.Text += "0";
                    }
                }
                else
                {
                    // Si es un número entero, agregar .00
                    txt.Text += ".00";
                }
            }
        }

        private void txtbNombre_KeyPress_1(object sender, KeyPressEventArgs e)
        {

            // Permitir solo letras y teclas de control (como Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Bloquea el ingreso de caracteres no válidos
            }
        }

        private void txtbStock_KeyPress_1(object sender, KeyPressEventArgs e)
        {

            // Permitir solo dígitos y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea cualquier otro carácter
            }

        }


        private void InitializeProductAutoComplete()
        {
            // Populate AutoComplete source
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                string consulta = "SELECT NOMBRE FROM PRODUCTOS";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        AutoCompleteStringCollection productList = new AutoCompleteStringCollection();

                        while (reader.Read())
                        {
                            productList.Add(reader["NOMBRE"].ToString());
                        }

                        txtbNombre.AutoCompleteCustomSource = productList;
                        txtbNombre.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        txtbNombre.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    }
                }
            }
        }
        private void txtbNombre_TextChanged(object sender, EventArgs e)
        {
            txtbNombre.MaxLength = 40;
            //Cambiar la primera letra a mayusculas 
            if (!string.IsNullOrEmpty(txtbNombre.Text))
            {
                // Convertir la primera letra a mayúscula y el resto mantenerlo igual
                txtbNombre.Text = char.ToUpper(txtbNombre.Text[0]) + txtbNombre.Text.Substring(1);

                // Mover el cursor al final del texto
                txtbNombre.SelectionStart = txtbNombre.Text.Length;
            }
            //SQL
            if (string.IsNullOrWhiteSpace(txtbNombre.Text))
            {
                txtbPrecio.Clear();
                txtbStock.Clear();
                textcod.Clear();
                return;
            }

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                string consulta = "SELECT PRECIO, STOCK, CODIGO_BARRAS FROM PRODUCTOS WHERE NOMBRE = @Nombre";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombre", txtbNombre.Text);

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtbPrecio.Text = reader["PRECIO"].ToString();
                            txtbStock.Text = reader["STOCK"].ToString();
                            textcod.Text = reader["CODIGO_BARRAS"].ToString();

                        }
                        else
                        {
                            txtbPrecio.Clear();
                            txtbStock.Clear();
                            textcod.Clear();
                        }
                    }
                }
            }
        }

        public DataGridView DgvInfo;

        private void btTerminar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado una opción en el ComboBox
            if (CbTipoDePago.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de pago antes de terminar la venta.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Valores de los campos del cliente 
            string nombreCliente = txtNomCliente.Text.Trim();
            string dniCliente = txtDniCliente.Text.Trim();
            string telefonoCliente = txtTelefono.Text.Trim();

            // Obtener el descuento total (si usas un TextBox global)
            descuentoTotal = 0;
            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (!row.IsNewRow)
                {
                    string descStr = row.Cells["Descuento"].Value?.ToString() ?? "0";
                    if (decimal.TryParse(descStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal desc))
                    {
                        descuentoTotal += desc;
                    }
                }
            }

            // Si todo está bien, continúa con la lógica para terminar la venta
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                SqlTransaction transaction = conexion.BeginTransaction();
                try
                {

                    // Insertar en VENTA dejando campos nulos y obteniendo el ID generado automáticamente
                    string consultaVenta = @"
                        INSERT INTO VENTA 
                        (DNI, DEUDA, NOMBRE_CLIENTE, ESTADO_PAGO, FECHA_DEUDA, TELEFONO, FECHA, METODO_PAGO, DESCUENTO) 
                        VALUES 
                        (@dni, NULL, @NombreCliente, NULL, NULL, @Telefono, GETDATE(), @MetodoPago, @Descuento); 
                        SELECT SCOPE_IDENTITY()";

                    int ventaId;
                    using (SqlCommand comandoVenta = new SqlCommand(consultaVenta, conexion, transaction))
                    {
                        comandoVenta.Parameters.AddWithValue("@Dni", dniCliente);
                        comandoVenta.Parameters.AddWithValue("@NombreCliente", nombreCliente);
                        comandoVenta.Parameters.AddWithValue("@Telefono", telefonoCliente);
                        comandoVenta.Parameters.AddWithValue("@MetodoPago", CbTipoDePago.Text);
                        comandoVenta.Parameters.AddWithValue("@Descuento", descuentoTotal);
                        ventaId = Convert.ToInt32(comandoVenta.ExecuteScalar());
                    }

                    // Insertar cada producto del DataGridView en VENTA_PRODUCTOS
                    foreach (DataGridViewRow row in dgvInfo.Rows)
                    {

                        // Asegurarse de no procesar la fila nueva vacía
                        if (!row.IsNewRow)
                        {
                            string nombreProducto = row.Cells["ColProducto"].Value.ToString(); // Ajusta el nombre de la columna
                            decimal cantidadVendida = Convert.ToDecimal(row.Cells["colCant"].Value); // Ajusta el nombre de la columna
                            decimal stockRestante = Convert.ToDecimal(row.Cells["colDespues"].Value); // Ajusta el nombre de la columna

                            // Obtener el descuento individual
                            string descStr = row.Cells["Descuento"].Value?.ToString() ?? "0";
                            decimal descuentoProducto = 0;
                            decimal.TryParse(descStr, NumberStyles.Any, CultureInfo.InvariantCulture, out descuentoProducto);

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
                            double precio_historico = 0;
                            using (SqlCommand cmd = new SqlCommand("SELECT PRECIO FROM PRODUCTOS WHERE ID = @Id", conexion, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Id", productoId); // <-- el mismo productoId que luego mandas al INSERT
                                object result = cmd.ExecuteScalar();

                                if (result != null && result != DBNull.Value)
                                    precio_historico = Convert.ToDouble(result);
                            }
                            string consultaProductos = @"
                                INSERT INTO VENTA_PRODUCTOS 
                                (VENTA_ID, PRODUCTO_ID, CANTIDAD_VENDIDA, DESCUENTO_INDIVIDUAL, PRECIO_HISTORICO) 
                                VALUES 
                                (@VentaId, @ProductoId, @CantidadVendida, @DescuentoInd, @Precio_Historico)";

                            using (SqlCommand comandoProductos = new SqlCommand(consultaProductos, conexion, transaction))
                            {
                                comandoProductos.Parameters.AddWithValue("@VentaId", ventaId);
                                comandoProductos.Parameters.AddWithValue("@ProductoId", productoId);
                                comandoProductos.Parameters.AddWithValue("@CantidadVendida", cantidadVendida);
                                comandoProductos.Parameters.AddWithValue("@DescuentoInd", descuentoProducto);
                                comandoProductos.Parameters.AddWithValue("@Precio_Historico", precio_historico);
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
                    dgvInfo.Rows.Clear();
                    txtbPagaCon.Clear();
                    txtNomCliente.Clear();
                    txtDniCliente.Clear();
                    txtTelefono.Clear();
                    txtDescuento.Clear();

                    MessageBox.Show("Venta guardada exitosamente");
                }
                catch (Exception ex)
                {
                    // Revertir la transacción en caso de error
                    transaction.Rollback();
                    MessageBox.Show("Error al guardar la venta: " + ex.Message);
                }
            }
        }


        private void btCancelarV_Click(object sender, EventArgs e)
        {
            txtbNombre.Clear();
            txtbPrecio.Clear();
            txtbCant.Clear();
            txtbStock.Clear();
            txtbPagaCon.Clear();
            dgvInfo.Rows.Clear();
            CbTipoDePago.Items.Clear();
            textcod.Clear();
            txtDescuento.Clear();
            txtNomCliente.Clear();
            txtDniCliente.Clear();
            txtTelefono.Clear();

        }

        private void lbTot_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textcod.Text.Length > 15)
            {
                textcod.ReadOnly = true;
            }
            else
            {
                textcod.ReadOnly = false;
            }
            if (string.IsNullOrWhiteSpace(textcod.Text))
            {
                txtbPrecio.Clear();
                txtbStock.Clear();
                txtDescuento.Clear();
                return;
            }
            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                conexion.Open();
                string consulta = "SELECT PRECIO, STOCK,NOMBRE FROM PRODUCTOS WHERE CODIGO_BARRAS = @Codigo";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@Codigo", textcod.Text);

                    using (SqlDataReader reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtbNombre.Text = reader["NOMBRE"].ToString();
                            txtbPrecio.Text = reader["PRECIO"].ToString();
                            txtbStock.Text = reader["STOCK"].ToString();
                        }
                        else
                        {
                            txtbPrecio.Clear();
                            txtbStock.Clear();
                            txtDescuento.Clear();
                        }
                    }
                }
            }
        }

        private void txtbStock_TextChanged(object sender, EventArgs e)
        {

        }

        private void btImprimir_Click(object sender, EventArgs e)
        {
            descuentoTotal = 0;
            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (!row.IsNewRow)
                {
                    string descStr = row.Cells["Descuento"].Value?.ToString() ?? "0";
                    if (decimal.TryParse(descStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal desc))
                    {
                        descuentoTotal += desc;
                    }
                }
            }
            TicketPrinter ticketPrinter = new TicketPrinter(dgvInfo, CbTipoDePago, lbTot, lbVuel, txtbPagaCon, descuentoTotal);
            ticketPrinter.ImprimirTicket();
        }

        private void FormVentas_Load(object sender, EventArgs e)
        {

        }

        private void textcod_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            descuentoTotal = 0;
            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (!row.IsNewRow)
                {
                    string descStr = row.Cells["Descuento"].Value?.ToString() ?? "0";
                    if (decimal.TryParse(descStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal desc))
                    {
                        descuentoTotal += desc;
                    }
                }
            }
            TicketPrinter ticket = new TicketPrinter(dgvInfo, CbTipoDePago, lbTot, lbVuel, txtbPagaCon, descuentoTotal);
            ticket.SimImpri();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescuento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            //  Evitar más de un punto decimal
            if (e.KeyChar == '.' && (sender as System.Windows.Forms.TextBox).Text.Contains("."))
            {
                e.Handled = true;
            }
        }


        private void txtDescuento_Leave(object sender, EventArgs e)
        {
            System.Windows.Forms.TextBox txt = sender as System.Windows.Forms.TextBox;

            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                // Si termina con un punto, agregar dos ceros
                if (txt.Text.EndsWith("."))
                {
                    txt.Text += "00";
                }
                else if (txt.Text.Contains("."))
                {
                    // Si tiene decimales incompletos (ej. 12.5), completar a dos decimales
                    string[] partes = txt.Text.Split('.');
                    if (partes.Length == 2 && partes[1].Length == 1)
                    {
                        txt.Text += "0";
                    }
                }
                else
                {
                    // Si es un número entero, agregar .00
                    txt.Text += ".00";
                }
            }
        }

        private void lbSimS_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void txtNomCliente_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtNomCliente.Text))
            {
                string[] palabras = txtNomCliente.Text.Split(' ');
                for (int i = 0; i < palabras.Length; i++)
                {
                    if (palabras[i].Length > 0)
                    {
                        palabras[i] = char.ToUpper(palabras[i][0]) + palabras[i].Substring(1).ToLower();
                    }
                }
                int cursorPos = txtNomCliente.SelectionStart;
                txtNomCliente.Text = string.Join(" ", palabras);
                txtNomCliente.SelectionStart = cursorPos;
            }
        }

        private void txtDniCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo números y teclas de control (borrar, retroceso, etc.)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo números
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNomCliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo letras, espacios y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}
