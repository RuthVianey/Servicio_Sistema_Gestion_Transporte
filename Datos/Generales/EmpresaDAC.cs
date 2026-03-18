using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Data.SqlClient;

namespace Datos.Generales
{
    public class EmpresaDAC : ConexionBD
    {
        public EmpresaDAC(string BD) : base(BD) { }


        public int? EmpresaABC(int iNumeroEmpresa, int iNumeroPersona)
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

                    var numeroEmpresa = new SqlParameter("@Numero_Empresa", iNumeroEmpresa);

                    object[] parametros = new object[] { numeroEmpresa };

                    dato = db.Database.SqlQuery<int?>("sp_Empresa @Numero_Empresa", parametros).ToList()[0];
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return dato;
        }
    }
}
