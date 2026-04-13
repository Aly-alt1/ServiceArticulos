using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace webArticulos.Web
{
    /// <summary>
    /// Descripción breve de WebProveedores
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WebProveedores : System.Web.Services.WebService
    {
        [WebMethod]
        public bool Guardar(Models.Proveedor pModel, Models.Direccion_Proveedor dModel)
        {
            Services.ServicesProveedores Servicio = new Services.ServicesProveedores();
            return Servicio.Guardar(pModel, dModel);
        }

        [WebMethod]
        public bool Eliminar(int id)
        {
            Services.ServicesProveedores Servicio = new Services.ServicesProveedores();
            return Servicio.EliminarProveedor(id);
        }

        [WebMethod]
        public List<Models.Proveedor> GetTodosProveedores()
        {
            webArticulos.Data.proyectoEntities Servicio = new webArticulos.Data.proyectoEntities(); 
            List<Models.Proveedor> listaModels = new List<Models.Proveedor>();

            foreach (var item in Servicio.proveedor.ToList())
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

                var dir = Servicio.direccion_proveedor.FirstOrDefault(d => d.id == item.id);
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
            return listaModels;
        }

        [WebMethod]
        public List<Models.Proveedor> GetProveedoresActivos()
        {
            Services.ServicesProveedores Servicio = new Services.ServicesProveedores();

            return Servicio.GetProveedoresActivos();
        }
    }
}
