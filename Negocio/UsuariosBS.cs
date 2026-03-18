using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entidades;
using Datos;
using System.IO;

namespace Negocio
{
    public class UsuariosBS
    {
        private string sBaseDatos;
        private Respuesta resp = new Respuesta();
        private string sPathDescarga = "C:\\inetpub\\wwwroot\\file\\Servicio_Sistema_Gestion_Transporte";
        private string sPathSubida = "C:\\Program Files\\Integra Empresarial\\Sistema_Gestion_Transporte";

        public UsuariosBS(string sBaseDatos)
        {
            this.sBaseDatos = sBaseDatos;
        }

        public object Obtiene_Lista_Roles(int iIdEmpresa)
        {
            List<Lista_Roles> listaDatos = new List<Lista_Roles>();
            try
            {
                listaDatos = new UsuariosDAC(sBaseDatos).Obtiene_Lista_Roles(iIdEmpresa);

                if (listaDatos.Count > 0)
                {
                    resp.setDatos(new { listaDatos });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se actualizo la informacion.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al actualizar los datos." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }

        public object Actualizar_Usuarios(int iTipo, int iIdEmpresa, int? iIdUsuario, string sNombre, int? iIdRol, string sEmail, string sContrasenia, byte? bEstatus, int? iUsuarioRol)
        {
            int? dato = null;
            try
            {
                dato = new UsuariosDAC(sBaseDatos).Actualizar_Usuarios(iTipo, iIdEmpresa, iIdUsuario, sNombre, iIdRol, sEmail, sContrasenia, bEstatus, iUsuarioRol);

                if (dato != null)
                {
                    resp.setDatos(new { dato });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se actualizo la informacion.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al actualizar los datos." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }

        public object Trae_Usuarios(int iIdEmpresa)
        {
            List<Lista_Usuario> listaDatos = new List<Lista_Usuario>();
            try
            {
                listaDatos = new UsuariosDAC(sBaseDatos).Trae_Usuarios(iIdEmpresa);

                if (listaDatos.Count > 0)
                {
                    resp.setDatos(new { listaDatos });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se actualizo la informacion.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al actualizar los datos." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }

        public object Trae_Roles_Usuarios(int iIdEmpresa, int iIdUsuario)
        {
            List<Lista_Roles> listaDatos = new List<Lista_Roles>();
            try
            {
                listaDatos = new UsuariosDAC(sBaseDatos).Trae_Roles_Usuarios(iIdEmpresa, iIdUsuario);

                if (listaDatos.Count > 0)
                {
                    resp.setDatos(new { listaDatos });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se actualizo la informacion.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al actualizar los datos." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }

        public object Trae_Programa_Rol(int iIdEmpresa, int iIdRol)
        {
            List<Lista_Programa> listaDatos = new List<Lista_Programa>();
            try
            {
                listaDatos = new UsuariosDAC(sBaseDatos).Trae_Programa_Rol(iIdEmpresa, iIdRol);

                if (listaDatos.Count > 0)
                {
                    resp.setDatos(new { listaDatos });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se actualizo la informacion.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al actualizar los datos." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }
    }
}
