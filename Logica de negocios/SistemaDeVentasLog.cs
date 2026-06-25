using System;
using System.Text;
using SistemaDeVentas.Servicios;
using System.Security.Cryptography;
using static SistemaDeVentas.Servicios.SistemaDeVentaServicios;
using SistemaDeVentas.Models;

namespace SistemaDeVentas.Logica
{

    public class SistemaDeVentasLog
    {

        public class LoginServicio
        {
            public sistemadeventasrepository UsuarioRep;
            public LoginServicio()
            {
                UsuarioRep = new sistemadeventasrepository();
            }
  
            public bool registrarusuario(string usuario, string contraseña, string TipoUsuario)
            {
                string hashcontraseña = Hashing.GenerarHash(contraseña);
                var nuevousuario = new Usuarios
                {
                    Usuario = usuario,
                    Contraseña = hashcontraseña,
                    TipoUsuario = TipoUsuario
                };
                return UsuarioRep.guardarusuario(nuevousuario);
            }
            public bool ValidarLog(string usuario, string contrasena)
            {
                var usuarioValido = UsuarioRep.ObtenerUsuarioPorNombre(usuario);

                if (usuarioValido != null)
                {
                    return  Hashing.VerificarHash(contrasena, usuarioValido.Contraseña.Trim());
                }
                return false;
            }
            public bool ValidarSesionAutomatica(string contrasenaDesdeSesion, string usuario)
            {
                var usuarioValido = UsuarioRep.ObtenerUsuarioPorNombre(usuario);
                if (usuarioValido != null)
                {
                    // Compara el hash almacenado con el de la sesión directamente
                    return Hashing.ValidarSesionAutomatica(contrasenaDesdeSesion, usuarioValido.Contraseña);
                }
                return false;
            }
        }

        
    public static class Hashing
        {
            // Método para generar el hash de una contraseña
            public static string GenerarHash(string contrasena)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
                    byte[] hashBytes = sha256.ComputeHash(bytes);
                   

                    return Convert.ToBase64String(hashBytes);

                }
            }

            // Método para verificar si una contraseña coincide con su hash
            public static bool VerificarHash(string contrasena, string hashAlmacenado)
            {   
                string hashContrasena = GenerarHash(contrasena);
                return hashContrasena == hashAlmacenado;
            }
            public static bool ValidarSesionAutomatica(string contrasena, string hashAlmacenado)
            {
                // Comparar directamente
               
                return contrasena == hashAlmacenado;
            }

        }
    }

}
