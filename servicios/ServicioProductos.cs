using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modulo_ventas.entidades;
using Modulo_ventas.utilidades;

namespace Modulo_ventas.servicios
{
    internal class ServicioProductos
    {
        private static List<Product> productos = new();

        public static void CargarProductos()
        {
            productos = JsonStore.Cargar<Product>("productos.json");
        }

        public static List<Product> ListadoProductos()
        {
            return productos;
        }

        public static (bool status, Product? producto, string? error) ObtenerProductoPorCodigo(int codigo)
        {
            Product? producto = productos.Find((p) => p.Codigo == codigo);
            if (producto is null)
            {
                return (false, null, "Producto no encontrado");
            }
            else
            {
                return (true, producto, null);
            }
        }
    }
}