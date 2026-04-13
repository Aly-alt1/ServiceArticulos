using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;
using webArticulos.Models;

namespace webArticulos.Services
{
    public class ServicesProveedores
    {

        proyectoEntities db = null;

        public ServicesProveedores()
        {
            db = new proyectoEntities();
        }

        public bool Guardar(Models.Proveedor pModel, Models.Direccion_Proveedor dModel)
         {
            var transaccion = db.Database.BeginTransaction();
            try
            {
                var p = db.proveedor.Find(pModel.Id_proveedor);
                bool esNuevo = (p == null);

                if (esNuevo)
                {
                    p = new proveedor();
                    p.razon_social = pModel.Razon_social;
                    p.rfc = pModel.Rfc;
                    p.fecha_registro = DateTime.Now; 
                    p.estatus = pModel.Estatus ?? "Activo"; 
                    db.proveedor.Add(p);
                }

                
                p.nombre_contacto = pModel.Nombre_contacto;
                p.tel_principal = pModel.Tel_principal;
                p.tel_movil = pModel.Tel_movil;
                p.email = pModel.E_mail;
                if (!esNuevo) p.estatus = pModel.Estatus;

                var d = esNuevo ? new direccion_proveedor() : db.direccion_proveedor.FirstOrDefault(dir => dir.id == p.id);

                if (d == null && !esNuevo) 
                {
                    d = new direccion_proveedor();
                }
                d.calle = dModel.Calle;
                d.no_int = dModel.Num_inter;
                d.no_ext = dModel.Num_exter;
                d.colonia = dModel.Colonia;
                d.localidad = dModel.Localidad;
                d.pais = dModel.Pais;
                d.cod_postal = dModel.Cod_postal;

                p.direccion_proveedor = d;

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

        public bool EliminarProveedor(int id)
        {
            var transaccion = db.Database.BeginTransaction();
            try
            {
                var p = db.proveedor.Find(id);
                if (p == null) return false;

                var listaArticulos = db.articulo.Where(a => a.id_proveedor == id).ToList();

                if (listaArticulos.Count >= 2)
                {
                    transaccion.Rollback();
                    return false;
                }

                if (listaArticulos.Count == 1)
                {
                    db.articulo.Remove(listaArticulos.First());
                }

                var d = db.direccion_proveedor.FirstOrDefault(dir => dir.id == id);
                if (d != null)
                {
                    db.direccion_proveedor.Remove(d);
                }

                db.proveedor.Remove(p);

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

        public List<webArticulos.Data.proveedor> GetTodos()
        {
            try 
            { 
                return db.proveedor.ToList(); 
            }
            catch 
            {
                return new List<webArticulos.Data.proveedor>(); 
            }
        }

        public List<Models.Proveedor> GetProveedoresActivos()
        {
            List<Models.Proveedor> listaModels = new List<Models.Proveedor>();

            try
            {
                var proveedoresActivos = db.proveedor.Where(p => p.estatus == "Activo").ToList();

                foreach (var item in proveedoresActivos)
                {
                    Models.Proveedor p = new Models.Proveedor();
                    p.Id_proveedor = item.id;
                    p.Razon_social = item.razon_social;
                    p.Rfc = item.rfc;
                    p.Nombre_contacto = item.nombre_contacto;
                    p.Tel_principal = item.tel_principal;
                    p.Tel_movil = item.tel_movil;
                    p.E_mail = item.email;
                    p.Estatus = item.estatus;

                    var dir = db.direccion_proveedor.FirstOrDefault(d => d.id == item.id);
                    if (dir != null)
                    {
                        p.Calle = dir.calle;
                        p.Colonia = dir.colonia;
                        p.Cod_postal = dir.cod_postal;
                        p.Localidad = dir.localidad;
                        p.Pais = dir.pais;
                        p.Num_inter = dir.no_int;
                        p.Num_exter = dir.no_ext;
                    }

                    listaModels.Add(p);
                }
            }
            catch
            {

            }

            return listaModels;
        }
    }

}