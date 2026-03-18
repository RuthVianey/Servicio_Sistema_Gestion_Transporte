using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Entidades;
using Datos.Generales;

namespace Negocio.Generales
{
    public class EmpresaBS
    {
        private string sBaseDatos;
        private string sPath = "C:\\inetpub\\wwwroot\\file\\Konexus_Almacenes";
        //private string sPathDescarga = "\\file\\Konexus_Almacenes";

        public EmpresaBS(string sBaseDatos)
        {
            this.sBaseDatos = sBaseDatos;
        }

        public object EmpresaABC(int iNumeroEmpresa, int iNumeroPersona)
        {
            Respuesta resp = new Respuesta();
            int? iDato = null;
            try
            {
                iDato = new EmpresaDAC(sBaseDatos).EmpresaABC(iNumeroEmpresa, iNumeroPersona);
                if (iDato != null)
                {
                    resp.setDatos(new { iDato });
                }
                else
                {
                    resp.setEstatus(0);
                    resp.setMensaje("No se encontraron datos del proveedor.");
                }
            }
            catch (Exception ex)
            {
                resp.setEstatus(-1);
                resp.setMensaje("Ocurrio un error al buscar los datos del proveedor." + ex.Message);
            }
            return resp.GetRespuestaJSON();
        }
    }
}
