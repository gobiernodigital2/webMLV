using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidades.AppLaboral
{
    [Serializable]
    public class entLabTipoModalidad : Entity
    {
        public entLabTipoModalidad() 
        { 
            Flag = 0;
            IdTipoModalidad = 0;
            TipoModalidad = "";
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
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdTipoModalidad", SqlDbType.Int, 4, ParameterDirection.Input, IdTipoModalidad.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argTipoModalidad", SqlDbType.VarChar, 50, ParameterDirection.Input, TipoModalidad.ToString()));
            }
            catch (Exception ex)
            {
                String errMessage = ex.Message;
            }
            return newArrayValues;
        }

        public int Flag { get; set; }
        public int IdTipoModalidad { get; set; }
        public string TipoModalidad { get; set; }
        public int Orden { get; set; }
        public short AppStatus { get; set; }

    }
}
