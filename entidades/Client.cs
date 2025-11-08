using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.entidades
{
    internal class Client
    {
        public int Id { get; set; }
        public required string NombreCompleto { get; set; }
        public string? Telefono { get; set; }
        public required string Direccion { get; set; }
        public required string Cuit { get; set; }
        public required string RazonSocial { get; set; }
    }
}
