using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Negocio.Generales;

namespace Servicio_Sistema_Gestion_Transporte.Generales
{
    /// <summary>
    /// Descripción breve de Compras
    /// </summary>
    [WebService(Namespace = "http://www.Servicio_Sistema_Gestion_Transporte.com.mx/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class Empresa : System.Web.Services.WebService
    {
        [WebMethod(Description = "listaDatos")]
        public object EmpresaABC(string sBaseDatos, int iNumeroEmpresa, int iNumeroPersona)
        {
            return new EmpresaBS(sBaseDatos.Trim().ToUpper()).EmpresaABC(iNumeroEmpresa, iNumeroPersona);
        }

    }
}
