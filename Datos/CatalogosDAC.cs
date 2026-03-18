using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data.Entity;
using System.Data;

namespace Datos
{
    public class CatalogosDAC : ConexionBD
    {
        public CatalogosDAC(string BD) : base(BD) { }

        public int? Actualizar_Choferes(int iTipo, int iIdEmpresa, int iIdChofer, string sNombre, byte? bTipoPago, decimal? dSueldoBaseSemanal, decimal? dCostoPorKm, string sLicencia, byte? bEstatus)
        {
            int? dato = null;
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _Tipo = new SqlParameter("@Tipo", iTipo == null ? DBNull.Value : (object)iTipo);
                    var _IdEmpresa = new SqlParameter("@IdEmpresa", iIdEmpresa == null ? DBNull.Value : (object)iIdEmpresa);
                    var _IdChofer = new SqlParameter("@IdChofer", iIdChofer == null ? DBNull.Value : (object)iIdChofer);
                    var _Nombre = new SqlParameter("@Nombre", sNombre == null ? DBNull.Value : (object)sNombre);
                    var _TipoPago = new SqlParameter("@TipoPago", bTipoPago == null ? DBNull.Value : (object)bTipoPago);
                    var _SueldoBaseSemanal = new SqlParameter("@SueldoBaseSemanal", dSueldoBaseSemanal == null ? DBNull.Value : (object)dSueldoBaseSemanal);
                    var _CostoPorKm = new SqlParameter("@CostoPorKm", dCostoPorKm == null ? DBNull.Value : (object)dCostoPorKm);
                    var _Licencia = new SqlParameter("@Licencia", sLicencia == null ? DBNull.Value : (object)sLicencia);
                    var _Estatus = new SqlParameter("@Estatus", bEstatus == null ? DBNull.Value : (object)bEstatus);

                    object[] parametros = new object[] { _Tipo, _IdEmpresa, _IdChofer, _Nombre, _TipoPago, _SueldoBaseSemanal, _CostoPorKm, _Licencia, _Estatus };

                    dato = db.Database.SqlQuery<int?>("sp_Choferes @Tipo, @IdEmpresa, @IdChofer, @Nombre, @TipoPago, @SueldoBaseSemanal, @CostoPorKm, @Licencia, @Estatus ", parametros).ToList()[0];
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return dato;
        }

        public List<Datos_Choferes> Obtiene_Datos_Choferes(int iIdEmpresa)
        {
            List<Datos_Choferes> listaDatos = new List<Datos_Choferes>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@IdEmpresa", iIdEmpresa == null ? DBNull.Value : (object)iIdEmpresa);

                    object[] parametros = new object[] { _IdEmpresa };

                    listaDatos = db.Database.SqlQuery<Datos_Choferes>("sp_Choferes_Datos @IdEmpresa ", parametros).ToList();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return listaDatos;
        }
    }
}
