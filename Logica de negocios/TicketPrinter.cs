using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;


namespace pruebaventas
{
    internal class TicketPrinter
    {
        private DataGridView dgvInfo;
        private ComboBox CbTipoDePago;
        private Label lbTot;
        private Label lbVuel;
        private TextBox Paga;
        private decimal Desc;
      

        public TicketPrinter(DataGridView dgv, ComboBox cmb, Label total, Label vuelto, TextBox paga, decimal desc)
        {
            dgvInfo = dgv;
            CbTipoDePago = cmb;
            lbTot = total;
            lbVuel = vuelto;
            Paga = paga;
            Desc = desc;

            

        }

        public void ImprimirTicket()
        {
            try
            {
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += new PrintPageEventHandler(PrintPage);

                // 🔥 Usa el nombre de la impresora en lugar de USB001
                pd.PrinterSettings.PrinterName = "POS-80C"; // ⚠️ CAMBIA ESTO al nombre real

                if (!pd.PrinterSettings.IsValid)
                {
                    MessageBox.Show("Error: La impresora no es válida.");
                    return;
                }

                pd.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}");
            }
        }
        public void SimImpri()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(PrintPage);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = pd;
            previewDialog.ShowDialog();
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Font pro = new Font("Consolas", 8, FontStyle.Regular);
            Font fontRegular = new Font("Consolas",9, FontStyle.Regular);
            Font fontBold = new Font("MS Gothic", 11, FontStyle.Bold);
            Font fontTitle = new Font("MS Gothic", 14, FontStyle.Bold);
            float y = 0;
            int xMargin = 10; // Margen izquierdo

            // 🔹 ENCABEZADO
            e.Graphics.DrawString("Novedades Jheremy", fontTitle, Brushes.Black, xMargin + 30, y);
            y += 30;
            e.Graphics.DrawString("RUC: 10476790244", fontRegular, Brushes.Black, xMargin, y);
            y += 20;
            e.Graphics.DrawString("Direcciòn: Jorge Chavez Nª 521", fontRegular, Brushes.Black, xMargin, y);
            y += 30;
            e.Graphics.DrawString("===================================", fontRegular, Brushes.Black, xMargin, y);
            y += 25;

            // 🔹 DETALLES DE PRODUCTOS
            e.Graphics.DrawString("Descripción", fontBold, Brushes.Black, xMargin, y);
            y += 20;
            int anchoCaracter = TextRenderer.MeasureText(" ", fontRegular).Width;
            int desplazamiento = 4 * anchoCaracter;

            e.Graphics.DrawString("Cant.   Precio    Subtotal", fontRegular, Brushes.Black,xMargin+desplazamiento, y);
            y += 20;
            e.Graphics.DrawString("-----------------------------------", fontRegular, Brushes.Black, xMargin, y);
            y += 15;

            foreach (DataGridViewRow row in dgvInfo.Rows)
            {
                if (!row.IsNewRow)
                {
                    string producto = row.Cells["ColProducto"].Value?.ToString()?.ToUpper() ?? "";
                    string cantidad = row.Cells["colCant"].Value?.ToString() ?? "";
                    string precio = row.Cells["colPGeneral"].Value?.ToString() ?? "";
                    if (decimal.TryParse(cantidad, out decimal cantidadNum) &&
                    decimal.TryParse(precio, out decimal precioNum))
                    {
                        decimal subtotal = cantidadNum * precioNum;


                        // Máximo ancho para el texto antes de hacer el salto de línea
                        int maxWidth = 250; // Ajusta este valor según el ancho del área de impresión

                        // Dividir el texto en múltiples líneas si es muy largo
                        List<string> lineasProducto = new List<string>();
                        while (!string.IsNullOrEmpty(producto))
                        {
                            int caracteres = 0;

                            // Determinar cuántos caracteres caben en una línea
                            while (caracteres < producto.Length &&
                                   e.Graphics.MeasureString(producto.Substring(0, caracteres + 1), pro).Width < maxWidth)
                            {
                                caracteres++;
                            }

                            // Añadir la línea y recortar el texto restante
                            lineasProducto.Add(producto.Substring(0, caracteres));
                            producto = producto.Substring(caracteres).Trim();
                        }

                        // Dibujar cada línea del nombre del producto
                        foreach (string linea in lineasProducto)
                        {
                            e.Graphics.DrawString(linea, pro, Brushes.Black, xMargin, y);
                            y += 20;
                        }

                        // Dibujar cantidad y precio debajo del nombre del producto
                        string detalle = $"{cantidad + " UNID.",+17} {"S/" + precio,+8} {"S/" + subtotal,+ 10}";
                        e.Graphics.DrawString(detalle, pro, Brushes.Black, xMargin, y);
                        y += 20; // Espacio para el siguiente producto

                    }
                }
            }
            e.Graphics.DrawString("===================================", fontRegular, Brushes.Black, xMargin, y);
            y += 25;

            // 🔹 INFORMACIÓN DE PAGO
            e.Graphics.DrawString($"Tipo de pago: {CbTipoDePago.SelectedItem}", fontBold, Brushes.Black, xMargin, y);
            y += 20;
            e.Graphics.DrawString($"Paga con: S/{Paga.Text}", fontBold, Brushes.Black, xMargin, y);
            y += 20;
            if (Desc == 0)
            {

            }
            else { 
            y+= 20;
            e.Graphics.DrawString($"Descuento Adicional: S/{Desc}", fontBold, Brushes.Black, xMargin, y);
            y += 20;
            }
            e.Graphics.DrawString($"Total:    S/{lbTot.Text}", fontBold, Brushes.Black, xMargin, y);
            y += 20;
            e.Graphics.DrawString($"Vuelto:   S/{lbVuel.Text}", fontBold, Brushes.Black, xMargin, y);
            y += 25;

            // 🔹 PIE DE PÁGINA
            e.Graphics.DrawString("¡Gracias por su compra!", fontBold, Brushes.Black, xMargin + 20, y);
            y += 25;
            e.Graphics.DrawString(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), fontRegular, Brushes.Black, xMargin + 40, y);
            for (int i = 0; i < 5; i++)  // Ajusta el número según sea necesario
            {
                e.Graphics.DrawString(" ", fontRegular, Brushes.Black, xMargin, y);
                y += 20;
            }
        }

    }
}

