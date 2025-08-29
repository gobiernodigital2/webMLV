using clsDatos;
using clsDatos.AppLaboral;
using clsEntidades;
using clsEntidades.AppLaboral;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsLogica
{
    public class clsBusiness
    {

        public static List<entLabAnuncio> PcsListarAnuncios(int prmIdEmpresa) //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        {
            List<entLabAnuncio> lstAnuncios = new List<entLabAnuncio>();
            if (prmIdEmpresa > 0)
            {
                entLabAnuncio prmEntAnuncio = new entLabAnuncio();
                prmEntAnuncio.Flag = 100;   // 100;
                prmEntAnuncio.IdEmpresa = prmIdEmpresa;

                lstAnuncios = daoAnuncio.DtaSel(prmEntAnuncio);
            }

            return lstAnuncios;
        }

        public static entLabAnuncio PcsListarAnuncio(int prmIdEmpresa, int prmIdAnuncio, ref List<entLabTipoCategoria> prmlstCategoria, ref List<entLabTipoModalidad> prmlstModalidad)
        {
            List<Entity> lstEntities = new List<Entity>();
            lstEntities.Add(new entLabTipoCategoria());
            lstEntities.Add(new entLabTipoModalidad());
            lstEntities.Add(new entLabAnuncio());

            entLabAnuncio objAnuncio = new entLabAnuncio();
            if (prmIdEmpresa > 0)
            {
                entLabAnuncio prmEntAnuncio = new entLabAnuncio();
                prmEntAnuncio.Flag = 101;   // 100;
                prmEntAnuncio.IdEmpresa = prmIdEmpresa;
                prmEntAnuncio.IdAnuncio = prmIdAnuncio;
                List<List<Entity>> lstTablas = daoAnuncio.DtaSel(prmEntAnuncio, lstEntities);

                #region cargar Categorias
                prmlstCategoria = new List<entLabTipoCategoria>();
                foreach (entLabTipoCategoria entEntity in lstTablas[0])
                {
                    entLabTipoCategoria entEquivalencia = new entLabTipoCategoria();
                    entEquivalencia.CopyToMe(entEntity);
                    prmlstCategoria.Add(entEquivalencia);
                }
                #endregion
                #region cargar Modalidades
                prmlstModalidad = new List<entLabTipoModalidad>();
                foreach (entLabTipoModalidad entEntity in lstTablas[1])
                {
                    entLabTipoModalidad entEquivalencia = new entLabTipoModalidad();
                    entEquivalencia.CopyToMe(entEntity);
                    prmlstModalidad.Add(entEquivalencia);
                }
                #endregion
                
                if (lstTablas[2].Count > 0)
                {
                    objAnuncio.CopyToMe((entLabAnuncio)lstTablas[2][0]);
                }                
            }

            return objAnuncio;
        }

        public static entLabAnuncio PcsListarAnuncio(int prmIdAnuncio, int prmIdUsuario)
        {
            entLabAnuncio objAnuncio = new entLabAnuncio();
            if (prmIdAnuncio > 0)
            {
                entLabAnuncio prmEntAnuncio = new entLabAnuncio();
                prmEntAnuncio.Flag = 111;
                prmEntAnuncio.IdAnuncio = prmIdAnuncio;
                prmEntAnuncio.IdEmpresa = prmIdUsuario;

                List<entLabAnuncio> lstAnuncios = daoAnuncio.DtaSel(prmEntAnuncio);
                if (lstAnuncios.Count > 0)
                {
                    objAnuncio = lstAnuncios[0];
                }
            }

            return objAnuncio;
        }

        public static entLabAnuncio PcsAnularPostulacion(int prmIdAnuncio, int prmIdUsuario)
        {
            entLabAnuncio objAnuncio = new entLabAnuncio();
            if (prmIdAnuncio > 0)
            {
                entLabAnuncio prmEntAnuncio = new entLabAnuncio();
                prmEntAnuncio.Flag = 116;
                prmEntAnuncio.IdAnuncio = prmIdAnuncio;
                prmEntAnuncio.IdEmpresa = prmIdUsuario;

                List<entLabAnuncio> lstAnuncios = daoAnuncio.DtaSel(prmEntAnuncio);
                if (lstAnuncios.Count > 0)
                {
                    objAnuncio = lstAnuncios[0];
                }
            }

            return objAnuncio;
        }

        public static entLabAnuncio PcsGrabarAnuncio(entLabAnuncio prmEntAnuncio)
        {
            prmEntAnuncio.Flag = 100;

            if (prmEntAnuncio.IdAnuncio == 0)
            {
                prmEntAnuncio = daoAnuncio.DtaInsSel(prmEntAnuncio);
            }
            else
            {
                prmEntAnuncio.IdAnuncio = daoAnuncio.DtaUpd(prmEntAnuncio);
            }

            return prmEntAnuncio;
        }


        public static entLabPostulacion PcsGrabarPostulacion(entLabPostulacion prmEntPostulacion)
        {
            prmEntPostulacion.Flag = 100;

            if (prmEntPostulacion.IdAnuncio >  0 && prmEntPostulacion.IdUsuario > 0)
            {
                prmEntPostulacion = daoPostulacion.DtaInsSel(prmEntPostulacion);
            }

            return prmEntPostulacion;
        }

    }
}
