using clsEntidades;
using clsEntidades.AppLaboral;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDatos.AppLaboral
{
    public class daoAnuncio
    {

        public static List<List<Entity>> DtaSel(entLabAnuncio objEntAnuncio, List<Entity> lstEntities)
        {
            ArrayList arrEntAnuncio = objEntAnuncio.EntityArrayValues();

            List<List<Entity>> objReturn = ClsSqlServerData.DataTables("usp_labAnuncios_sel", arrEntAnuncio, lstEntities);
            return objReturn;
        }

        public static List<entLabAnuncio> DtaSel(entLabAnuncio objEntAnuncio)
        {
            List<entLabAnuncio> objReturn = new List<entLabAnuncio>();
            ArrayList arrEntAnuncio = objEntAnuncio.EntityArrayValues();

            List<entLabAnuncio> objList = ClsSqlServerData.DataTable<entLabAnuncio>("usp_labAnuncios_sel", arrEntAnuncio);
            if (objList.Count > 0)
            {
                objReturn = objList;
            }
            return objReturn;
        }

        public static String DtaIns(entLabAnuncio objEntAnuncio)
        {
            ArrayList arrEntAnuncio = objEntAnuncio.EntityArrayValues();

            string objReturn = ClsSqlServerData.DataScalarString("usp_labAnuncios_ins", arrEntAnuncio);
            return objReturn;
        }

        public static entLabAnuncio DtaInsSel(entLabAnuncio objEntAnuncio)
        {
            entLabAnuncio objReturn = new entLabAnuncio();
            ArrayList arrEntAnuncio = objEntAnuncio.EntityArrayValues();

            List<entLabAnuncio> objList = ClsSqlServerData.DataTable<entLabAnuncio>("usp_labAnuncios_ins", arrEntAnuncio);
            if (objList.Count > 0)
            {
                objReturn = objList[0];
            }
            return objReturn;
        }

        public static Int32 DtaUpd(entLabAnuncio objEntAnuncio)
        {
            ArrayList arrEntAnuncio = objEntAnuncio.EntityArrayValues();

            Int32 objReturn = ClsSqlServerData.DataScalarInt("usp_labAnuncios_upd", arrEntAnuncio);
            return objReturn;
        }

    }
}
