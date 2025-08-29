using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace clsEntidades.AppLaboral
{
    [Serializable]
    public class entLabAnuncio : Entity
    {

        public entLabAnuncio()
        {
            IdAnuncio = 0;
            Anuncio = "";
            FechaPublicacion = "";
            IdTipoCategoria = 0;
            IdTipoModalidad = 0;
            Vacantes = 0;
            Sueldo = 0;
            Descripcion = "";
            Condiciones = "";
            FechaVencimiento = DateTime.Now;
            FlagEstado = 0;
            FechaCierre = "";
            AudStatus = 0;
            
            TipoCategoria = "";
            TipoModalidad = "";
        }

        public ArrayList EntityArrayValues()
        {
            ArrayList newArrayValues = new ArrayList();
            try
            {
                ClsParameters ClsParameters = new ClsParameters();
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlag", SqlDbType.Int, 4, ParameterDirection.Input, Flag.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdEmpresa", SqlDbType.Int, 4, ParameterDirection.Input, IdEmpresa.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdAnuncio", SqlDbType.Int, 4, ParameterDirection.Input, IdAnuncio.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argAnuncio", SqlDbType.VarChar, 100, ParameterDirection.Input, Anuncio.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFechaPublicacion", SqlDbType.VarChar, 25, ParameterDirection.Input, FechaPublicacion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdTipoCategoria", SqlDbType.Int, 4, ParameterDirection.Input, IdTipoCategoria.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdTipoModalidad", SqlDbType.Int, 4, ParameterDirection.Input, IdTipoModalidad.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argVacantes", SqlDbType.SmallInt, 2, ParameterDirection.Input, Vacantes.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argSueldo", SqlDbType.Decimal, 9, ParameterDirection.Input, Sueldo.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argDescripcion", SqlDbType.VarChar, -1, ParameterDirection.Input, Descripcion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argCondiciones", SqlDbType.VarChar, -1, ParameterDirection.Input, Condiciones.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFechaVencimiento", SqlDbType.VarChar, 25, ParameterDirection.Input, FechaVencimiento.ToString("yyyyMMdd")));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlagEstado", SqlDbType.SmallInt, 1, ParameterDirection.Input, FlagEstado.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFechaCierre", SqlDbType.VarChar, 25, ParameterDirection.Input, FechaCierre.ToString()));
            }
            catch (Exception ex)
            {
                String errMessage = ex.Message;
            }
            return newArrayValues;
        }

        public int Flag { get; set; }
        public int IdEmpresa { get; set; }
        public int IdAnuncio { get; set; }

        [Display(Name = "Puesto")]
        public string Anuncio { get; set; }

        [Display(Name = "FechaPublicacion")]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public string FechaPublicacion { get; set; }

        [Display(Name = "Categoria")]
        public int IdTipoCategoria { get; set; }

        [Display(Name = "Modalidad")]
        public int IdTipoModalidad { get; set; }

        [Display(Name = "Vacantes")]
        public short Vacantes { get; set; }

        [Display(Name = "Sueldo")]
        public double Sueldo { get; set; }

        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [Display(Name = "Condiciones")]
        public string Condiciones { get; set; }

        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "FechaLimite")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaVencimiento { get; set; }

        public short FlagEstado { get; set; }

        public string FechaCierre { get; set; }

        public short AudStatus { get; set; }



        [Display(Name = "Empresa")]
        public string Empresa { get; set; }

        [Display(Name = "Categoria")]
        public string TipoCategoria { get; set; }

        [Display(Name = "Modalidad")]
        public string TipoModalidad { get; set; }

        public int IdPostulacion { get; set; }

        public int NumeroAnuncios { get; set; }

        public int NumeroVacantes { get; set; }

        public int NumeroPostulaciones { get; set; }

        public int NumeroContratados { get; set; }

        public int TotalAnuncios { get; set; }

        public int TotalVacantes { get; set; }

        public int TotalPostulaciones { get; set; }

        public int TotalContratados { get; set; }

        //public string ErrorMessage { get; set; }

        [Display(Name = "Fecha Desde")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaPublicacionDesde { get; set; }

        [Display(Name = "Hasta")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaPublicacionHasta { get; set; }

        public List<entLabAnuncio> lstAnuncios { get; set; }

    }
}