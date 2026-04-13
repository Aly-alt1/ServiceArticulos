using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace webArticulos.Models
{
    public class Articulos
    {
        public string Cod_barras { get; set; }
        public string Cod_asociado { get; set; }
        public string Cod_interno { get; set; }

        public int Id_clasificacion { get; set; }
        public int Id_proveedor { get; set; }

        public string Descripcion { get; set; }
        public string Descripcion_corta { get; set; }
        public string Tipo_articulo { get; set; }
        public string Cve_producto { get; set; }

        public decimal Cantidad_um { get; set; }
        public decimal? Precio_compra { get; set; }
        public decimal Utilidad { get; set; }
        public decimal Precio_venta { get; set; }
        public decimal Iva { get; set; }

        public int Stock { get; set; }
        public int Stock_min { get; set; }
        public int Stock_max { get; set; }
        public int Puntos { get; set; }

        public bool Kit { get; set; }
        public bool Articulo_disponible { get; set; }
        public bool Visible { get; set; }

        public DateTime? Kit_fecha_inicio { get; set; }
        public DateTime? Kit_fecha_final { get; set; }
        public DateTime Fecha_registro { get; set; }
        public DateTime Last_update_inventory { get; set; }
    }
}