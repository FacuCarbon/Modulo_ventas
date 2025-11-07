using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.clases
{
    internal class Venta
    {
        public int NumeroVenta { get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public List<ItemVenta> Productos { get; set; } = new();
        public double Precio { get; set; }
    }

    internal class ItemVenta
    {
        public int CodigoProducto { get; set; }
        public double PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public double Total => PrecioUnitario * Cantidad;
    }
}