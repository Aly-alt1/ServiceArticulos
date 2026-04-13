 using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace webArticulos.Models
{
    public class VistaMenu
    {
        public string Codigo_Barras { get; set; }
        public string Articulo { get; set; }
        public string Descripcion_Corta { get; set; }
        public int Stock_Actual { get; set; }
        public int Stock_Minimo { get; set; }
        public int Stock_Maximo { get; set; }
        public decimal Precio_Compra { get; set; }
        public decimal Porcentaje_Utilidad { get; set; }
        public decimal IVA { get; set; }
        public decimal Precio_Venta { get; set; }
        public bool Disponible { get; set; }
        public DateTime? Ultima_Actualizacion { get; set; }

        public string Categoria { get; set; }

        public string Proveedor { get; set; }
        public string RFC { get; set; }
        public string Contacto_Proveedor { get; set; }
        public string Telefono_Principal { get; set; }
        public string Email_Proveedor { get; set; }
        public string Estatus_Proveedor { get; set; }

        public string Direccion_Completa { get; set; }
        public string Codigo_Postal { get; set; }

    }
}