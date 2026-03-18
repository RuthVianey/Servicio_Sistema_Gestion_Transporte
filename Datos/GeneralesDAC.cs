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
    public class GeneralesDAC : ConexionBD
    {
        public GeneralesDAC(string BD) : base(BD) { }

        public int? Actualizar_Empresa(int iTipo, int iIdEmpresa, string sNombre_Completo, string sNombre_Corto, string sRFC, string sCalle, string sColonia, string sMunicipio, string sEstado, string sCodigo_Postal, string sTelefono, string sRutaLogo)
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
                    var _Nombre_Completo = new SqlParameter("@Nombre_Completo", sNombre_Completo == null ? DBNull.Value : (object)sNombre_Completo);
                    var _Nombre_Corto = new SqlParameter("@Nombre_Corto", sNombre_Corto == null ? DBNull.Value : (object)sNombre_Corto);
                    var _RFC = new SqlParameter("@RFC", sRFC == null ? DBNull.Value : (object)sRFC);
                    var _Calle = new SqlParameter("@Calle", sCalle == null ? DBNull.Value : (object)sCalle);
                    var _Colonia = new SqlParameter("@Colonia", sColonia == null ? DBNull.Value : (object)sColonia);
                    var _Municipio = new SqlParameter("@Municipio", sMunicipio == null ? DBNull.Value : (object)sMunicipio);
                    var _Estado = new SqlParameter("@Estado", sEstado == null ? DBNull.Value : (object)sEstado);
                    var _Codigo_Postal = new SqlParameter("@Codigo_Postal", sCodigo_Postal == null ? DBNull.Value : (object)sCodigo_Postal);
                    var _Telefono = new SqlParameter("@Telefono", sTelefono == null ? DBNull.Value : (object)sTelefono);
                    var _RutaLogo = new SqlParameter("@RutaLogo", sRutaLogo == null ? DBNull.Value : (object)sRutaLogo);

                    object[] parametros = new object[] { _Tipo, _IdEmpresa, _Nombre_Completo, _Nombre_Corto, _RFC, _Calle, _Colonia, _Municipio, _Estado, _Codigo_Postal, _Telefono, _RutaLogo };

                    dato = db.Database.SqlQuery<int?>("sp_Empresa @Tipo, @IdEmpresa, @Nombre_Completo, @Nombre_Corto, @RFC, @Calle, @Colonia, @Municipio, @Estado, @Codigo_Postal, @Telefono, @RutaLogo", parametros).ToList()[0];
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return dato;
        }
        public List<Obtienen_Datos_Empresa> Obtienen_Datos_Empresa(int iIdEmpresa)
        {
            List<Obtienen_Datos_Empresa> listaDatos = new List<Obtienen_Datos_Empresa>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@Idempresa", iIdEmpresa == null ? DBNull.Value : (object)iIdEmpresa);

                    object[] parametros = new object[] { _IdEmpresa };

                    listaDatos = db.Database.SqlQuery<Obtienen_Datos_Empresa>("sp_Empresa_Datos @Idempresa ", parametros).ToList();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return listaDatos;
        }
        public List<Usuarios_Empresa> Obtiene_Empresa_Por_Correo(string sEmail)
        {
            List<Usuarios_Empresa> listaDatos = new List<Usuarios_Empresa>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _Email = new SqlParameter("@Email", sEmail == null ? DBNull.Value : (object)sEmail);

                    object[] parametros = new object[] { _Email };

                    listaDatos = db.Database.SqlQuery<Usuarios_Empresa>("sp_Usuarios_Empresa @Email ", parametros).ToList();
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
