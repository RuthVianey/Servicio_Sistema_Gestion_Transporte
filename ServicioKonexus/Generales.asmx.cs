using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Negocio;

namespace Servicio_Sistema_Gestion_Transporte
{
    /// <summary>
    /// Descripción breve de CuentasPorPagar
    /// </summary>
    [WebService(Namespace = "http://www.Servicio_Sistema_Gestion_Transporte.com.mx/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class Generales : System.Web.Services.WebService
    {
        [WebMethod(Description = "dato")]
        public object Actualizar_Empresa(string sBaseDatos, int iTipo, int iIdEmpresa, string sNombre_Completo, string sNombre_Corto, string sRFC, string sCalle, string sColonia, string sMunicipio, string sEstado, string sCodigo_Postal, string sTelefono, string sRutaLogo, string sTipoImagen)
        {
            return new GeneralesBS(sBaseDatos.Trim().ToUpper()).Actualizar_Empresa(iTipo, iIdEmpresa, sNombre_Completo, sNombre_Corto, sRFC, sCalle, sColonia, sMunicipio, sEstado, sCodigo_Postal, sTelefono, sRutaLogo, sTipoImagen);
        }

        [WebMethod(Description = "listaDatos")]
        public object Obtienen_Datos_Empresa(string sBaseDatos, int iIdEmpresa)
        {
            return new GeneralesBS(sBaseDatos.Trim().ToUpper()).Obtienen_Datos_Empresa(iIdEmpresa);
        }

        [WebMethod(Description = "listaDatos")]
        public object Obtiene_Empresa_Por_Correo(string sBaseDatos, string sEmail)
        {
            return new GeneralesBS(sBaseDatos.Trim().ToUpper()).Obtiene_Empresa_Por_Correo(sEmail);
        }
    }
}
    