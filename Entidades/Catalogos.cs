using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Entidades
{
    public class Datos_Choferes
    {
        public int? IdChofer { set; get; }
        public string Nombre { set; get; }
        public byte? TipoPago { set; get; }
        public decimal? SueldoBaseSemanal { set; get; }
        public decimal? CostoPorKm { set; get; }
        public string Licencia { set; get; }
        public byte? Estatus { set; get; }
    }
}
