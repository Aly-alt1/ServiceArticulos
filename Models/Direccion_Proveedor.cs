using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;

namespace webArticulos.Models
{
    public class Direccion_Proveedor
    {
        public int Id_proveedor { get; set; }
        public string Calle { get; set; }
        public string Num_inter { get; set; }
        public string Num_exter { get; set; }
        public string Colonia { get; set; }
        public string Localidad { get; set; }

        public int? Id_entidad { get; set; }
        public int? Id_estado { get; set; }

        public string Pais { get; set; }
        public string Cod_postal { get; set; }

      
        public Proveedor Proveedor { get; set; }
    }
}