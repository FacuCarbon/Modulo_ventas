using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Modulo_ventas.clases
{
    internal class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public string? Role { get; set; }

        public static User? UsuarioLogeado; 
        private static List<User> usuarios = new();

        // ruta del archivo donde se guardan los usuarios
        private static string rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "usuarios.json");

        // cargar usuarios desde el archivo JSON
        public static void CargarUsuarios()
        {
            if (File.Exists(rutaArchivo))
            {
                string json = File.ReadAllText(rutaArchivo);
                usuarios = JsonSerializer.Deserialize<List<User>>(json);
            }
            else
            {
                usuarios = new List<User>();
            }
        }

        // guardar usuarios en el archivo JSON
        public static void GuardarUsuarios()
        {
            string json = JsonSerializer.Serialize(usuarios, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaArchivo, json);
        }

        // registrar un nuevo usuario
        public static void RegistrarUsuario(string usuario, string password)
        {
            int nuevoId = usuarios.Count > 0 ? usuarios.Max(u => u.Id) + 1 : 1;

            User nuevo = new User
            {
                Id = nuevoId,
                Username = usuario,
                Password = password,
                Role = "empleado"
            };

            usuarios.Add(nuevo);
            GuardarUsuarios();
        }

        // iniciar sesión
        public static bool IniciarSesion(string usuario, string password)
        {
            foreach (var u in usuarios)
            {
                if (u.Username == usuario && u.Password == password)
                {
                    UsuarioLogeado = u;
                    return true;
                }
            }
            return false;
        }

        public static void CerrarSesion()
        {
            UsuarioLogeado = null;
        }
    }
}
