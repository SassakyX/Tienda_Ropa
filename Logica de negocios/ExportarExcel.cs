using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data;

namespace pruebaventas.Logica_de_negocios
{
    public class ExportarExcel
    {
        public void exportar(DataGridView datagrid, string nombreArch, string total, string ganancia)
        {
            if (datagrid.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivo de Excel (*.xlsx)|*.xlsx",
                Title = "Guardar Reporte de ventas",
                FileName = nombreArch + ".xlsx"

            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
            try
                {
                    using(XLWorkbook wb = new  XLWorkbook())
                    {
                        DataTable dt = (DataTable)datagrid.DataSource;
                        if(dt == null || dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No hay datos para exportar.", "Aviso", MessageBoxButtons.OK,MessageBoxIcon.Error);
                            return;
                        }
                
                        var Hoja = wb.Worksheets.Add(dt, "Ventas");
                        
                        
                        Hoja.Cell ("N1").Value = "Venta Total";
                        Hoja.Cell ("N1").Style.Font.Bold = true;
                        Hoja.Cell("N2").Value = total;


                        Hoja.Cell("O1").Value= "Ganancia Neta";
                        Hoja.Cell("O1").Style.Font.Bold = true;
                        Hoja.Cell("O2").Value = ganancia;    

                        Hoja.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Exportación exitosa.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }catch(Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
    }
}
