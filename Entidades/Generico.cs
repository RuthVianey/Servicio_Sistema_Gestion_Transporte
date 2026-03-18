using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entidades
{
    public class NombrePersonal
    {
        public string Nombre { set; get; }
        public string Paterno { set; get; }
        public string Materno { set; get; }
    }

    public class DatosSolicitante
    {
        public int Clas_Depto { set; get; }

        public string Desc_Depto { set; get; }

        public int Clas_Seccion { set; get; }

        public string Desc_Seccion { set; get; }

        public int Clas_Puesto { set; get; }

        public string Desc_Puesto { set; get; }
    }

    public class UnidadMedida
    {
        public int? Numero { set; get; }
        public string Descripcion { set; get; }
        public string Unidad_Medida { set; get; }
        public int? Clas_TProducto { set; get; }
        public int? Clas_Producto { set; get; }
        public int? Clas_TConcepto { set; get; }
        public int? Clas_Concepto { set; get; }
        public int? Familia { set; get; }
        
    }

    public class ArticulosRelacionDepto
    {
        public int? Numero { set; get; }
        public string Descripcion { set; get; }
        public decimal? Cantidad { set; get; }
    }

    public class DepartamentosPersonas
    {
        public int? Numero { set; get; }
        public string Descripcion { set; get; }
        public int? NoPues { set; get; }
        public string Puesto { set; get; }
        public string Departamento { set; get; }
        public string Seccion { set; get; }
    }




    public class Persona {


        public int? Numero { set; get; }
        public string Nombre { set; get; }
        public string Paterno { set; get; }
        public string Materno { set; get; }
        public string Nombre_Completo { set; get; }
        public string RFC { set; get; }
        public string correo_electronico { set; get; }
        public DomicilioPersona domicilio { set; get; }
        

    }


    public class DomicilioPersona {

        public int? Numero { set; get; }
        public int? Numero_Persona { set; get; }
        public string Domicilio { set; get; }
        public string Colonia { set; get; }
        public string Delegacion_Municipio { set; get; }
        public string Estado { set; get; }
        public string Codigo_postal { set; get; }
        public string Telefono { set; get; }
        public string Fax { set; get; }
        public string Pais { set; get; }
        
    }

    public class ConsultaProductosGeneral
    { 
        public string Des_Tipo_producto { set; get; }
        public string Producto { set; get; }
        public string Concepto { set; get; }
        public decimal? Precio { set; get; }
        public string Fecha_Alta { set; get; }
        public string Identificador { set; get; }
        public string Codigo { set; get; }
        public int? Estatus_Concepto { set; get; }
        public string Des_Estatus_Concepto { set; get; }
        public string Ruta_imagen { set; get; }
    }

    public class Perfil_Programa_Consulta_c
    {
        public string Alta { set; get; }
        public string Modificacion { set; get; }
        public string Baja { set; get; }
        public string Autoriza { set; get; }
    }

    public class Bitacora_Proceso_Correos
    {
        public int? Numero { set; get; }
        public string Correo { set; get; }
        public string Titulo_Correo { set; get; }
        public string Fecha { set; get; }
        public string Remitente { set; get; }
        public string Archivo { set; get; }
        public string Estatus { set; get; }
        public string Comentario { set; get; }
    }

    public class ObtencionCorreosContactoCliente
    {
        public string correo_electronico { set; get; }
    }
    //public class logoReport
    //{
    //    public string Ruta_Key { set; get; }
    //    public string Contraseña_Key { set; get; }
    //    public string Ruta_Cer { set; get; }
    //    public string Ruta_Logo { set; get; }
    //}
}