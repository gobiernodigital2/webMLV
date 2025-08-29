using clsEntidades.AppLaboral;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsDatos.AppLaboral
{
    public class daoPostulacion
    {

        public static List<entLabPostulacion> DtaSel(entLabPostulacion objEntPostulacion)
        {
            ArrayList arrEntPostulacion = objEntPostulacion.EntityArrayValues();

            List<entLabPostulacion> objReturn = ClsSqlServerData.DataTable<entLabPostulacion>("usp_labPostulacion_sel", arrEntPostulacion);

            return objReturn;
        }

        public static Int32 DtaIns(entLabPostulacion objEntPostulacion)
        {
            ArrayList arrEntPostulacion = objEntPostulacion.EntityArrayValues();

            Int32 objReturn = ClsSqlServerData.DataScalarInt("usp_labPostulacion_ins", arrEntPostulacion);
            return objReturn;
        }

        public static entLabPostulacion DtaInsSel(entLabPostulacion objEntPostulacion)
        {
            entLabPostulacion objReturn = new entLabPostulacion();
            ArrayList arrEntPostulacion = objEntPostulacion.EntityArrayValues();

            List<entLabPostulacion> objList = ClsSqlServerData.DataTable<entLabPostulacion>("usp_labPostulacion_ins", arrEntPostulacion);
            if (objList.Count > 0)
            {
                objReturn = objList[0];
            }
            return objReturn;
        }

        public static Int32 DtaUpd(entLabPostulacion objEntPostulacion)
        {
            ArrayList arrEntPostulacion = objEntPostulacion.EntityArrayValues();

            Int32 objReturn = ClsSqlServerData.DataScalarInt("usp_labPostulacion_upd", arrEntPostulacion);
            return objReturn;
        }

        public static entLabPostulacion DtaUpdSel(entLabPostulacion objEntPostulacion)
        {
            entLabPostulacion objReturn = new entLabPostulacion();
            ArrayList arrEntPostulacion = objEntPostulacion.EntityArrayValues();

            List<entLabPostulacion> objList = ClsSqlServerData.DataTable<entLabPostulacion>("usp_labPostulacion_upd", arrEntPostulacion);
            if (objList.Count > 0)
            {
                objReturn = objList[0];
            }
            return objReturn;
        }



    }
}
