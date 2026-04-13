using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using webArticulos.Data;
using webArticulos.Models;

namespace webArticulos.Services
{
    public class ServiceClasificacion
    {
        proyectoEntities db = null;

        public ServiceClasificacion()
        {
            db = new proyectoEntities();
        }

        public List<clasificacion> GetClasificaciones()
        {
            return db.clasificacion.OrderByDescending(c => c.descripcion).ToList();
        }

        public bool Guardar(Models.Clasificacion model)
        {
            var transaccion = db.Database.BeginTransaction();
            try
            {
                clasificacion c = db.clasificacion.Find(model.Id_clasificacion);

                if (c == null)
                {
                    c = new clasificacion();
                    db.clasificacion.Add(c);
                }
                c.descripcion = model.Descripcion;
                c.nivel_clasificacion = model.Nivel_clasificacion;

                db.SaveChanges();
                transaccion.Commit();
                return true;
            }
            catch
            {
                transaccion.Rollback();
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            if (db.articulo.Any(a => a.id_Clasificacion == id)) return false;

            var c = db.clasificacion.Find(id);
            if (c != null)
            {
                db.clasificacion.Remove(c);
                return db.SaveChanges() > 0;
            }
            return false;
        }
    }
}