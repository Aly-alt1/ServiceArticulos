using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Description;
using webArticulos.Services;

namespace webArticulos.Web
{
    /// <summary>
    /// Descripción breve de WebClasificacion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WebClasificacion : System.Web.Services.WebService
    {

        [WebMethod]
        public List<Models.Clasificacion> GetClasificaciones()
        {
            ServiceClasificacion Servicio = new ServiceClasificacion();
            List<Models.Clasificacion> listaModels = new List<Models.Clasificacion>();

            foreach (var item in Servicio.GetClasificaciones())
            {
                Models.Clasificacion c = new Models.Clasificacion();
                c.Id_clasificacion = item.id;
                c.Descripcion = item.descripcion;
                c.Nivel_clasificacion = (int)item.nivel_clasificacion; 

                listaModels.Add(c);
            }
            return listaModels;
        }

        [WebMethod]
        public bool Guardar(Models.Clasificacion clasificacionModel)
        {
            ServiceClasificacion Servicio = new ServiceClasificacion();
            return Servicio.Guardar(clasificacionModel);
        }

        [WebMethod]
        public bool Eliminar(int id)
        {
            ServiceClasificacion Servicio = new ServiceClasificacion();
            return Servicio.Eliminar(id);
        }
    }
}
