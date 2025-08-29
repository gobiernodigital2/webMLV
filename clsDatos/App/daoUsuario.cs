using System.Collections;
using clsEntidades;

namespace clsDatos
{
    public class daoUsuario
    {

        //public static List<List<enti>> DtaSel(EntAlmArticulo objEntAlmArticulos, List<Entity> lstEntities)
        //{
        //    ArrayList arrEntAlmArticulos = objEntAlmArticulos.EntityArrayValues();

        //    List<List<Entity>> objReturn = ClsSqlServerData.DataTables("usp_AlmArticulo_sel", arrEntAlmArticulos, lstEntities);
        //    return objReturn;
        //}

        //public static List<EntAlmArticulo> DtaSel(EntAlmArticulo objEntAlmArticulos)
        //{
        //    ArrayList arrEntAlmArticulos = objEntAlmArticulos.EntityArrayValues();

        //    List<EntAlmArticulo> objReturn = ClsSqlServerData.DataTable<EntAlmArticulo>("usp_AlmArticulo_sel", arrEntAlmArticulos);
        //    return objReturn;
        //}

        public static List<entAppUsuario> DtaSel(entAppUsuario objEntUsuario)
        {
            entAppUsuario objReturn = new entAppUsuario();
            ArrayList arrEntUsuario = objEntUsuario.EntityArrayValues();

            List<entAppUsuario> objList = ClsSqlServerData.DataTable<entAppUsuario>("usp_appUsuarios_sel", arrEntUsuario);
            return objList;
        }

        public static entAppUsuario DtaSelUser(entAppUsuario objEntUsuario)
        {
            entAppUsuario objReturn = new entAppUsuario();
            ArrayList arrEntUsuario = objEntUsuario.EntityArrayValues();

            List<entAppUsuario> objList = ClsSqlServerData.DataTable<entAppUsuario>("usp_appUsuarios_sel", arrEntUsuario);
            if (objList.Count > 0)
            {
                objReturn = objList[0];
            }
            return objReturn;
        }

        public static String DtaIns(entAppUsuario objEntUsuario)
        {
            ArrayList arrEntUsuario = objEntUsuario.EntityArrayValues();
            
            string objReturn = ClsSqlServerData.DataScalarString("usp_appUsuarios_ins", arrEntUsuario);
            return objReturn;
        }

        public static entAppUsuario DtaInsSel(entAppUsuario objEntUsuario)
        {
            entAppUsuario objReturn = new entAppUsuario();
            ArrayList arrEntUsuario = objEntUsuario.EntityArrayValues();

            List<entAppUsuario> objList = ClsSqlServerData.DataTable<entAppUsuario>("usp_appUsuarios_ins", arrEntUsuario);
            if (objList.Count > 0)
            {
                objReturn = objList[0];
            }
            return objReturn;
        }

        public static Int32 DtaUpd(entAppUsuario objEntUsuario)
        {
            ArrayList arrEntUsuario = objEntUsuario.EntityArrayValues();

            Int32 objReturn = ClsSqlServerData.DataScalarInt("usp_appUsuarios_upd", arrEntUsuario);
            return objReturn;
        }

        //public static Boolean DtaDel(EntAlmArticulo objEntAlmArticulos)
        //{
        //    ArrayList arrEntAlmArticulos = objEntAlmArticulos.EntityArrayValues();

        //    Boolean objReturn = ClsSqlServerData.DataCommand("usp_AlmArticulo_del", arrEntAlmArticulos);
        //    return objReturn;
        //}

    }
}
