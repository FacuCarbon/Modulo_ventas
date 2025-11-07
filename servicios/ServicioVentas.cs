using Modulo_ventas.clases;
using Modulo_ventas.utilidades;

namespace Modulo_ventas.servicios;

internal static class ServicioVentas
{
    public static (bool ok, string? error, Venta? venta) RegistrarVenta(
       int clienteId, List<ItemVenta> productosVenta)
    {
        try
        {
            var clientes = JsonStore.Cargar<Client>("clientes.json");
            var productos = JsonStore.Cargar<Product>("productos.json");
            var ventas = JsonStore.Cargar<Venta>("ventas.json");

            var cliente = clientes.Find((cliente) => cliente.Id == clienteId);
            if (cliente is null) return (false, "El cliente no existe.", null);

            var nuevaVenta = new Venta
            {
                NumeroVenta = ventas.Count == 0 ? 1 : ventas.Max(venta => venta.NumeroVenta) + 1,
                ClienteId = cliente.Id,
                Fecha = DateTime.Now
            };

            foreach (var item in productosVenta)
            {
                var producto = productos.Find((producto) => producto.Codigo == item.CodigoProducto);
                if (producto is null) return (false, $"El producto {item.CodigoProducto} no existe.", null);
                if (item.Cantidad <= 0) return (false, "La cantidad no puede ser tiene que ser mayor a 0.", null);
                if (producto.Stock < item.Cantidad) return (false, $"El producto {producto.Descripcion} no tiene stock suficiente.", null);

                nuevaVenta.Productos.Add(new ItemVenta
                {
                    CodigoProducto = producto.Codigo,
                    PrecioUnitario = producto.Precio,
                    Cantidad = item.Cantidad
                });
            }

            nuevaVenta.Precio = nuevaVenta.Productos.Sum(i => i.Total);

            // aplicar cambios
            foreach (var i in nuevaVenta.Productos)
            {
                var p = productos.Find((producto) => producto.Codigo == i.CodigoProducto);
                p.Stock -= i.Cantidad;
            }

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