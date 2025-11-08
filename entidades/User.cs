using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


namespace Modulo_ventas.entidades
{
    internal class User
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public string Role { get; set; } = "empleado";


    }
}
