using clsEntidades;
using clsEntidades.AppLaboral;
using clsLogica;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;
//using System.Diagnostics;
//using webTrabajo.Models;

namespace webTrabajo.Controllers
{
    public class HomeController : Controller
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

        public IActionResult Index()
        {
            objControlLogin();

            List<entLabTipoCategoria> lstCategorias = clsHome.PcsListarCategoriasForHome();

            return View(lstCategorias);
        }



        public IActionResult Recuperacion()
        {
            objControlLogin();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Recuperacion(entAppUsuario prmFormEntity)
        {
            objControlLogin();

            if (!string.IsNullOrEmpty(prmFormEntity.Correo) && !string.IsNullOrEmpty(prmFormEntity.NumeroDocumento))
            {
                entAppUsuario objUsuario = clsHome.PcsRecuperarClave(prmFormEntity);
                if (objUsuario.ResFlag)
                {
                    return RedirectToAction("Token", "Home", new { prmCorreo = objUsuario.Correo, prmDocumento = objUsuario.NumeroDocumento });
                }
            }
            ViewBag.MsgError = "Los datos del usuario no estan registrados";
            return View();
        }



        public IActionResult Token(String prmCorreo, String prmDocumento)
        {
            objControlLogin();

            entAppUsuario objUsuario = new entAppUsuario();
            objUsuario.Correo = prmCorreo;
            objUsuario.NumeroDocumento = prmDocumento;
            return View(objUsuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Token(entAppUsuario prmFormEntity)
        {
            objControlLogin();

            if (!string.IsNullOrEmpty(prmFormEntity.Correo) && !string.IsNullOrEmpty(prmFormEntity.NumeroDocumento) && !string.IsNullOrEmpty(prmFormEntity.ResToken))
            {
                prmFormEntity = clsHome.PcsValidarToken(prmFormEntity);
                if (prmFormEntity.IdUsuario > 0)
                {
                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTimeOffset.Now.AddMinutes(40),    // La cookie expira en 7 días
                        IsEssential = true,                             // Considera esta cookie esencial (ej. para GDPR)
                        HttpOnly = true,                                // No accesible por JavaScript del lado del cliente
                        Secure = true,                                  // Solo se envía sobre HTTPS
                        SameSite = SameSiteMode.Strict                  // Protección CSRF
                    };

                    Response.Cookies.Append("keyUser", JsonSerializer.Serialize(prmFormEntity.IdUsuario), cookieOptions);
                    Response.Cookies.Append("keyCode", JsonSerializer.Serialize(prmFormEntity.KeyUsuario), cookieOptions);
                    Response.Cookies.Append("keyTokken", JsonSerializer.Serialize(prmFormEntity), cookieOptions);
                    return RedirectToAction("Clave", "Home");
                }
            }
            ViewBag.MsgError = "Los datos ingresados no son validos, ingrese los datos correctos o solicite un nuevo Token.";
            return View();
        }



        public IActionResult Clave()
        {
            objControlLogin();
            return View(appKeyUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clave(entAppUsuario prmFormEntity)
        {
            objControlLogin();

            if (prmFormEntity.IdUsuario > 0 && !string.IsNullOrEmpty(prmFormEntity.Clave) && !string.IsNullOrEmpty(prmFormEntity.ClaveValidacion))
            {
                if (prmFormEntity.Clave != prmFormEntity.ClaveValidacion)
                {
                    ViewBag.MsgError = "Los datos ingresados no son validos, la contraseña no es igual a la validacion.";
                    return View(prmFormEntity);
                }
                else
                {
                    entAppUsuario objUsuario = clsHome.PcsActualizarClave(prmFormEntity);
                    if (objUsuario.IdUsuario > 0)
                    {
                        return RedirectToAction("Login", "Home");
                    }
                    else
                    {
                        ViewBag.MsgError = "No se pudo actualizar la contraseña de seguridad, porfavor intente nuevamente.";
                        return View(prmFormEntity);
                    }
                }
            }
            ViewBag.MsgError = "Los datos ingresados no son validos, ingrese la contraseña correctamente.";
            return View(prmFormEntity);
        }



        public ActionResult Login()
        {
            Response.Cookies.Delete("keyUser");
            Response.Cookies.Delete("keyCode");
            Response.Cookies.Delete("keyTokken");
            ViewBag.RazonSocial = string.Empty;
            ViewBag.UserName = string.Empty;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(entAppUsuario prmFormEntity)
        {
            try
            {
                if (prmFormEntity == null) return View();

                prmFormEntity = clsHome.pcsLogearUsuario(prmFormEntity);

                if (prmFormEntity.IdUsuario == 0)
                {
                    ViewBag.MsgError = "Las credenciales ingresadas no son validas";
                    return View();
                }
                else
                {
                    var cookieOptions = new CookieOptions
                    {
                        Expires = DateTimeOffset.Now.AddMinutes(40),    // La cookie expira en 7 días
                        IsEssential = true,                             // Considera esta cookie esencial (ej. para GDPR)
                        HttpOnly = true,                                // No accesible por JavaScript del lado del cliente
                        Secure = true,                                  // Solo se envía sobre HTTPS
                        SameSite = SameSiteMode.Strict                  // Protección CSRF
                    };

                    Response.Cookies.Append("keyUser", JsonSerializer.Serialize(prmFormEntity.IdUsuario), cookieOptions);
                    Response.Cookies.Append("keyCode", JsonSerializer.Serialize(prmFormEntity.KeyUsuario), cookieOptions);
                    Response.Cookies.Append("keyTokken", JsonSerializer.Serialize(prmFormEntity), cookieOptions);
                    ViewBag.RazonSocial = prmFormEntity.RazonSocial;
                    ViewBag.UserName = prmFormEntity.UserName;

                    switch (prmFormEntity.IdTipoPersona)
                    {
                        case 1: return RedirectToAction("Index", "Home"); break;
                        case 2: return RedirectToAction("Publicaciones", "Business"); break;
                        case 9: return RedirectToAction("Index", "Admin"); break;
                        default: ViewBag.MsgError = "Error en la cuenta"; return View(); break;
                    }

                    //if (prmFormEntity.RazonSocial.Trim().Length > 0)
                    //{
                    //    return RedirectToAction("Empresa", "Business");
                    //}
                    //else
                    //{
                    //    return RedirectToAction("Index", "Home");
                    //}
                }
            }
            catch
            {
                return View();
            }
        }



        [HttpPost]
        public ActionResult SubirArchivo(Int32 prmIdUsuario,  IFormFile prmFile)
        {
            if (prmFile != null && prmFile.Length > 0)
            {
                try
                {
                    var objFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cvs");
                    if (!Directory.Exists(objFolder))
                    {
                        Directory.CreateDirectory(objFolder);
                    }

                    //var filePath = Path.Combine(objFolder, prmFile.FileName);
                    var filePath = Path.Combine(objFolder, string.Format("CV0{0}{1}", prmIdUsuario, prmFile.FileName.Split(".").LastOrDefault()));
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        prmFile.CopyTo(stream);
                    }

                    return Content("Archivo cargado con éxito.");
                }
                catch (Exception ex)
                {
                    return Content("ERROR: " + ex.Message);
                }
            }

            return Content("No se ha seleccionado ningún archivo.");
        }

        public ActionResult Registro()
        {
            objControlLogin();
            //if (prmFormEntity.IdUsuario > 0 && prmFormEntity.KeyUsuario.Trim().Length > 0)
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
                if (prmFormEntity.IdUsuario == 0 && prmFormEntity.Clave.Trim().Length == 0)
                {
                    strValidacion += "* Ingrese una contraseña valida.<br />";
                }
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



        public ActionResult Postulaciones(int idBusiness)
        {
            objControlLogin();
            if (appKeyUser == null) return RedirectToAction("Login", "Home");
            if (appKeyUser.IdUsuario == 0) return RedirectToAction("Login", "Home");
            if (appKeyUser.KeyUsuario.Trim().Length > 0)
            {
                appKeyUser = clsHome.PcsEditarUsuario(appKeyUser);
            }

            List<entLabPostulacion> lstPostulacion = clsHome.PcsListarPostulaciones(appKeyUser.IdUsuario);  //, ref lstCategoria, ref lstModalidad);

            //List<entLabAnuncio> lstAnuncios = clsBusiness.PcsListarAnuncios(appKeyUser.IdUsuario, ref lstCategoria, ref lstModalidad);
            //ViewBag.lstCategoria = new SelectList(lstCategoria, "IdCIIU", "CIIU", lstAnuncios...IdCIIU);
            //ViewBag.lstCategoria = new SelectList(lstCategoria, "IdCategoria", "Categoria");
            //ViewBag.lstModalidad = new SelectList(lstModalidad, "IdModalidad", "Modalidad");

            return View(lstPostulacion);
            //return View(appKeyUser);
            //return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Postulaciones(entAppUsuario prmFormEntity)
        {
            return View();
        }



        public IActionResult Ofertas(int IdCategoria)
        {
            objControlLogin();

            /********************************************************************************/
            string strValidacion = string.Empty;
            #region validacion de condiciones
            if (appKeyUser.IdUsuario == 0)
            {
                strValidacion += "* Inicie Sesion para poder buscar ofertas laborales.<br />";
            }
            #endregion

            if (strValidacion.Length > 0)
            {
                ViewBag.MsgError = strValidacion;
                return RedirectToAction("Login", "Home");
            }
            /********************************************************************************/
            List<entLabAnuncio> lstAnuncios = clsHome.PcsListarOfertasxCategoria(IdCategoria);

            return View(lstAnuncios);
        }



        //public IActionResult Anuncio(int IdAnuncio)
        //{
        //    objControlLogin();

        //    entLabAnuncio objAnuncios = clsBusiness.PcsListarAnuncio(IdAnuncio, appKeyUser.IdUsuario);

        //    return View(objAnuncios);
        //}

        public IActionResult Anuncio(int IdAnuncio, int IdTipoAccion)
        {
            objControlLogin();

            entLabAnuncio objAnuncios = new entLabAnuncio();
            if (IdTipoAccion < 2)
            {
                objAnuncios = clsBusiness.PcsListarAnuncio(IdAnuncio, appKeyUser.IdUsuario);
            }
            else
            {
                objAnuncios = clsBusiness.PcsAnularPostulacion(IdAnuncio, appKeyUser.IdUsuario);
            }
            return View(objAnuncios);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Anuncio(entLabAnuncio prmFormEntity)
        {
            try
            {
                objControlLogin();
                //prmFormEntity.IdEmpresa = appKeyUser.IdUsuario;
                string strValidacion = string.Empty;
                #region validacion de condiciones
                if (appKeyUser.IdUsuario == 0)
                {
                    strValidacion += "* Inicie Sesion para poder aplicar a las ofertas laborales.<br />";
                }
                #endregion

                if (strValidacion.Length > 0)
                {
                    ViewBag.MsgError = strValidacion;
                    return View(prmFormEntity);
                }

                entLabPostulacion entPostulacion = new entLabPostulacion();
                entPostulacion.IdAnuncio = prmFormEntity.IdAnuncio; ;
                entPostulacion.IdUsuario = appKeyUser.IdUsuario;

                entPostulacion = clsBusiness.PcsGrabarPostulacion(entPostulacion);
                if (entPostulacion.IdPostulacion > 0)
                {
                    prmFormEntity.IdPostulacion = entPostulacion.IdPostulacion;     //  clsBusiness.PcsGrabarPostulacion(entPostulacion).IdPostulacion;
                    ViewBag.MsgCorrecto = "Postulacion registrada correctamente.";
                    //return RedirectToAction("Index", "Home");
                    return View(prmFormEntity);
                }
                else
                {
                    ViewBag.MsgObservado = entPostulacion.TextoRechazo; //     "No se pudo registrar la postulacion.";
                    return View(prmFormEntity);
                }
            }
            catch
            {
                return View(prmFormEntity);
            }
            return View(prmFormEntity);
        }



        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}

    }
}
