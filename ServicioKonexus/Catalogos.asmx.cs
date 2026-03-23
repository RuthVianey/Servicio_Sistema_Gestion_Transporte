using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Negocio;

namespace Servicio_Sistema_Gestion_Transporte
{
    /// <summary>
    /// Descripción breve de Catalogos
    /// </summary>
    [WebService(Namespace = "http://www.Servicio_Sistema_Gestion_Transporte.com.mx/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class Catalogos : System.Web.Services.WebService
    {
        [WebMethod(Description = "dato")]
        public object Actualizar_Choferes(string sBaseDatos, int iTipo, int iIdEmpresa, int iIdChofer, string sNombre, byte? bTipoPago, decimal? dSueldoBaseSemanal, decimal? dCostoPorKm, string sLicencia, byte? bEstatus)
        {
            return new CatalogosBS(sBaseDatos.Trim().ToUpper()).Actualizar_Choferes(iTipo, iIdEmpresa, iIdChofer, sNombre, bTipoPago, dSueldoBaseSemanal, dCostoPorKm, sLicencia, bEstatus);
        }

        [WebMethod(Description = "listaDatos")]
        public object Obtiene_Datos_Choferes(string sBaseDatos, int iIdEmpresa)
        {
            return new CatalogosBS(sBaseDatos.Trim().ToUpper()).Obtiene_Datos_Choferes(iIdEmpresa); 
        }
    }
}
