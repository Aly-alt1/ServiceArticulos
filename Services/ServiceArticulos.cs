using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;
using webArticulos.Models;

namespace webArticulos.Services
{
    public class ServiceArticulos
    {
        proyectoEntities db = null;

        public ServiceArticulos()
        {
            db = new proyectoEntities();
        }

        public articulo BuscarPorCodigo(string cod)
        {
            try { return db.articulo.FirstOrDefault(a => a.cod_barras == cod); }
            catch { return null; }
        }

        public List<articulo> GetPorPrecio()
        {
            return db.articulo.OrderByDescending(a => a.precio_compra).ToList();
        }

        public List<articulo> GetStockMin()
        {
            return db.articulo.Where(a => a.stock <= 5).ToList();
        }
        public bool Guardar(Models.Articulos model)
        {
            var transaccion = db.Database.BeginTransaction();
            try
            {
                articulo art = db.articulo.FirstOrDefault(a => a.cod_barras == model.Cod_barras);

                if (art == null)
                {
                    art = new articulo();
                    art.cod_barras = model.Cod_barras;
                    art.fecha_registro = DateTime.Now;
                    art.cve_producto = "INT-" + Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
                    db.articulo.Add(art);
                }

                art.descripcion = model.Descripcion;
                art.descripcion_corta = model.Descripcion_corta;
                art.precio_compra = model.Precio_compra;
                art.utilidad = model.Utilidad;
                art.IVA = model.Iva;

                decimal ganancia = (model.Precio_compra ?? 0) * (model.Utilidad / 100);
                decimal subtotal = (model.Precio_compra ?? 0) + ganancia;
                art.precio_venta = subtotal * (1 + (model.Iva / 100));

                art.stock = model.Stock;
                art.stock_min = model.Stock_min;
                art.stock_max = model.Stock_max == 0 ? 100 : model.Stock_max;
                art.id_proveedor = model.Id_proveedor;
                art.id_Clasificacion = model.Id_clasificacion;
                art.last_update_inventory = DateTime.Now;

                art.cod_Asociado = int.TryParse(model.Cod_asociado, out int valAsociado) ? (int?)valAsociado : null;
                art.cod_Interno = int.TryParse(model.Cod_interno, out int valInterno) ? (int?)valInterno : null;

                art.cantidad_um = (int)model.Cantidad_um;
                art.puntos = model.Puntos;

                art.articulo_disponible = model.Articulo_disponible;
                art.visible = model.Visible;

                if (model.Kit)
                {
                    art.kit_fecha_ini = model.Kit_fecha_inicio;
                    art.kit_fecha_fin = model.Kit_fecha_final;
                }
                else
                {
                    art.kit_fecha_ini = null;
                    art.kit_fecha_fin = null;
                }

                db.SaveChanges();
                transaccion.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaccion.Rollback();
                return false;
            }
        }

        public bool EliminarArticulo(string cod)
        {
            var art = db.articulo.FirstOrDefault(a => a.cod_barras == cod);
            if (art != null)
            {
                db.articulo.Remove(art);
                return db.SaveChanges() > 0;
            }
            return false;
        }

        public List<VistaArticulos> GetVistaGlobal()
        {
            return (from a in db.articulo
                    join p in db.proveedor on a.id_proveedor equals p.id
                    join d in db.direccion_proveedor on p.id equals d.id into dirGroup
                    from d in dirGroup.DefaultIfEmpty()
                    join c in db.clasificacion on a.id_Clasificacion equals c.id into clasGroup
                    from c in clasGroup.DefaultIfEmpty() 
                    select new VistaArticulos
                    {
                        Codigo = a.cod_barras,
                        Articulo = a.descripcion,
                        Proveedor = p != null ? p.razon_social : "Sin Proveedor",
                        Direccion = d != null ? (d.calle + " " + d.colonia) : "Sin Dirección",
                        Categoria = c != null ? c.descripcion : "Sin Categoría"
                    }).ToList();
        }

        public List<articulo> GetStockMaximo()
        {
            return db.articulo.Where(a => a.stock >= a.stock_max).ToList();
        }
        public List<Models.VistaMenu> GetVistaMenuPrincipal()
        {
            return (from a in db.articulo
                    join p in db.proveedor on a.id_proveedor equals p.id into provGroup
                    from p in provGroup.DefaultIfEmpty()
                    join d in db.direccion_proveedor on p.id equals d.id into dirGroup
                    from d in dirGroup.DefaultIfEmpty()
                    join c in db.clasificacion on a.id_Clasificacion equals c.id into clasGroup
                    from c in clasGroup.DefaultIfEmpty()

                    select new Models.VistaMenu
                    {
                        Codigo_Barras = a.cod_barras,
                        Articulo = a.descripcion,
                        Descripcion_Corta = a.descripcion_corta,
                        Stock_Actual = a.stock ?? 0,
                        Stock_Minimo = a.stock_min ?? 0,
                        Stock_Maximo = a.stock_max ?? 0,
                        Precio_Compra = a.precio_compra ?? 0,
                        Porcentaje_Utilidad = a.utilidad ?? 0,
                        IVA = a.IVA ?? 0,
                        Precio_Venta = a.precio_venta ?? 0,
                        Disponible = a.articulo_disponible ?? false,
                        Ultima_Actualizacion = a.last_update_inventory,

                        Categoria = c != null ? c.descripcion : "Sin Categoría",
                        Proveedor = p != null ? p.razon_social : "Sin Proveedor",
                        RFC = p != null ? p.rfc : "S/R",
                        Contacto_Proveedor = p != null ? p.nombre_contacto : "Sin Contacto",
                        Telefono_Principal = p != null ? p.tel_principal : "S/T",
                        Email_Proveedor = p != null ? p.email : "Sin Correo",
                        Estatus_Proveedor = p != null ? p.estatus : "Desconocido",

                        Direccion_Completa = d != null ? (d.calle + " #" + d.no_ext + ", " + d.colonia + ", " + d.localidad) : "Sin Dirección",
                        Codigo_Postal = d != null ? d.cod_postal : "S/CP"

                    }).ToList();
        }
    }
}