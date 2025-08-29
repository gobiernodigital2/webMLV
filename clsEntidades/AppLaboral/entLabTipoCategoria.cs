using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidades.AppLaboral
{
    [Serializable]
    public class entLabTipoCategoria : Entity
    {

        public entLabTipoCategoria()
        {
            Flag = 0;
            IdTipoCategoria = 0;
            TipoCategoria = "";
            Enunciado = "";
            LogoIcono = "";
            Orden = 0;
            AppStatus = 1;
        }

        public ArrayList EntityArrayValues()
        {
            ArrayList newArrayValues = new ArrayList();
            try
            {
                ClsParameters ClsParameters = new ClsParameters();
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlag", SqlDbType.Int, 4, ParameterDirection.Input, Flag.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdTipoCategoria", SqlDbType.Int, 4, ParameterDirection.Input, IdTipoCategoria.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argTipoCategoria", SqlDbType.VarChar, 50, ParameterDirection.Input, TipoCategoria.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argEnunciado", SqlDbType.VarChar, 50, ParameterDirection.Input, Enunciado.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argLogoIcono", SqlDbType.VarChar, 25, ParameterDirection.Input, LogoIcono.ToString()));
            }
            catch (Exception ex)
            {
                String errMessage = ex.Message;
            }
            return newArrayValues;
        }

        public int Flag { get; set; }
        public int IdTipoCategoria { get; set; }
        public string TipoCategoria { get; set; }
        public string Enunciado { get; set; }
        public string LogoIcono { get; set; }
        public int Orden { get; set; }
        public short AppStatus { get; set; }


        public int CantidadAnuncios { get; set; }
    }
}
