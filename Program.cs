using Modulo_ventas.servicios;
namespace Modulo_venas
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            ServicioUsuarios.CargarUsuarios();
            ServicioClientes.CargarClientes();
            ServicioProductos.CargarProductos();
            ServicioVentas.CargarVentas();
            //Application.Run(new forms.FormLogin());
            Application.Run(new forms.FormRegistrarVenta());
        }
    }
}