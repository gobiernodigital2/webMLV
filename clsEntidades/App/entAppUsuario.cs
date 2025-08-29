using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net.NetworkInformation;

namespace clsEntidades
{
    [Serializable]
    public class entAppUsuario : Entity
    {

        public entAppUsuario()
        {
            Flag = 0;
            IdUsuario = 0;
            KeyUsuario = "";
            IdTipoPersona = 0;
            NumeroRuc = "";
            RazonSocial = "";
            Direccion = "";
            Descripcion = "";
            NumeroDocumento = "";
            ApellidoPaterno = "";
            ApellidoMaterno = "";
            Nombres = "";
            Celular = "";
            FechaNacimiento = DateTime.Now;
            Correo = "";
            Clave = "";
            CorreoValidacion = "";
            ClaveValidacion = "";
            ResToken = "";
        }

        public entAppUsuario(int prmIdUsuario, short prmIdTipoPersona, string prmNumeroRuc, string prmRazonSocial, string prmDireccion = "", string prmDescripcion = "", string prmNumeroDocumento = "",
                             string prmApellidoPaterno = "", string prmApellidoMaterno = "", string prmNombres = "", string prmCelular = "", string prmFechaNacimiento = "", string prmCorreo = "",
                             string prmClave = "", string prmToken = "")
        {
            IdUsuario = prmIdUsuario;
            IdTipoPersona = prmIdTipoPersona;
            NumeroRuc = prmNumeroRuc;
            RazonSocial = prmRazonSocial;
            Direccion = prmDireccion;
            Descripcion = prmDescripcion;
            NumeroDocumento = prmNumeroDocumento;
            ApellidoPaterno = prmApellidoPaterno;
            ApellidoMaterno = prmApellidoMaterno;
            Nombres = prmNombres;
            Celular = prmCelular;
            FechaNacimiento = Convert.ToDateTime(prmFechaNacimiento);
            Correo = prmCorreo;
            Clave = prmClave;
            ResToken = prmToken;
        }

        public ArrayList EntityArrayValues()
        {
            ArrayList newArrayValues = new ArrayList();
            try
            {
                ClsParameters ClsParameters = new ClsParameters();
                newArrayValues.Add(ClsParameters.clsParamArray("@argFlag", SqlDbType.Int, 4, ParameterDirection.Input, Flag.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdUsuario", SqlDbType.Int, 4, ParameterDirection.Input, IdUsuario.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argKeyUsuario", SqlDbType.VarChar, 50, ParameterDirection.Input, KeyUsuario.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argIdTipoPersona", SqlDbType.SmallInt, 2, ParameterDirection.Input, IdTipoPersona.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argNumeroRuc", SqlDbType.VarChar, 15, ParameterDirection.Input, NumeroRuc.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argRazonSocial", SqlDbType.VarChar, 100, ParameterDirection.Input, RazonSocial.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argDireccion", SqlDbType.VarChar, 100, ParameterDirection.Input, Direccion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argDescripcion", SqlDbType.VarChar, 500, ParameterDirection.Input, Descripcion.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argNumeroDocumento", SqlDbType.VarChar, 15, ParameterDirection.Input, NumeroDocumento.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argApellidoPaterno", SqlDbType.VarChar, 50, ParameterDirection.Input, ApellidoPaterno.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argApellidoMaterno", SqlDbType.VarChar, 50, ParameterDirection.Input, ApellidoMaterno.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argNombres", SqlDbType.VarChar, 50, ParameterDirection.Input, Nombres.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argCelular", SqlDbType.VarChar, 25, ParameterDirection.Input, Celular.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argFechaNacimiento", SqlDbType.VarChar, 25, ParameterDirection.Input, FechaNacimiento.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argCorreo", SqlDbType.VarChar, 50, ParameterDirection.Input, Correo.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argClave", SqlDbType.VarChar, 50, ParameterDirection.Input, Clave.ToString()));
                newArrayValues.Add(ClsParameters.clsParamArray("@argResToken", SqlDbType.VarChar, 50, ParameterDirection.Input, ResToken.ToString()));
            }
            catch (Exception ex)
            {
                String errMessage = ex.Message;
            }
            return newArrayValues;
        }

        public int Flag { get; set; }
        public int IdUsuario { get; set; }
        public string KeyUsuario { get; set; }
        public short IdTipoPersona { get; set; }

        [Display(Name = "Numero de RUC")]
        public string NumeroRuc { get; set; }

        [Display(Name = "Razon Social")]
        public string RazonSocial { get; set; }

        [Display(Name = "Direccion de las oficinas")]
        public string Direccion { get; set; }

        [Display(Name = "Descripcion del rubro de la empresa")]
        public string Descripcion { get; set; }

        [Display(Name = "Numero de Documento")]
        [Required(ErrorMessage = "El numero de documento es obligatorio")]
        public string NumeroDocumento { get; set; }

        [Display(Name = "Apellido Paterno")]
        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        public string ApellidoPaterno { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")]
        [Display(Name = "Apellido Materno")]
        public string ApellidoMaterno { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombres")]
        public string Nombres { get; set; }

        [Display(Name = "Celular")]
        public string Celular { get; set; }

        [Display(Name = "Fecha Nacimiento")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Correo electronico")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "El correo electronico es obligatorio")]
        public string Correo { get; set; }

        [Display(Name = "Contraseña")]
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Clave { get; set; }

        public bool ResFlag { get; set; }

        public string ResToken { get; set; }

        public string ResDateTime { get; set; }



        [Display(Name = "Tipo de Persona")]
        public string TipoPersona { get; set; }

        public string NombresApellidos { get { return string.Format("{0} {1} {2}", Nombres, ApellidoPaterno, ApellidoMaterno); } }

        [Display(Name = "Repite correo electronico")]
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "El correo electronico de validacion es obligatorio")]
        public string CorreoValidacion { get; set; }

        [Display(Name = "Repite contraseña")]
        [Required(ErrorMessage = "El contraseña de validacion es obligatorio")]
        public string ClaveValidacion { get; set; }



        public string UserName { get { return string.Format("{0} {1}", Nombres, ApellidoPaterno); } }

    }
}