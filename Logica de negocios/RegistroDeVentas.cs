using System;
using System.Collections.Generic;
using System.Data;
using SistemaDeVentas.Servicios;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;

namespace pruebaventas.Logica_de_negocios
{
    internal class RegistroDeVentas
    {
        private readonly sistemadeventasrepository _ventasrepositorio;
        private readonly DataGridView _dataGridView;
        public RegistroDeVentas(sistemadeventasrepository ventasrepositorio, DataGridView dataGridView)
        {
            _ventasrepositorio = ventasrepositorio;
            _dataGridView = dataGridView;
        }


        public void Cargardatosventas(int mes, int año)
        {
            try
            {
                DataTable dtventas = _ventasrepositorio.obtenerRegistroVentas(mes ,año);
                _dataGridView.DataSource = dtventas;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: ", ex.Message);
            }
        }
        public decimal Calculartotal(DataGridView dgv, string nombrecol)
        {
            decimal Total = 0;
            foreach (DataGridViewRow fila in dgv.Rows)
            {
                if (fila.Cells[nombrecol].Value != null)
                {
                    string valorStr = fila.Cells[nombrecol].Value.ToString();
                    valorStr = valorStr.Replace("S/.", "").Replace("S/", "").Replace(",", "").Replace(" ", "").Trim();
                    if (decimal.TryParse(valorStr, out decimal valor))
                    {
                        Total += valor;
                    }
                }
            }

            return Total;
        }
    }
}

