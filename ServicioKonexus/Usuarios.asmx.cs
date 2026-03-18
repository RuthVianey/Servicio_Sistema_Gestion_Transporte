using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Negocio;

namespace Servicio_Sistema_Gestion_Transporte
{
    /// <summary>
    /// Descripción breve de Usuarios
    /// </summary>
    [WebService(Namespace = "http://www.Servicio_Sistema_Gestion_Transporte.com.mx/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class Usuarios : System.Web.Services.WebService
    {
        [WebMethod(Description = "listaDatos")]
        public object Obtiene_Lista_Roles(string sBaseDatos, int iIdEmpresa)
        {
            return new UsuariosBS(sBaseDatos.Trim().ToUpper()).Obtiene_Lista_Roles(iIdEmpresa);
        }

        [WebMethod(Description = "datos")]
        public object Actualizar_Usuarios(string sBaseDatos, int iIdEmpresa, int iTipo, int? iIdUsuario, string sNombre, int? iIdRol, string sEmail, string sContrasenia, byte? bEstatus, int? iUsuarioRol)
        {
            return new UsuariosBS(sBaseDatos.Trim().ToUpper()).Actualizar_Usuarios(iTipo, iIdEmpresa, iIdUsuario, sNombre, iIdRol, sEmail, sContrasenia, bEstatus, iUsuarioRol);
        }

        [WebMethod(Description = "listaDatos")]
        public object Trae_Usuarios(string sBaseDatos, int iIdEmpresa)
        {
            return new UsuariosBS(sBaseDatos.Trim().ToUpper()).Trae_Usuarios(iIdEmpresa);
        }

        [WebMethod(Description = "listaDatos")]
        public object Trae_Roles_Usuarios(string sBaseDatos, int iIdEmpresa, int iIdUsuario)
        {
            return new UsuariosBS(sBaseDatos.Trim().ToUpper()).Trae_Roles_Usuarios(iIdEmpresa, iIdUsuario);
        }

        [WebMethod(Description = "listaDatos")]
        public object Trae_Programa_Rol(string sBaseDatos, int iIdEmpresa, int iIdRol)
        {
            return new UsuariosBS(sBaseDatos.Trim().ToUpper()).Trae_Programa_Rol(iIdEmpresa, iIdRol);
        }
    }
}
