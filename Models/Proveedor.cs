using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;

namespace webArticulos.Models
{
    public class Proveedor
    {
        public int Id_proveedor { get; set; }
        public string Rfc { get; set; }
        public string Razon_social { get; set; }
        public string Nombre_contacto { get; set; }
        public string Tel_principal { get; set; }
        public string Tel_movil { get; set; }
        public string E_mail { get; set; }
        public string Estatus { get; set; }
        public DateTime Fecha_registro { get; set; }

        public string Calle { get; set; }
        public string Colonia { get; set; }
        public string Cod_postal { get; set; }
        public string Localidad { get; set; }
        public string Pais { get; set; }
        public string Num_inter { get; set; }
        public string Num_exter { get; set; }
        public List<Articulos> Articulos { get; set; }
        public Direccion_Proveedor Direccion_proveedor { get; set; }
    }
}