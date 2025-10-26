using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Electro_Hogar.Models
{
    public class Registro
    {
       public int Id_Producto { get; set; }
       public string Nombre { get; set; }
       public string Descripcion { get; set; }
       public string Categoria { get; set; }
       public decimal Precio { get; set; }
       public int Cantidad { get; set; }
        public decimal Monto { get { return Precio * Cantidad; } }

        public string Stock { get; set; }

    }
}