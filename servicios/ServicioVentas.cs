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

    public static GenericResponse<Venta> RegistrarVenta(int idCliente, int codigoProducto, int cantidad)
    {
        try
        {
            List<Client> clientes = ServicioClientes.ListadoClientes();
            List<Product> productos = ServicioProductos.ListadoProductos();

            Product? productoExistente = productos.Find(p => p.Codigo == codigoProducto);
            Client? clienteExistente = clientes.Find(c => c.Id == idCliente);

            if (productoExistente is null)
                return GenericResponse<Venta>.Fail("El producto no existe.");

            if (clienteExistente is null)
                return GenericResponse<Venta>.Fail("El cliente no existe.");
            if (cantidad <= 0)

                return GenericResponse<Venta>.Fail("La cantidad debe ser mayor a 0.");

            if (productoExistente.Stock < cantidad)
                return GenericResponse<Venta>.Fail("No hay stock suficiente para completar la venta.");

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
            return GenericResponse<Venta>.Ok(nuevaVenta);
        }
        catch (Exception ex)
        {
            return GenericResponse<Venta>.Fail($"Error registrando venta: {ex.Message}");
        }
    }

    public static List<DetalleVenta> ListadoVentas(string? query)
    {
        var listado = ventas.Select(v => new DetalleVenta
        {
            NumeroVenta = v.NumeroVenta,
            Fecha = v.Fecha,
            Cantidad = v.Cantidad,
            Precio = v.Precio,
            ClienteId = v.ClienteId,
            CodigoProducto = v.CodigoProducto,
            ClienteNombre = ServicioClientes.ObtenerClientePorId(v.ClienteId)?.Data?.NombreCompleto,
            ProductoDescripcion = ServicioProductos.ObtenerProductoPorCodigo(v.CodigoProducto).Data?.Descripcion
        }).ToList();

        if (query is null)
        {
            return listado;
        }
        else
        {
            query = query.ToLower();
            return listado.Where(v =>
                v.ClienteNombre?.ToLower().Contains(query) == true ||
                v.ProductoDescripcion?.ToLower().Contains(query) == true ||
                v.NumeroVenta.ToString().Contains(query)
            ).ToList();
        }
    }

    public static GenericResponse<Venta> EliminarVenta(int numeroVenta)
    {
        try
        {
            Venta? ventaExistente = ventas.Find(v => v.NumeroVenta == numeroVenta);
            if (ventaExistente is null)
                return GenericResponse<Venta>.Fail("La venta no existe.");

            ventas.Remove(ventaExistente);
            JsonStore.Guardar(ventas, "ventas.json");
            return GenericResponse<Venta>.Ok(ventaExistente);
        }
        catch (Exception ex)
        {
            return GenericResponse<Venta>.Fail($"Error eliminando venta: {ex.Message}");
        }
    }

    public static GenericResponse<Venta> ActualizarVenta(Venta venta)
    {
        try
        {
            Venta? ventaExistente = ventas.Find(v => v.NumeroVenta == venta.NumeroVenta);
            if (ventaExistente is null)
                return GenericResponse<Venta>.Fail("La venta no existe.");

            ventaExistente.NumeroVenta = ventaExistente.NumeroVenta;
            ventaExistente.Fecha = venta.Fecha;
            ventaExistente.Cantidad = venta.Cantidad;
            ventaExistente.Precio = venta.Precio;
            ventaExistente.ClienteId = venta.ClienteId;
            ventaExistente.CodigoProducto = venta.CodigoProducto;
            JsonStore.Guardar(ventas, "ventas.json");
            return GenericResponse<Venta>.Ok(ventaExistente);
        }
        catch (Exception ex)
        {
            return GenericResponse<Venta>.Fail($"Error actualizando venta: {ex.Message}");
        }
    }
}