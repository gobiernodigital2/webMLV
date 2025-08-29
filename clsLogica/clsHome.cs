using clsDatos;
using clsDatos.AppLaboral;
using clsEntidades;
using clsEntidades.AppLaboral;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace clsLogica
{
    public class clsHome
    {

        public static entAppUsuario pcsLogearUsuario(entAppUsuario prmEntUsuario)
        {
            prmEntUsuario.Flag = 100;
            prmEntUsuario.IdTipoPersona = 1;
            entAppUsuario objResult = daoUsuario.DtaSelUser(prmEntUsuario);

            return objResult;
        }

        public static entAppUsuario PcsEditarUsuario(entAppUsuario prmEntUsuario)
        {
            prmEntUsuario.Flag = 110;
            prmEntUsuario.IdTipoPersona = 1;
            entAppUsuario objResult = daoUsuario.DtaSelUser(prmEntUsuario);

            return objResult;
        }

        public static entAppUsuario PcsGrabarUsuario(entAppUsuario prmEntUsuario)
        {
            prmEntUsuario.Flag = 100;
            prmEntUsuario.IdTipoPersona = Convert.ToInt16(prmEntUsuario.NumeroRuc.Trim().Length == 0 ? 1 : 2);

            if (prmEntUsuario.IdUsuario == 0)
            {
                prmEntUsuario = daoUsuario.DtaInsSel(prmEntUsuario);
            }
            else
            {
                prmEntUsuario.IdUsuario = daoUsuario.DtaUpd(prmEntUsuario);
            }

            return prmEntUsuario;
        }

        public static List<entLabPostulacion> PcsListarPostulaciones(int prmIdUsuario) //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        {
            List<entLabPostulacion> lstPostulaciones = new List<entLabPostulacion>();
            if (prmIdUsuario > 0)
            {
                entLabPostulacion prmEntPostulacion = new entLabPostulacion();
                prmEntPostulacion.Flag = 100;   // 100;
                prmEntPostulacion.IdUsuario = prmIdUsuario;

                lstPostulaciones = daoPostulacion.DtaSel(prmEntPostulacion);
            }

            return lstPostulaciones;
        }

        public static List<entLabPostulacion> PcsListarPostulantes(int prmIdAnuncio) //, ref List<entLabCategoria> prmlstCategoria, ref List<entLabModalidad> prmlstModalidad)
        {
            List<entLabPostulacion> lstPostulaciones = new List<entLabPostulacion>();
            if (prmIdAnuncio > 0)
            {
                entLabPostulacion prmEntPostulacion = new entLabPostulacion();
                prmEntPostulacion.Flag = 200;   // 100;
                prmEntPostulacion.IdAnuncio = prmIdAnuncio;

                lstPostulaciones = daoPostulacion.DtaSel(prmEntPostulacion);
            }

            return lstPostulaciones;
        }



        public static entLabPostulacion PcsGrabarSeleccion(int prmIdAnuncio, int prmIdPostulacion)
        {
            entLabPostulacion objPostulacion = new entLabPostulacion();
            if (prmIdAnuncio > 0 && prmIdPostulacion > 0)
            {
                objPostulacion.Flag = 10;
                objPostulacion.IdPostulacion = prmIdPostulacion;
                objPostulacion.IdAnuncio = prmIdAnuncio;
                objPostulacion.FlagSeleccionado = 1;
                objPostulacion = daoPostulacion.DtaUpdSel(objPostulacion);

                Task.Run(() => ConvocarContactoSeleccionado(objPostulacion)).Wait();
            }

            return objPostulacion;
        }

        public static async Task ConvocarContactoSeleccionado(entLabPostulacion prmPostulacion)
        {
            string strSubject = "Usted esta convocado para entrevista laboral";
            string strBody = string.Empty;
            strBody += $"De: Bolsa de Empleos de la Municipalidad de la Victoria<br/>";
            strBody += $"Para: {prmPostulacion.NombresApellidos} ({prmPostulacion.Correo})<br/><br/>";
            strBody += $"Estimado postulante, Usted ha sido seleccionado para una entrevista laboral, favor de revisar el portal de empleos de la Municipalidad de la Victoria para más información.<br/>";

            clsMailService objMail = new clsMailService();
            await objMail.SendEmailAsync(prmPostulacion.NombresApellidos, prmPostulacion.Correo, strSubject, strBody);
        }



        public static entLabPostulacion PcsGrabarContratado(int prmIdAnuncio, int prmIdPostulacion)
        {
            entLabPostulacion objPostulacion = new entLabPostulacion();
            if (prmIdAnuncio > 0 && prmIdPostulacion > 0)
            {
                objPostulacion.Flag = 70;
                objPostulacion.IdPostulacion = prmIdPostulacion;
                objPostulacion.IdAnuncio = prmIdAnuncio;
                objPostulacion.FlagSeleccionado = 1;
                objPostulacion.FlagContratado = 1;
                objPostulacion = daoPostulacion.DtaUpdSel(objPostulacion);

                Task.Run(() => ConvocarContactoContratado(objPostulacion)).Wait();
            }

            return objPostulacion;
        }

        public static async Task ConvocarContactoContratado(entLabPostulacion prmPostulacion)
        {
            string strSubject = "Usted sido seleccionado para la etapa final.";
            string strBody = string.Empty;
            strBody += $"De: Bolsa de Empleos de la Municipalidad de la Victoria<br/>";
            strBody += $"Para: {prmPostulacion.NombresApellidos} ({prmPostulacion.Correo})<br/><br/>";
            strBody += $"Estimado postulante, Usted ha sido seleccionado para la etapa final del proceso de seleccion, favor de revisar sus postulaciones en el portal de empleos de la Municipalidad de la Victoria para más información.<br/>";

            clsMailService objMail = new clsMailService();
            await objMail.SendEmailAsync(prmPostulacion.NombresApellidos, prmPostulacion.Correo, strSubject, strBody);
        }



        public static entLabPostulacion PcsGrabarRechazado(int prmIdAnuncio, int prmIdPostulacion)
        {
            entLabPostulacion objPostulacion = new entLabPostulacion();
            if (prmIdAnuncio > 0 && prmIdPostulacion > 0)
            {
                objPostulacion.Flag = 60;
                objPostulacion.IdPostulacion = prmIdPostulacion;
                objPostulacion.IdAnuncio = prmIdAnuncio;
                objPostulacion.FlagSeleccionado = 1;
                objPostulacion.FlagRechazado = 1;
                objPostulacion = daoPostulacion.DtaUpdSel(objPostulacion);

                Task.Run(() => ConvocarContactoRechazado(objPostulacion)).Wait();
            }

            return objPostulacion;
        }

        public static async Task ConvocarContactoRechazado(entLabPostulacion prmPostulacion)
        {
            string strSubject = "Cierre de la etapa de seleccion.";
            string strBody = string.Empty;
            strBody += $"De: Bolsa de Empleos de la Municipalidad de la Victoria<br/>";
            strBody += $"Para: {prmPostulacion.NombresApellidos} ({prmPostulacion.Correo})<br/><br/>";
            strBody += $"Estimado postulante, Cumplimos con informar el cierre de la oferta labora, favor de revisar sus postulaciones en el portal de empleos de la Municipalidad de la Victoria para más información.<br/>";

            try
            {
                clsMailService objMail = new clsMailService();
                await objMail.SendEmailAsync(prmPostulacion.NombresApellidos, prmPostulacion.Correo, strSubject, strBody);
            }
            catch(Exception err)
            {
                string strError = err.ToString();
            }
        }



        public static List<entLabTipoCategoria> PcsListarCategoriasForHome()
        {
            entLabTipoCategoria prmEntCategoria = new entLabTipoCategoria();
            prmEntCategoria.Flag = 200;

            List<entLabTipoCategoria> lstCategorias = daoTipoCategoria.DtaSel(prmEntCategoria);

            return lstCategorias;
        }

        public static List<entLabAnuncio> PcsListarOfertasxCategoria(int prmIdCategoria)
        {
            entLabAnuncio prmEntAnuncio = new entLabAnuncio();
            prmEntAnuncio.Flag = 110;
            prmEntAnuncio.IdTipoCategoria = prmIdCategoria;

            List<entLabAnuncio> lstAnuncios = daoAnuncio.DtaSel(prmEntAnuncio);

            return lstAnuncios;
        }


        public static entAppUsuario PcsRecuperarClave(entAppUsuario prmUsuario)
        {
            if (prmUsuario.Correo.Trim().Length > 0 && prmUsuario.NumeroDocumento.Trim().Length > 0)
            {
                prmUsuario.Flag = 300;
                prmUsuario = daoUsuario.DtaSelUser(prmUsuario);
                if (prmUsuario.ResFlag == true)
                {
                    Task.Run(() => RemitirTokenRecuperacion(prmUsuario)).Wait();
                    prmUsuario.ResToken = string.Empty;
                }
            }

            return prmUsuario;
        }

        public static async Task RemitirTokenRecuperacion(entAppUsuario prmUsuario)
        {
            string strSubject = "Usted esta convocado para entrevista laboral";
            string strBody = string.Empty;
            strBody += $"De: Bolsa de Empleos de la Municipalidad de la Victoria<br/>";
            strBody += $"Para: {prmUsuario.NombresApellidos} ({prmUsuario.Correo})<br/><br/>";
            strBody += $"Estimado postulante, Usted ha solicitado la recuperacion de contraseña, a continuacion remitimos el Token para la recuperacion de la cuenta :<br/><br/>";
            strBody += $"TOKEN: {prmUsuario.ResToken}<br/><br/>";
            strBody += $"Dirijase a la pagina web de la Bolsa de Trabajo de la Municipalidad de la Victoria para culminar con la recuperacion de la cuenta<br/>";
            strBody += $"https://bolsadeempleos.munilavictoria.gob.pe/Home/Token?prmCorreo={prmUsuario.Correo}&prmDocumento={prmUsuario.NumeroDocumento}";

            clsMailService objMail = new clsMailService();
            await objMail.SendEmailAsync(prmUsuario.NombresApellidos, prmUsuario.Correo, strSubject, strBody);
        }

        public static entAppUsuario PcsValidarToken(entAppUsuario prmUsuario)
        {
            if (prmUsuario.Correo.Trim().Length > 0 && prmUsuario.NumeroDocumento.Trim().Length > 0 && prmUsuario.ResToken.Trim().Length > 0)
            {
                prmUsuario.Flag = 310;
                prmUsuario = daoUsuario.DtaSelUser(prmUsuario);
            }

            return prmUsuario;
        }

        public static entAppUsuario PcsActualizarClave(entAppUsuario prmUsuario)
        {
            if (prmUsuario.IdUsuario > 0 && prmUsuario.Correo.Trim().Length > 0 && prmUsuario.NumeroDocumento.Trim().Length > 0 && prmUsuario.Clave.Trim().Length > 0)
            {
                prmUsuario.Flag = 310;
                prmUsuario.IdUsuario = daoUsuario.DtaUpd(prmUsuario);
            }

            return prmUsuario;
        }


    }
}
