using Modulo_ventas.entidades;
using Modulo_ventas.utilidades;

namespace Modulo_ventas.servicios;

internal static class ServicioUsuarios
{
    public static User? UsuarioLogeado;
    private static List<User> usuarios = new();

    public static void CargarUsuarios()
    {
        usuarios = JsonStore.Cargar<User>("usuarios.json");
    }

    public static bool GuardarUsuarios()
    {
        try
        {
            JsonStore.Guardar(usuarios, "usuarios.json");

            return true;
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show("Error guardando usuarios: " + ex.Message);
            return false;
        }
    }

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
            UsuarioLogeado = nuevo;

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