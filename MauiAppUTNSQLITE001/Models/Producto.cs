using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppUTNSQLITE001.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public double Precio { get; set; }
        public double Stock { get; set; }
        public double IVA { get; set; }
        public string Clasificacion { get; set; }
    }
}
