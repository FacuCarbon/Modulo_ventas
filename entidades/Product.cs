using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.entidades
{
    internal class Product
    {
        public int Codigo { get; set; }
        public required string Descripcion { get; set; }
        public double Precio { get; set; }
        public double Costo { get; set; }
        public int Stock { get; set; }
        public int IdProveedor { get; set; }

    }
}
