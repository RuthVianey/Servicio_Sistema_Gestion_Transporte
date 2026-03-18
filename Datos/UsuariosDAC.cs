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
    public class UsuariosDAC : ConexionBD
    {
        public UsuariosDAC(string BD) : base(BD) { }
        
        public List<Lista_Roles> Obtiene_Lista_Roles(int iIdEmpresa)
        {
            List<Lista_Roles> listaDatos = new List<Lista_Roles>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@IdEmpresa", (object)iIdEmpresa);

                    object[] parametros = new object[] { _IdEmpresa };

                    listaDatos = db.Database.SqlQuery<Lista_Roles>("sp_Rol_DatosLista @IdEmpresa ", parametros).ToList();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return listaDatos;
        }
        public int? Actualizar_Usuarios(int iTipo, int iIdEmpresa, int? iIdUsuario, string sNombre, int? iIdRol, string sEmail, string sContrasenia, byte? bEstatus, int? iUsuarioRol)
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

                    //var _IdEmpresa = new SqlParameter("@IdEmpresa", (object)iIdEmpresa);
                    var _Tipo = new SqlParameter("@Tipo", iTipo == null ? DBNull.Value : (object)iTipo);
                    var _IdEmpresa = new SqlParameter("@IdEmpresa", iIdEmpresa == null ? DBNull.Value : (object)iIdEmpresa);
                    var _IdUsuario = new SqlParameter("@IdUsuario", iIdUsuario == null ? DBNull.Value : (object)iIdUsuario);
                    var _Nombre = new SqlParameter("@Nombre", sNombre == null ? DBNull.Value : (object)sNombre);
                    var _IdRol = new SqlParameter("@IdRol", iIdRol == null ? DBNull.Value : (object)iIdRol);
                    var _Email = new SqlParameter("@Email", sEmail == null ? DBNull.Value : (object)sEmail);
                    var _Contrasenia = new SqlParameter("@Contrasenia", sContrasenia == null ? DBNull.Value : (object)sContrasenia);
                    var _Estatus = new SqlParameter("@Estatus", bEstatus == null ? DBNull.Value : (object)bEstatus);
                    var _UsuarioRol = new SqlParameter("@UsuarioRol", iUsuarioRol == null ? DBNull.Value : (object)iUsuarioRol);

                    object[] parametros = new object[] { _Tipo, _IdEmpresa, _IdUsuario, _Nombre, _IdRol, _Email, _Contrasenia, _Estatus, _UsuarioRol };

                    dato = db.Database.SqlQuery<int?>("sp_Usuarios @Tipo, @IdEmpresa, @IdUsuario, @Nombre, @IdRol, @Email, @Contrasenia, @Estatus, @UsuarioRol ", parametros).ToList()[0];
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return dato;
        }
        public List<Lista_Usuario> Trae_Usuarios(int iIdEmpresa)
        {
            List<Lista_Usuario> listaDatos = new List<Lista_Usuario>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@IdEmpresa", (object)iIdEmpresa);

                    object[] parametros = new object[] { _IdEmpresa };

                    listaDatos = db.Database.SqlQuery<Lista_Usuario>("sp_Usuarios_Trae @IdEmpresa ", parametros).ToList();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return listaDatos;
        }
        public List<Lista_Roles> Trae_Roles_Usuarios(int iIdEmpresa, int iIdUsuario)
        {
            List<Lista_Roles> listaDatos = new List<Lista_Roles>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@IdEmpresa", (object)iIdEmpresa);
                    var _IdUsuario = new SqlParameter("@IdUsuario", (object)iIdUsuario);

                    object[] parametros = new object[] { _IdEmpresa, _IdUsuario };

                    listaDatos = db.Database.SqlQuery<Lista_Roles>("sp_Usuarios_Roles @IdEmpresa, @IdUsuario ", parametros).ToList();
                    db.Database.Connection.Close();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return listaDatos;
        }
        public List<Lista_Programa> Trae_Programa_Rol(int iIdEmpresa, int iIdRol)
        {
            List<Lista_Programa> listaDatos = new List<Lista_Programa>();
            try
            {
                using (var db = new DbContext(CONEXION))
                {
                    db.Database.Connection.Open();
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    db.Database.CommandTimeout = 0;

                    var _IdEmpresa = new SqlParameter("@IdEmpresa", (object)iIdEmpresa);
                    var _IdRol = new SqlParameter("@IdRol", (object)iIdRol);

                    object[] parametros = new object[] { _IdEmpresa, _IdRol };

                    listaDatos = db.Database.SqlQuery<Lista_Programa>("sp_Rol_Programa @IdEmpresa, @IdRol ", parametros).ToList();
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
