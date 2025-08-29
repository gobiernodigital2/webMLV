using clsDatos;
using clsDatos.AppLaboral;
using clsEntidades;
using clsEntidades.AppLaboral;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsLogica
{
    public class clsAdmin
    {

        public static List<entAppUsuario> pcsListarUsuarios()
        {
            entAppUsuario prmEntUsuario = new entAppUsuario();
            prmEntUsuario.Flag = 10;
            List<entAppUsuario> objResult = daoUsuario.DtaSel(prmEntUsuario);

            return objResult;
        }

        public static List<entLabAnuncio> PcsListarAnuncios(entLabAnuncio prmFormEntity, ref List<Object> prmObjects) //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        {
            var objGraficoAnuncios = new List<object>();
            var objGraficoVacantes = new List<object>();
            var objGraficoPostulan = new List<object>();

            List<String> lstFechaPublicacion = new List<String>();
            List<Int32> lstNumeroAnuncios = new List<Int32>();
            List<Int32> lstNumeroVacantes = new List<Int32>();
            List<Int32> lstNumeroPostulaciones = new List<Int32>();

            entLabAnuncio prmEntAnuncio = new entLabAnuncio();
            prmEntAnuncio.Flag = 200;
            if (prmFormEntity.FechaPublicacionDesde > Convert.ToDateTime("01/01/2025"))
            {
                prmEntAnuncio.FechaPublicacion = string.Format("{0}|{1}", prmFormEntity.FechaPublicacionDesde.ToString("yyyyMMdd"), prmFormEntity.FechaPublicacionHasta.ToString("yyyyMMdd"));
            }

            List<Entity> lstEntidades = new List<Entity>();
            lstEntidades.Add(new entLabAnuncio());
            lstEntidades.Add(new entLabAnuncio());
            List<List<Entity>> objAnuncios = daoAnuncio.DtaSel(prmEntAnuncio, lstEntidades);
            //List<List<entLabAnuncio>> objAnuncios = daoAnuncio.DtaSel(prmEntAnuncio, lstEntidades);

            List<entLabAnuncio> lstReporteAnuncios = new List<entLabAnuncio>();
            foreach(entLabAnuncio objAnuncio in objAnuncios[0])
            {
                entLabAnuncio entAnuncio = new entLabAnuncio();
                entAnuncio.CopyToMe(objAnuncio);
                lstReporteAnuncios.Add(entAnuncio);
            }

            List<entLabAnuncio> lstGraficosAnuncios = new List<entLabAnuncio>();
            foreach (entLabAnuncio objAnuncio in objAnuncios[1])
            {
                if (objAnuncio.AudStatus == 1)
                {
                    objGraficoAnuncios.Add(new { PeriodoPublicacion = objAnuncio.FechaPublicacion, NumeroAnuncios = objAnuncio.NumeroAnuncios });
                    objGraficoVacantes.Add(new { PeriodoPublicacion = objAnuncio.FechaPublicacion, NumeroVacantes = objAnuncio.NumeroVacantes });
                    objGraficoPostulan.Add(new { PeriodoPublicacion = objAnuncio.FechaPublicacion, NumeroPostulaciones = objAnuncio.NumeroPostulaciones });
                }
                lstFechaPublicacion.Add(objAnuncio.FechaPublicacion);
                lstNumeroAnuncios.Add(objAnuncio.TotalAnuncios);                // lstNumeroAnuncios.Add(objAnuncio.NumeroAnuncios);
                lstNumeroVacantes.Add(objAnuncio.TotalVacantes);                // lstNumeroVacantes.Add(objAnuncio.NumeroVacantes);
                lstNumeroPostulaciones.Add(objAnuncio.TotalPostulaciones);      // lstNumeroPostulaciones.Add(objAnuncio.NumeroPostulaciones);
            }

            var objGrafico = new
            {
                lstFechaPublicacion,
                lstNumeroAnuncios,
                lstNumeroVacantes,
                lstNumeroPostulaciones
            };

            //List<Object> lstObjects = new List<Object>();
            prmObjects = new List<Object>();
            prmObjects.Add(objGraficoAnuncios);
            prmObjects.Add(objGraficoVacantes);
            prmObjects.Add(objGraficoPostulan);
            prmObjects.Add(objGrafico);

            return lstReporteAnuncios;
        }

        public static List<entAppUsuario> pcsListarPostulaciones()
        {
            //entAppUsuario prmEntUsuario = new entAppUsuario();
            //prmEntUsuario.Flag = 10;
            List<entAppUsuario> objResult = new List<entAppUsuario>();   //daoUsuario.DtaSel(prmEntUsuario);

            return objResult;
        }

        // public static object PcsListarGraficas() //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        //public static List<Object> PcsListarGraficas() //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        //{
        //    entLabPostulacion prmEntPostulacion = new entLabPostulacion();
        //    prmEntPostulacion.Flag = 501;

        //    List<entLabPostulacion> lstPostulaciones = daoPostulacion.DtaSel(prmEntPostulacion);
                        
        //    var objGraficoAnuncios = new List<object>();
        //    var objGraficoVacantes = new List<object>();
        //    var objGraficoPostulan = new List<object>();

        //    List<String> lstFechaPublicacion = new List<String>();
        //    List<Int32> lstNumeroAnuncios = new List<Int32>();
        //    List<Int32> lstNumeroVacantes = new List<Int32>();
        //    List<Int32> lstNumeroPostulaciones = new List<Int32>();
        //    foreach (entLabPostulacion entPostulacion in lstPostulaciones)
        //    {
        //        objGraficoAnuncios.Add(new { PeriodoPublicacion = entPostulacion.FechaPublicacion, NumeroAnuncios = entPostulacion.NumeroAnuncios });
        //        objGraficoVacantes.Add(new { PeriodoPublicacion = entPostulacion.FechaPublicacion, NumeroVacantes = entPostulacion.NumeroVacantes });
        //        objGraficoPostulan.Add(new { PeriodoPublicacion = entPostulacion.FechaPublicacion, NumeroPostulaciones = entPostulacion.NumeroPostulaciones });

        //        lstFechaPublicacion.Add(entPostulacion.FechaPublicacion);
        //        lstNumeroAnuncios.Add(entPostulacion.NumeroAnuncios);
        //        lstNumeroVacantes.Add(entPostulacion.NumeroVacantes);
        //        lstNumeroPostulaciones.Add(entPostulacion.NumeroPostulaciones);
        //    }

        //    var lstDatosAnuncios = new
        //    {
        //        lstFechaPublicacion,
        //        lstNumeroAnuncios
        //    };

        //    var lstDatosVacantes = new
        //    {
        //        lstFechaPublicacion,
        //        lstNumeroVacantes
        //    };

        //    var lstDatosPostulaciones = new
        //    {
        //        lstFechaPublicacion,
        //        lstNumeroPostulaciones
        //    };

        //    var objGrafico = new
        //    {
        //        lstFechaPublicacion,
        //        lstNumeroAnuncios,
        //        lstNumeroVacantes,
        //        lstNumeroPostulaciones
        //    };

        //    List<Object> lstObjects = new List<Object>();
        //    lstObjects.Add(objGraficoAnuncios);
        //    lstObjects.Add(objGraficoVacantes);
        //    lstObjects.Add(objGraficoPostulan);
        //    lstObjects.Add(objGrafico);

        //    return lstObjects;
        //    // return lstGrafico;
        //}

    }
}
