using clsEntidades;
using clsEntidades.AppLaboral;
using clsLogica;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace webTrabajo.Controllers
{
    public class BusinessController : Controller
    {
        #region objControlLogin() -  Memory Region
        String appKeyCode = string.Empty;
        entAppUsuario appKeyUser = new entAppUsuario();

        public void objControlLogin()
        {
            if (Request.Cookies.TryGetValue("keyCode", out string valorCookie))
            {
                appKeyCode = JsonSerializer.Deserialize<string>(valorCookie);
            }

            if (Request.Cookies.TryGetValue("keyTokken", out string valorTokken))
            {
                appKeyUser = JsonSerializer.Deserialize<entAppUsuario>(valorTokken);
            }
            ViewBag.IdTipoPersona = appKeyUser.IdTipoPersona;
            ViewBag.NumeroRuc = appKeyUser.NumeroRuc;
            ViewBag.RazonSocial = appKeyUser.RazonSocial;
            ViewBag.UserName = appKeyUser.UserName;
        }
        #endregion





        public ActionResult Registro()
        {
            objControlLogin();
            if (appKeyUser == null) return View();
            if (appKeyUser.KeyUsuario.Trim().Length > 0)
            {
                appKeyUser = clsHome.PcsEditarUsuario(appKeyUser);
            }

            return View(appKeyUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro(entAppUsuario prmFormEntity)
        {
            try
            {
                int intIdUsuario = prmFormEntity.IdUsuario;
                string strValidacion = string.Empty;

                #region validacion de campos
                #region validacion de ruc
                if (prmFormEntity.NumeroRuc.Trim().Length != 11)
                {
                    strValidacion += "* El numero de ruc no es valido.<br />";
                }
                #endregion
                #region validacion de razon social
                if (prmFormEntity.RazonSocial.Trim().Length < 5)
                {
                    strValidacion += "* La razon social no es valida.<br />";
                }
                #endregion
                #region validacion de dni
                if (prmFormEntity.NumeroDocumento.Trim().Length < 8)
                {
                    strValidacion += "* El numero de documento no es valido.<br />";
                }
                #endregion
                #region validacion de correo
                if (prmFormEntity.Correo != prmFormEntity.CorreoValidacion)
                {
                    strValidacion += "* El correo de validacion no coincide.<br />";
                }
                #endregion
                #region validacion de contraseña
                if (prmFormEntity.Clave == null)
                {
                    prmFormEntity.Clave = string.Empty;
                    prmFormEntity.ClaveValidacion = string.Empty;
                }
                else
                {
                    if (prmFormEntity.Clave != prmFormEntity.ClaveValidacion)
                    {
                        strValidacion += "* La contraseña de validacion no coincide.<br />";
                    }
                }
                //if (prmFormEntity.IdUsuario == 0 && prmFormEntity.Clave.Trim().Length == 0)
                //{
                //    strValidacion += "* Ingrese una contraseña valida.<br />";
                //}
                #endregion

                if (strValidacion.Length > 0)
                {
                    ViewBag.MsgError = strValidacion;
                    return View(prmFormEntity);
                }
                #endregion

                prmFormEntity = clsHome.PcsGrabarUsuario(prmFormEntity);
                if (intIdUsuario > 0)
                {
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    return RedirectToAction("Login", "Home");
                }
            }
            catch
            {
                return View(prmFormEntity);
            }
        }



        public ActionResult Publicaciones(int idBusiness)
        {
            objControlLogin();
            if (appKeyUser == null) return View();
            if (appKeyUser.KeyUsuario.Trim().Length > 0)
            {
                appKeyUser = clsHome.PcsEditarUsuario(appKeyUser);
            }

            //List<entLabCategoria> lstCategoria = new List<entLabCategoria>();
            //List<entLabModalidad> lstModalidad = new List<entLabModalidad>();
            List<entLabAnuncio> lstAnuncios = clsBusiness.PcsListarAnuncios(appKeyUser.IdUsuario);  //, ref lstCategoria, ref lstModalidad);

            //List<entLabAnuncio> lstAnuncios = clsBusiness.PcsListarAnuncios(appKeyUser.IdUsuario, ref lstCategoria, ref lstModalidad);
            //ViewBag.lstCategoria = new SelectList(lstCategoria, "IdCIIU", "CIIU", lstAnuncios...IdCIIU);
            //ViewBag.lstCategoria = new SelectList(lstCategoria, "IdCategoria", "Categoria");
            //ViewBag.lstModalidad = new SelectList(lstModalidad, "IdModalidad", "Modalidad");

            return View(lstAnuncios);
            //return View(appKeyUser);
            //return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Publicaciones(entAppUsuario prmFormEntity)
        {
            return View();
        }



        public ActionResult Anuncio(int idAnuncio)
        {
            objControlLogin();
            if (appKeyUser == null) return View();

            List<entLabTipoCategoria> lstCategoria = new List<entLabTipoCategoria>();
            List<entLabTipoModalidad> lstModalidad = new List<entLabTipoModalidad>();
            entLabAnuncio objAnuncio = clsBusiness.PcsListarAnuncio(appKeyUser.IdUsuario, idAnuncio, ref lstCategoria, ref lstModalidad);

            ViewBag.lstCategoria = new SelectList(lstCategoria, "IdTipoCategoria", "TipoCategoria");
            ViewBag.lstModalidad = new SelectList(lstModalidad, "IdTipoModalidad", "TipoModalidad");

            return View(objAnuncio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Anuncio(entLabAnuncio prmFormEntity)
        {
            try
            {
                objControlLogin();
                string strValidacion = string.Empty;
                prmFormEntity.IdEmpresa = appKeyUser.IdUsuario;

                #region validacion de campos
                #region validacion de nombre del anuncio
                if (prmFormEntity.Anuncio.Trim().Length <= 10)
                {
                    strValidacion += "* Falta la descripcion del Puesto.<br />";
                }
                #endregion
                #region validacion de categoria
                if (prmFormEntity.IdTipoCategoria == 0)
                {
                    strValidacion += "* Falta seleccionar una categoria de trabajo.<br />";
                }
                #endregion
                #region validacion de modalidad
                if (prmFormEntity.IdTipoModalidad == 0)
                {
                    strValidacion += "* Falta seleccionar una modalidad de trabajo.<br />";
                }
                #endregion
                #region validacion de vacantes
                if (prmFormEntity.Vacantes == 0)
                {
                    strValidacion += "* Falta ingresar la cantidad de vacantes disponibles.<br />";
                }
                #endregion
                #region validacion de descripcion
                if (string.IsNullOrEmpty(prmFormEntity.Descripcion))
                {
                    strValidacion += "* Falta ingresar la descripcion de las funciones a realizar.<br />";
                }
                #endregion
                #region validacion de condiciones
                if (string.IsNullOrEmpty(prmFormEntity.Condiciones))
                {
                    strValidacion += "* Falta ingresar los requisitos o condiciones.<br />";
                }
                #endregion

                if (strValidacion.Length > 0)
                {
                    List<entLabTipoCategoria> lstCategoria = new List<entLabTipoCategoria>();
                    List<entLabTipoModalidad> lstModalidad = new List<entLabTipoModalidad>();
                    entLabAnuncio objAnuncio = clsBusiness.PcsListarAnuncio(appKeyUser.IdUsuario, prmFormEntity.IdAnuncio, ref lstCategoria, ref lstModalidad);

                    ViewBag.lstCategoria = new SelectList(lstCategoria, "IdTipoCategoria", "TipoCategoria");
                    ViewBag.lstModalidad = new SelectList(lstModalidad, "IdTipoModalidad", "TipoModalidad");

                    ViewBag.MsgError = strValidacion;
                    return View(prmFormEntity);
                }
                #endregion

                prmFormEntity = clsBusiness.PcsGrabarAnuncio(prmFormEntity);
                if (prmFormEntity.IdAnuncio > 0)
                {
                    return RedirectToAction("Publicaciones", "Business");
                }
                else
                {
                    return View(prmFormEntity);
                }
            }
            catch
            {
                return View(prmFormEntity);
            }
        }



        public ActionResult Postulaciones(int idAnuncio, int idPostulacion, int flagProceso)
        {
            // flagProceso =  1:Seleccionado | 6:Rechazado | 7:Contratado
            objControlLogin();
            if (appKeyUser == null) return View();
            if (appKeyUser.KeyUsuario.Trim().Length > 0)
            {
                appKeyUser = clsHome.PcsEditarUsuario(appKeyUser);
            }

            if (idPostulacion > 0)
            {
                switch (flagProceso)
                {
                    case 1: clsHome.PcsGrabarSeleccion(idAnuncio, idPostulacion); break;
                    case 6: clsHome.PcsGrabarRechazado(idAnuncio, idPostulacion); break;
                    case 7: clsHome.PcsGrabarContratado(idAnuncio, idPostulacion); break;
                }                
            }

            List<entLabPostulacion> lstPostulacion = clsHome.PcsListarPostulantes(idAnuncio);

            return View(lstPostulacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postulaciones(List<entLabPostulacion> prmFormEntity)
        {
            return View();
        }




    }
}
