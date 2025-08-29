using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidades.AppLaboral
{
    [Serializable]
    public class entLabPostulacion : Entity
    {
        public entLabPostulacion()
        {
            Flag = 0;
            IdPostulacion = 0;
            IdAnuncio = 0;
            IdUsuario = 0;
            FechaPostulacion = "";
            FlagSeleccionado = 0;
            FlagContratado = 0;
            FlagRechazado = 0;
            TextoRechazo = "";
            AppStatus = 1;
        }

        public ArrayList EntityArrayValues()
        {
            ArrayList newArrayValues = new ArrayList();
            try
            {
                ClsParameters ClsParameters = new ClsParameters();
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlag", SqlDbType.Int, 4, ParameterDirection.Input, Flag.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdPostulacion", SqlDbType.Int, 4, ParameterDirection.Input, IdPostulacion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdAnuncio", SqlDbType.Int, 4, ParameterDirection.Input, IdAnuncio.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdUsuario", SqlDbType.Int, 4, ParameterDirection.Input, IdUsuario.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFechaPostulacion", SqlDbType.VarChar, 25, ParameterDirection.Input, FechaPostulacion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlagSeleccionado", SqlDbType.TinyInt, 1, ParameterDirection.Input, FlagSeleccionado.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlagContratado", SqlDbType.TinyInt, 1, ParameterDirection.Input, FlagContratado.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlagRechazado", SqlDbType.TinyInt, 1, ParameterDirection.Input, FlagRechazado.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argTextoRechazo", SqlDbType.VarChar, -1, ParameterDirection.Input, TextoRechazo.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argAppStatus", SqlDbType.TinyInt, 1, ParameterDirection.Input, AppStatus.ToString()));
            }
            catch (Exception ex)
            {
                String errMessage = ex.Message;
            }
            return newArrayValues;
        }

        public int Flag { get; set; }
        public int IdPostulacion { get; set; }
        public int IdAnuncio { get; set; }
        public int IdUsuario { get; set; }
        public string FechaPostulacion { get; set; }
        public short FlagSeleccionado { get; set; }
        public short FlagContratado { get; set; }
        public short FlagRechazado { get; set; }
        public string TextoRechazo { get; set; }
        public short AppStatus { get; set; }

        //        A.IdEmpresa, A.Anuncio, A.IdTipoCategoria, A.IdTipoModalidad, A.Vacantes, A.Sueldo, A.FechaVencimiento, A.FlagEstado, A.FechaCierre

        public int IdEmpresa { get; set; }
        public string Empresa { get; set; }
        public string Anuncio { get; set; }
        public int IdTipoCategoria { get; set; }
        public string TipoCategoria { get; set; }
        public short IdTipoModalidad { get; set; }
        public string TipoModalidad { get; set; }
        public short Vacantes { get; set; }
        public double Sueldo { get; set; }
        public string FechaVencimiento { get; set; }
        public short FlagEstado { get; set; }
        public string FechaCierre { get; set; }
        public string FechaPublicacion { get; set; }
        //public int NumeroAnuncios { get; set; }
        //public int NumeroVacantes { get; set; }
        //public int NumeroPostulaciones { get; set; }

        public string NumeroDocumento { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Nombres { get; set; }
        public string Celular { get; set; }
        public string FechaNacimiento { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
        public string TipoPersona { get; set; }
        public string NombresApellidos { get { return string.Format("{0} {1} {2}", Nombres, ApellidoPaterno, ApellidoMaterno); } }

        public bool BoolSeleccionado { get { return FlagSeleccionado == 1 ? true : false; } }
        public bool BoolContratado { get { return FlagContratado == 1 ? true : false; } }
        public bool BoolRechazado { get { return FlagRechazado == 1 ? true : false; } }

    }
}