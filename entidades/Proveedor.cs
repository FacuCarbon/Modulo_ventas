using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.entidades
{
    internal class Proveedor
    {
        public int Id { get; set; }
        public required string Cuit { get; set; }
        public required string RazonSocial { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
    }
}