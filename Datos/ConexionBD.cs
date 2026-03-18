using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;

namespace Datos
{
    public class ConexionBD
    {
        protected string CONEXION;

        public ConexionBD(string bd)
        {
            this.CONEXION = "ConexionEntity_" + bd;
        }

        protected string ConectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings[CONEXION].ConnectionString;
            }
        }
    }
}
