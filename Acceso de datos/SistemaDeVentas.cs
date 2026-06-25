using DocumentFormat.OpenXml.Vml;
using Microsoft.Data.SqlClient;
using pruebaventas.Models;
using SistemaDeVentas.Models;
using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace SistemaDeVentas.Servicios
{

    public class SistemaDeVentaServicios
    {
        public class sistemadeventasrepository
        {



            private string connectionString = ConfigurationManager.ConnectionStrings["ConfigConexion"].ConnectionString;
            public Usuarios ObtenerUsuarioPorNombre(string nombreUsuario)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, USUARIO, CONTRASEÑA,TIPOUSUARIO FROM Usuarios WHERE USUARIO = @USUARIO";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@USUARIO", SqlDbType.NVarChar).Value = nombreUsuario;
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        return new Usuarios
                        {
                            ID = reader.GetInt32(0),
                            Usuario = reader.GetString(1),
                            Contraseña = reader.GetString(2),
                            TipoUsuario = reader.GetString(3)
                        };
                    }
                    return null;
                }
            }
            public Cliente Obtenernombres(string nombre)
            {
                Cliente clientes = null;
                using (SqlConnection conection = new SqlConnection(connectionString))
                {
                    conection.Open();
                    string query = @"SELECT NOMBRE_CLIENTE, Telefono, DNI FROM VENTA WHERE NOMBRE_CLIENTE = @Nombre";
                    using (SqlCommand command = new SqlCommand(query, conection))
                    {
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        using (SqlDataReader reader = command.ExecuteReader()) 
                        {
                            if (reader.Read())
                            {
                                clientes = new Cliente
                                {
                                Nombre = reader["NOMBRE_CLIENTE"].ToString(),
                                DNI = reader["DNI"].ToString(),
                                Telefono = reader["Telefono"].ToString(),
                                };
                            }
                        }
                    }
                }
                return clientes;
            }
            public bool guardarusuario(Usuarios nuevousuario)
            {
                using (SqlConnection conection = new SqlConnection(connectionString))
                {
                    conection.Open();
                    string query = "INSERT INTO Usuarios (USUARIO,CONTRASEÑA,TIPOUSUARIO) VALUES (@USUARIO,@CONTRASEÑA,@TIPOUSUARIO)";
                    SqlCommand command = new SqlCommand(query, conection);
                    command.Parameters.AddWithValue("@USUARIO", nuevousuario.Usuario);
                    command.Parameters.AddWithValue("@CONTRASEÑA", nuevousuario.Contraseña);
                    command.Parameters.AddWithValue("@TIPOUSUARIO", nuevousuario.TipoUsuario);

                    int filasafectadas = command.ExecuteNonQuery();
                    return filasafectadas > 0;
                }
            }
            public DataTable obtenerRegistroVentas(int mes,int año)
            {
                try
                {
                    using (SqlConnection conection = new SqlConnection(connectionString))
                    {
                        String query = @"SELECT p.NOMBRE as Productos,
                                    vp.CANTIDAD_VENDIDA as 'Cantidad Vendida',
                                    ISNULL(v.NOMBRE_CLIENTE, 'No Aplica') as Cliente,
                                    ISNULL(v.TELEFONO, 'No Aplica') as Telefono,
                                    ISNULL(v.DNI, 'No Aplica') as DNI,
                                    v.FECHA as Fecha,
                                    FORMAT(p.STOCK, 'N2', 'es-PE') AS Stock_Restante,
                               FORMAT(vp.PRECIO_HISTORICO, 'C2','es-PE')
                               AS 'Precio por unidad',
                               CASE 
                               WHEN vp.DESCUENTO_INDIVIDUAL IS NULL THEN 'No Aplica' 
                               ELSE FORMAT(vp.DESCUENTO_INDIVIDUAL, 'C2','es-PE') 
                               END AS 'Descuento Individual',
                               FORMAT (vp.PRECIO_HISTORICO * vp.CANTIDAD_VENDIDA, 'C2','es-PE') AS TOTAL,
                               CASE 
                               WHEN vp.DESCUENTO_INDIVIDUAL IS NULL THEN 'No Aplica'    
                               ELSE
                               FORMAT (vp.PRECIO_HISTORICO * vp.CANTIDAD_VENDIDA - ISNULL(vp.DESCUENTO_INDIVIDUAL,0),'C2','es-PE')
                               END AS 'TOTAL CON DESCUENTO',
                               
                               FORMAT((vp.PRECIO_HISTORICO - p.PRECIO_MAYOR) * vp.CANTIDAD_VENDIDA - ISNULL(vp.DESCUENTO_INDIVIDUAL,0),'C2','es-PE')    
                               AS GANANCIA

                              FROM VENTA v
                              INNER JOIN VENTA_PRODUCTOS vp on v.ID= vp.VENTA_ID
                              INNER JOIN PRODUCTOS p ON vp.PRODUCTO_ID = p.ID
                              WHERE MONTH(v.FECHA) = @mes AND YEAR(v.FECHA) = @anio";


                        SqlCommand comand = new SqlCommand(query, conection);
                        comand.Parameters.AddWithValue("@mes", mes);
                        comand.Parameters.AddWithValue("@anio", año);
                        SqlDataAdapter adapter = new SqlDataAdapter(comand);
                            
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return null;
                }

            }


            public void CargarClientes(ComboBox comboboxdeudas)
            {
                comboboxdeudas.Items.Clear();
                try
                {


                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "SELECT DISTINCT NOMBRE_CLIENTE FROM VENTA";
                        SqlCommand command = new SqlCommand(@query, connection);
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        while (reader.Read())
                        {
                            comboboxdeudas.Items.Add(reader["NOMBRE_CLIENTE"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error" + ex.Message);
                }

            }
            public void CargarProductosPorCliente(DataGridView dgProductos, string NombreCliente)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = @"SELECT p.NOMBRE AS Productos, vp.CANTIDAD_VENDIDA AS Cantidad, 
                          
                           FORMAT(p.PRECIO, 'C2','es-PE')
                           AS Precio_Unitario,
                            FORMAT (p.PRECIO * vp.CANTIDAD_VENDIDA, 'C2','es-PE') 
                            AS Monto_total,
                            v.FECHA_DEUDA AS Fecha
                            FROM 
                            VENTA v
                            INNER JOIN 
                            VENTA_PRODUCTOS vp ON v.ID = vp.VENTA_ID
                            INNER JOIN 
                            PRODUCTOS p ON p.ID = vp.PRODUCTO_ID
                            WHERE 
                            v.NOMBRE_CLIENTE = @nombre
                            AND v.ESTADO_PAGO  IN ('Pendiente', 'Parcial')
                            ORDER BY
                            v.FECHA_DEUDA DESC";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@nombre", NombreCliente);

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgProductos.DataSource = table;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error" + ex.Message);
                }
            }
            public int obtenerVentaPorCliente(string Nombrecliente)
            {
                int ventaId = 0;
                try
                {

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = @"SELECT TOP 1 v.ID FROM VENTA v WHERE v.NOMBRE_CLIENTE = @nombre ORDER BY v.FECHA_DEUDA DESC";

                        SqlCommand COM = new SqlCommand(query, connection);
                        COM.Parameters.AddWithValue("@nombre", Nombrecliente);
                        connection.Open();
                        SqlDataReader reader = COM.ExecuteReader();
                        if (reader.Read())
                        {
                            ventaId = Convert.ToInt32(reader["ID"]);
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }
                return ventaId;
            }

            public Deuda obtenerdatospordeuda(string nombrecliente)
            {
                Deuda deuda = new Deuda();
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = @"SELECT SUM(v.DEUDA) AS MONTO_TOTAL_DEUDA,
                        MAX (v.FECHA_DEUDA) AS FECHA_DEUDA,
                        v.TELEFONO,
                        v.DNI
                        FROM VENTA V
                        WHERE v.NOMBRE_CLIENTE = @nombre
                        GROUP BY v.NOMBRE_CLIENTE,v.TELEFONO, v.DNI;";
                        
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@nombre", nombrecliente);
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            deuda.FechaDeuda = reader["FECHA_DEUDA"] != DBNull.Value ? Convert.ToDateTime(reader["FECHA_DEUDA"]) : DateTime.MinValue;

                            deuda.Dni = reader["DNI"].ToString();
                            deuda.Telefono = reader["TELEFONO"].ToString();
                            deuda.Deudatotal = reader["MONTO_TOTAL_DEUDA"] != DBNull.Value ? Convert.ToDecimal(reader["MONTO_TOTAL_DEUDA"]) : 0;
                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }
                return deuda;

            }
            public void RegistrarPago(int ventaId, decimal montoPago, string metododepago)
            {
                String Consulta = @"INSERT INTO PAGOS (VENTA_ID, MONTO, METODO_DE_PAGO) VALUES (@ventaId, @monto, @metododepago)";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(Consulta, connection);
                    command.Parameters.AddWithValue("@ventaId", ventaId);
                    command.Parameters.AddWithValue("@monto", montoPago);
                    command.Parameters.AddWithValue("@metododepago", metododepago);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            public void actualizardeuda(int ventaId, decimal nuevaDeuda)
            {
                string consulta = @"UPDATE VENTA SET DEUDA = @nuevaDeuda WHERE ID = @ventaId";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(consulta, con);
                    command.Parameters.AddWithValue("nuevaDeuda", nuevaDeuda);
                    command.Parameters.AddWithValue("ventaId", ventaId);
                    con.Open();
                    command.ExecuteNonQuery();
                }
            }
            public void actualizarestadoPago(int ventaId, decimal deudaRestante)
            {
                string estadopago = deudaRestante == 0 ? "Completado" : "Parcial";

                string consulta = @"UPDATE VENTA SET ESTADO_PAGO = @estadoPago WHERE ID = @ventaId";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(consulta, con);
                    command.Parameters.AddWithValue("@estadoPago", estadopago);
                    command.Parameters.AddWithValue("@ventaId", ventaId);
                    con.Open();
                    command.ExecuteNonQuery();
                }

            }
            public void cargarpagoscliente(DataGridView dgpagos, string nombrecliente)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string consulta = @"SELECT 
                                           p.MONTO AS Monto_pagado,
                                           p.FECHA_PAGO AS Fecha,
                                           p.METODO_DE_PAGO AS Método_de_pago
                                           FROM 
                                           PAGOS p
                                           INNER JOIN 
                                           VENTA v ON p.VENTA_ID = v.ID
                                           WHERE
                                           v.NOMBRE_CLIENTE = @nombrecliente
                                           ORDER BY
                                           p.FECHA_PAGO DESC";
                        SqlCommand com = new SqlCommand(consulta, con);
                        com.Parameters.AddWithValue("@nombrecliente", nombrecliente);
                        SqlDataAdapter adapter = new SqlDataAdapter(com);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgpagos.DataSource = table;

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
            public void cargarproductoscot(DataGridView dtview)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        string consulta = @"SELECT NOMBRE AS PRODUCTO,FORMAT(PRECIO, 'C2','es-PE') AS PRECIO FROM PRODUCTOS ORDER BY PRODUCTOS.NOMBRE";
                        SqlCommand com = new SqlCommand(consulta, con);
                        SqlDataAdapter adapter = new SqlDataAdapter(com);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dtview.DataSource = table;

                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show("Error: "+ e.Message);
                }
            }
            public void calculartotal(DataGridView dtview2, Label totaal)
            {
                decimal total = 0;
                foreach (DataGridViewRow row in dtview2.Rows)
                {
                    var cantidadval = row.Cells[1].Value;
                    var cantidadtot = row.Cells[2].Value;


                    string cantidadstr = cantidadval?.ToString().Trim();
                    string precioStr = cantidadtot?.ToString().Trim();

                    cantidadstr = Regex.Replace(cantidadstr ?? "", @"[^\d.,-]", "");
                    precioStr = Regex.Replace(precioStr ?? "", @"[^\d.,-]", "");



                    if (!string.IsNullOrEmpty(cantidadstr) && !string.IsNullOrEmpty(precioStr))
                    {
                        cantidadstr = cantidadstr.Replace(',', '.');
                        precioStr = precioStr.Replace(',', '.');
                        if (decimal.TryParse(cantidadstr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal cantidad) &&
                            decimal.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio))
                        {
                            total += cantidad * precio;
                        }
                        else
                        {
                            MessageBox.Show($"Parseo falló: '{cantidadstr}' / '{precioStr}'");
                        }
                    }
                }
                totaal.Text = $"Total : {total:C}";
            }
              
        }
    }
}






