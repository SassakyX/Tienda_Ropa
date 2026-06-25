using pruebaventas.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pruebaventas
{
    public partial class Pagos : Form
    {

        private DataGridView dgProductos;
        public string NombreCliente { get; set; }
        sistemadeventasrepository deudas = new sistemadeventasrepository();
        private string clienteselecionado;
        public Pagos(string nombrecliente, DataGridView dgv)
        {
            InitializeComponent();
            clienteselecionado = nombrecliente;
            NombreCliente = nombrecliente;
            label4.Text = "Cliente: " + NombreCliente;
            dgProductos = dgv;


            comboBox1.Items.Add("Yape");
            comboBox1.Items.Add("Tarjeta");
            comboBox1.Items.Add("Efectivo");


        }

        private void Pagos_Load(object sender, EventArgs e)
        {
            CargarDeudaCliente(clienteselecionado);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            decimal montopago = 0;
            if (decimal.TryParse(textBox2.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out montopago))
            {
                Deuda deuda = deudas.obtenerdatospordeuda(clienteselecionado);
                decimal nuevadeuda = deuda.Deudatotal - montopago;

                textBox1.Text = nuevadeuda.ToString("C2",CultureInfo.GetCultureInfo("es-PE"));
            }
            else
            {
                textBox1.Text = "0.00";
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona un método de pago", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (textBox2.Text == "")
            {
                MessageBox.Show("Por favor Ingresa un monto de pago", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                decimal montoPago = decimal.Parse(textBox2.Text, CultureInfo.InvariantCulture);
                string nombreCliente = NombreCliente;
                Deuda deuda = deudas.obtenerdatospordeuda(nombreCliente);
                int ventaId = deudas.obtenerVentaPorCliente(nombreCliente);
                string metodopago = comboBox1.SelectedItem.ToString();


                if (montoPago <= 0)
                {
                    MessageBox.Show("El valor del pago no puede ser menor o igual a cero");
                    return;
                }
                if (montoPago > deuda.Deudatotal)
                {
                    MessageBox.Show("El monto pago no puede ser mayor al total de la deuda");
                    return;
                }

                deudas.RegistrarPago(ventaId, montoPago,metodopago);

                decimal deudaRestante = deuda.Deudatotal - montoPago;

                deudas.actualizardeuda(ventaId, deudaRestante);

                if (deudaRestante < 0)
                {
                    deudaRestante = 0;
                }
                deudas.actualizarestadoPago(ventaId, deudaRestante);

                //deudas.actualizarestadoPago(ventaId,deudaRestante);

                deudas.CargarProductosPorCliente(dgProductos, nombreCliente);
         





                MessageBox.Show("Pago realizado correctamente");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }


        private void CargarDeudaCliente(string nombrecliente)
        {

            Deuda deuda = deudas.obtenerdatospordeuda(nombrecliente);
            textBox1.Text = deuda.Deudatotal.ToString("C2", CultureInfo.CreateSpecificCulture("es-PE"));
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }
        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
