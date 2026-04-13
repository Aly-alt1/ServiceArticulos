using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;

namespace webArticulos.Models
{
    public class Clasificacion
    {
        public int Id_clasificacion { get; set; }
        public string Descripcion { get; set; }
        public int Nivel_clasificacion { get; set; }

        public List<Articulos> Articulos { get; set; }
    }
}