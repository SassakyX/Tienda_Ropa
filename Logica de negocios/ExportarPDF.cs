using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using System;
using System.Collections.Generic;
using System.IO;    
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using MigraDoc.Rendering;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.DocumentObjectModel;

using System.Threading.Tasks;
using Document = MigraDoc.DocumentObjectModel.Document;
using Font = MigraDoc.DocumentObjectModel.Font;
using Paragraph = MigraDoc.DocumentObjectModel.Paragraph;
using Table = MigraDoc.DocumentObjectModel.Tables.Table;
using Row = MigraDoc.DocumentObjectModel.Tables.Row;
using Colors = MigraDoc.DocumentObjectModel.Colors;

namespace pruebaventas.Logica_de_negocios
{
    public class ExportarPDF
    {
        
        public void exportar(DataGridView data, string total)
        {
            if (data.Rows.Count > 0)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                saveFileDialog.FileName = "Venta.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Crear documento
                        Document doc = new Document();
                        Section section = doc.AddSection();

                        // Fuentes
                        var tituloFont = new Font("Helvetica", 16) { Bold = true };
                        var empresaFont = new Font("Helvetica", 32) { Bold = true };
                        var encabezadoFont = new Font("Helvetica",12) { Bold = true };
                        var contenidoFont = new Font("Helvetica", 10);
                        var totalFont = new Font("Helvetica", 14);

                        // Título empresa
                        Paragraph empresa = section.AddParagraph("Novedades Jheremy");
                        empresa.Format.Alignment = ParagraphAlignment.Center;
                        empresa.Format.Font = empresaFont.Clone();
                        empresa.Format.Font.Color = Colors.Black;

                        section.AddParagraph("\n");

                        // Subtítulo
                        Paragraph titulo = section.AddParagraph("Cotización de venta");
                        titulo.Format.Alignment = ParagraphAlignment.Center;
                        titulo.Format.Font = tituloFont.Clone();
                        titulo.Format.Font.Color = Colors.Black;

                        section.AddParagraph("\n");

                        // Crear tabla
                        Table table = section.AddTable();
                        table.Borders.Width = 0.75;

                        // Agregar columnas
                        foreach (DataGridViewColumn column in data.Columns)
                        {
                            table.AddColumn(Unit.FromCentimeter(5)); // Ancho general
                        }

                        // Encabezados
                        MigraDoc.DocumentObjectModel.Tables.Row headerRow = table.AddRow();
                        foreach (DataGridViewColumn column in data.Columns)
                        {
                            headerRow.Cells[column.Index].AddParagraph(column.HeaderText);
                            headerRow.Cells[column.Index].Format.Font = encabezadoFont.Clone();
                            headerRow.Cells[column.Index].Shading.Color = Colors.LightGray;
                            headerRow.Cells[column.Index].Format.Alignment = ParagraphAlignment.Center;
                        }

                        // Datos
                        foreach (DataGridViewRow row in data.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                Row dataRow = table.AddRow();
                                for (int i = 0; i < data.ColumnCount; i++)
                                {
                                    string cellText = row.Cells[i].Value?.ToString() ?? "";
                                    dataRow.Cells[i].AddParagraph(cellText);
                                    dataRow.Cells[i].Format.Font = contenidoFont.Clone();
                                    dataRow.Cells[i].Format.Alignment = ParagraphAlignment.Center;
                                }
                            }
                        }

                        section.AddParagraph("\n");

                        // Total
                        Paragraph totalParagraph = section.AddParagraph(total);
                        totalParagraph.Format.Font = totalFont;
                        totalParagraph.Format.Alignment = ParagraphAlignment.Right;

                        // Renderizar PDF
                        PdfDocumentRenderer renderer = new PdfDocumentRenderer(true)
                        {
                            Document = doc
                        };
                        renderer.RenderDocument();
                        renderer.PdfDocument.Save(saveFileDialog.FileName);

                        MessageBox.Show("Exportación exitosa!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al generar PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("No hay datos para exportar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

