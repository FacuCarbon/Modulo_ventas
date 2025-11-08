using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modulo_ventas.entidades;
using Modulo_ventas.utilidades;

namespace Modulo_ventas.servicios
{
    internal class ServicioClientes
    {
        public static List<Client> clientes = new();

        public static void CargarClientes()
        {
            clientes = JsonStore.Cargar<Client>("clientes.json");
        }

        public static List<Client> ListadoClientes()
        {
            return clientes;
        }
    }
}