using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static SistemaDeVentas.Logica.SistemaDeVentasLog;
using Microsoft.VisualBasic.ApplicationServices;

namespace pruebaventas.Logica_de_negocios
{
    public static class Session
    {
        private static string projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
        private static string SessionDirectory = Path.Combine(projectDirectory, "Datos");
        public static string SessionFilePath = Path.Combine(SessionDirectory, "Datos.txt");




        public static void GuardarSesion(string usuario, string tipousuario, string hashcontraseña)
        {
            if (!Directory.Exists(SessionDirectory))
            {
                Directory.CreateDirectory(SessionDirectory);
            }
            string sessiondata = $"{usuario},{tipousuario},{hashcontraseña}";


            File.WriteAllText(SessionFilePath, sessiondata);
        }
        public static (string usuario, string tipousuario, string contrasenahash) GetSession()
        {
            if (File.Exists(SessionFilePath))
            {
                string sessiondata = File.ReadAllText(SessionFilePath);
                var data = sessiondata.Split(',');


                if (data.Length == 3)
                {

                    return (data[0].Trim(), data[1].Trim(), data[2].Trim());

                }
            }
            return (null, null, null);
        }
        public static void cerrarsesión()
        {
            if (File.Exists(SessionFilePath))
            {
                File.Delete(SessionFilePath);
                MessageBox.Show("Sesión cerrada correctamente" ," Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No existe una sesión activa");
            }
        }
    }
}
