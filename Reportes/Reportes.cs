using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;

namespace Reportes
{
    public class Reportes
    {
        //public static ReportDocument reporteProveedor(Proveedor dataSet)
        //{
        //    Proveedores reporte = new Proveedores();
        //    reporte.SetDataSource(dataSet);
        //    return reporte;
        //}

        public static Image GetCompanyLogo(string ruta)
        {
            FileStream file;
            //string ruta = HttpContext.Current.Session["sImgEmpresa"].ToString();
            //ruta = ruta.Replace("D:", "E:");
            try
            {
                @file = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
            catch
            {
                return null;

            }
            return Image.FromStream(@file);

        }


        public static byte[] ImageToByteArray(Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }
    }
}
