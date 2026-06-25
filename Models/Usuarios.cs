using System;
namespace SistemaDeVentas.Models
{
	public class Usuarios
	{
		public int ID { get; set; }
		public string Usuario { get; set; }
		public string Contraseña { get; set; }

        public string TipoUsuario { get; set; }

		public Usuarios () { }

		public Usuarios(int iD, string usuario, string contraseña, string tipoUsuario)
        {
            ID = iD;
            Usuario = usuario;
            Contraseña = contraseña;
            TipoUsuario = tipoUsuario;

        }

    }
}
