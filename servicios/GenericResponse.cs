using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modulo_ventas.servicios
{
    public class GenericResponse<T>
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public GenericResponse(bool status, string? message = null, T? data = default)
        {
            Status = status;
            Message = message;
            Data = data;
        }

        public static GenericResponse<T> Ok(T data) => new(true, null, data);
        public static GenericResponse<T> Fail(string message) => new(false, message, default);
    }

}
