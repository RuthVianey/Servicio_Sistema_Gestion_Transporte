using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entidades;
using Datos;
using System.IO;

namespace Negocio
{
    public class CatalogosBS
    {
        private string sBaseDatos;
        private Respuesta resp = new Respuesta();
        private string sPathDescarga = "C:\\inetpub\\wwwroot\\file\\Servicio_Sistema_Gestion_Transporte";
        private string sPathSubida = "C:\\Program Files\\Integra Empresarial\\Sistema_Gestion_Transporte";

        public CatalogosBS(string sBaseDatos)
        {
            this.sBaseDatos = sBaseDatos;
        }

        public object Actualizar_Choferes(int iTipo, int iIdEmpresa, int iIdChofer, string sNombre, byte? bTipoPago, decimal? dSueldoBaseSemanal, decimal? dCostoPorKm, string sLicencia, byte? bEstatus)
        {
            int? dato = null;
            try
            {
                dato = new CatalogosDAC(sBaseDatos).Actualizar_Choferes(iTipo, iIdEmpresa, iIdChofer, sNombre, bTipoPago, dSueldoBaseSemanal, dCostoPorKm, sLicencia, bEstatus);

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

        public object Obtiene_Datos_Choferes(int iIdEmpresa)
        {
            List<Datos_Choferes> listaDatos = new List<Datos_Choferes>();
            try
            {
                listaDatos = new CatalogosDAC(sBaseDatos).Obtiene_Datos_Choferes(iIdEmpresa);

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
