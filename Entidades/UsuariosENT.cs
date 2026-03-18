using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entidades
{
    public class Lista_Roles
    {
        public int? IdRol { set; get; }
        public string Nombre { set; get; }
    }

    public class Lista_Usuario
    {
        public int? IdUsuario { set; get; }
        public string Nombre { set; get; }
    }

    public class Lista_Programa
    {
        public int? IdPrograma { set; get; }
        public string Nombre { set; get; }
    }
}
