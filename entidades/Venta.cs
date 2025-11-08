using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.entidades
{
    internal class Venta
    {
        public int NumeroVenta { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public int Cantidad { get; set; }
        public double Precio { get; set; }
        public int ClienteId { get; set; }
        public int CodigoProducto { get; set; }
    }

  
}