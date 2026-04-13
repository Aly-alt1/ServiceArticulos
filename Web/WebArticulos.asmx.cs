using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using webArticulos.Data;
using webArticulos.Models;
using webArticulos.Services;

namespace webArticulos.Web
{
    /// <summary>
    /// Descripción breve de WebArticulos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WebArticulos : System.Web.Services.WebService
    {

        [WebMethod]
        public bool Guardar(Models.Articulos artModel)
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            return Servicio.Guardar(artModel);
        }

        [WebMethod]
        public Models.Articulos BuscarPorCodigo(string cod)
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            var item = Servicio.BuscarPorCodigo(cod);
            if (item == null) return null;

            return new Models.Articulos
            {

                Cod_barras = item.cod_barras,
                Cod_asociado = item.cod_Asociado?.ToString(),
                Cod_interno = item.cod_Interno?.ToString(),
                Descripcion = item.descripcion,
                Descripcion_corta = item.descripcion_corta,

                Cantidad_um = item.cantidad_um ?? 0,
                Precio_compra = item.precio_compra,
                Precio_venta = item.precio_venta ?? 0,
                Utilidad = item.utilidad ?? 0,
                Iva = item.IVA ?? 0,
                Stock = item.stock ?? 0,
                Stock_min = item.stock_min ?? 0,
                Stock_max = item.stock_max ?? 0,
                Puntos = item.puntos ?? 0,

                Articulo_disponible = item.articulo_disponible ?? false,
                Visible = item.visible ?? false,

                Kit = (item.kit_fecha_ini != null && item.kit_fecha_fin != null),
                Kit_fecha_inicio = item.kit_fecha_ini,
                Kit_fecha_final = item.kit_fecha_fin,

                Id_proveedor = item.id_proveedor ?? 0,
                Id_clasificacion = item.id_Clasificacion ?? 0
            };
        }

        [WebMethod]
        public List<Models.Articulos> GetPorPrecio()
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            List<Models.Articulos> lista = new List<Models.Articulos>();
            foreach (var item in Servicio.GetPorPrecio())
            {
                lista.Add(new Models.Articulos
                {
                    Cod_barras = item.cod_barras,
                    Descripcion = item.descripcion,
                    Precio_compra = item.precio_compra,
                    Precio_venta = (decimal)item.precio_venta
                });
            }
            return lista;
        }

        [WebMethod]
        public List<Models.Articulos> GetStockMin()
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            List<Models.Articulos> lista = new List<Models.Articulos>();
            foreach (var item in Servicio.GetStockMin())
            {
                lista.Add(new Models.Articulos
                {
                    Cod_barras = item.cod_barras,
                    Descripcion = item.descripcion,
                    Stock = (int)item.stock
                });
            }
            return lista;
        }
        [WebMethod]
        public List<Models.Articulos> GetStockMaximo()
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            List<Models.Articulos> lista = new List<Models.Articulos>();
            foreach (var item in Servicio.GetStockMaximo())
            {
                lista.Add(new Models.Articulos
                {
                    Cod_barras = item.cod_barras,
                    Descripcion = item.descripcion,
                    Stock = item.stock ?? 0
                });
            }
            return lista;
        }
        [WebMethod]
        public bool Eliminar(string cod)
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            return Servicio.EliminarArticulo(cod);
        }

        [WebMethod]
        public List<VistaArticulos> GetVistaGlobal()
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            return Servicio.GetVistaGlobal();
        }

        [WebMethod]
        public List<VistaMenu> GetVistaMenu()
        {
            ServiceArticulos Servicio = new ServiceArticulos();
            return Servicio.GetVistaMenuPrincipal();
        }
    }
}
