using System.Text.Json;

namespace Modulo_ventas.clases
{
    internal static class UserManager
    {
        public static User? UsuarioLogeado;
        private static List<User> usuarios = new();

        // ruta del archivo donde se guardan los usuarios
        private static readonly string rutaArchivo =
#if DEBUG

            // Apunta al JSON del proyecto: Proyecto/data/usuarios.json
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..", "data", "usuarios.json"));

#else
    // Apunta a la carpeta de ejecución (bin/…)
    Path.Combine(AppContext.BaseDirectory, "data", "usuarios.json");
#endif

        // cargar usuarios desde el archivo JSON
        public static void CargarUsuarios()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(rutaArchivo)!);
            string json = File.Exists(rutaArchivo) ? File.ReadAllText(rutaArchivo) : "[]";
            usuarios = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        // guardar usuarios en el archivo JSON

        public static bool GuardarUsuarios()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(rutaArchivo)!);

                string json = JsonSerializer.Serialize(usuarios, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(rutaArchivo, json);

                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error guardando usuarios: " + ex.Message);
                return false;
            }
        }

        // registrar un nuevo usuario
        public static bool RegistrarUsuario(string usuario, string password)
        {
            try
            {
                int nuevoId = usuarios.Count > 0 ? usuarios.Max(u => u.Id) + 1 : 1;

                var nuevo = new User
                {
                    Id = nuevoId,
                    Username = usuario,
                    Password = password,
                    Role = "empleado"
                };

                usuarios.Add(nuevo);

                var ok = GuardarUsuarios();

                return ok;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al registrar el usuario: " + ex.Message);
                return false;
            }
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