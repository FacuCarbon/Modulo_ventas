namespace Modulo_ventas.entidades
{
    internal class Venta
    {
        public int NumeroVenta { get; set; }
        public DateTime Fecha { get; set; }
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public int ClienteId { get; set; }
        public int CodigoProducto { get; set; }
    }

    internal class DetalleVenta : Venta
    {
        public string? ClienteNombre { get; set; }
        public string? ProductoDescripcion { get; set; }
    }
}