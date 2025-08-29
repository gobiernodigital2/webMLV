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
    public class daoTipoCategoria
    {

        public static List<List<Entity>> DtaSel(entLabTipoCategoria objEntCategoria, List<Entity> lstEntities)
        {
            ArrayList arrEntCategoria = objEntCategoria.EntityArrayValues();

            List<List<Entity>> objReturn = ClsSqlServerData.DataTables("usp_labTipoCategorias_sel", arrEntCategoria, lstEntities);
            return objReturn;
        }

        public static List<entLabTipoCategoria> DtaSel(entLabTipoCategoria objEntCategoria)
        {
            ArrayList arrEntCategoria = objEntCategoria.EntityArrayValues();

            List<entLabTipoCategoria> objReturn = ClsSqlServerData.DataTable<entLabTipoCategoria>("usp_labTipoCategorias_sel", arrEntCategoria);

            return objReturn;
        }

    }
}
