using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Producto
    {
        public String codigo_producto { get; set; }    
        public int cantidad { get; set; }
        public Producto(int cantidad, String codigo_producto)
        {
            this.cantidad = cantidad;
            this.codigo_producto = codigo_producto;
        }
    }
}
