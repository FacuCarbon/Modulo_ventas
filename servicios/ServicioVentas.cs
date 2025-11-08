using Modulo_ventas.entidades;
using Modulo_ventas.utilidades;

namespace Modulo_ventas.servicios;

internal static class ServicioVentas
{
    private static List<Venta> ventas = new();

    public static List<Venta> CargarVentas()
    {
        ventas = JsonStore.Cargar<Venta>("ventas.json");
        return ventas;
    }

    public static (bool status, string? error, Venta? venta) RegistrarVenta(int idCliente, int codigoProducto, int cantidad)
    {
        try
        {
            List<Client> clientes = ServicioClientes.ListadoClientes();
            List<Product> productos = ServicioProductos.ListadoProductos();

            Product? productoExistente = productos.Find(p => p.Codigo == codigoProducto);
            Client? clienteExistente = clientes.Find(c => c.Id == idCliente);

            if (productoExistente is null)
                return (false, "El producto no existe.", null);
            if (clienteExistente is null)
                return (false, "El cliente no existe.", null);
            if (cantidad <= 0)
                return (false, "La cantidad debe ser mayor a 0.", null);

            if (productoExistente.Stock < cantidad)
                return (false, "No hay stock suficiente para completar la venta.", null);

            Venta nuevaVenta = new()
            {
                NumeroVenta = ventas.Count == 0 ? 1 : ventas.Max(v => v.NumeroVenta) + 1,
                Fecha = DateTime.Now,
                Cantidad = cantidad,
                ClienteId = idCliente,
                CodigoProducto = codigoProducto,
                Precio = productoExistente.Precio * cantidad
            };

            productoExistente.Stock -= cantidad;

            ventas.Add(nuevaVenta);
            JsonStore.Guardar(productos, "productos.json");
            JsonStore.Guardar(ventas, "ventas.json");
            return (true, null, nuevaVenta);
        }
        catch (Exception ex)
        {
            return (false, $"Error registrando venta: {ex.Message}", null);
        }
    }
}