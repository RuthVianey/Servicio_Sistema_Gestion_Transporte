using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entidades
{
    public class Drop
    {
        public int? Numero { set; get; }
        public string Descripcion { set; get; }
        public decimal? Cantidad { set; get; }
    }
    public class Drop2
    {
        public int? numero { set; get; }
        public string descripcion { set; get; }
        public decimal? Cantidad { set; get; }
    }

    public class DropClaves
    {
        public string Numero { set; get; }
        public string Descripcion { set; get; }
    }
    public class Taller_Impuestos_Konexus_
    {
        public int? Numero { set; get; }
        public string Descripcion { set; get; }
        public decimal? Cantidad { set; get; }
        public bool? Porcentaje { set; get; }
    }
}
