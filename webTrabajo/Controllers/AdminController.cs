using clsEntidades;
using clsEntidades.AppLaboral;
using clsLogica;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text.Json;

namespace webTrabajo.Controllers
{
    public class AdminController : Controller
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
            if (appKeyUser == null) return RedirectToAction("Login", "Home");
            if (appKeyUser.IdUsuario == 0) return RedirectToAction("Login", "Home");

            List<Object> prmObjects = new List<Object>();
            entLabAnuncio prmFormEntity = new entLabAnuncio();
            prmFormEntity.FechaPublicacionDesde = DateTime.Now.AddDays((DateTime.Now.Day - 1) * -1);
            prmFormEntity.FechaPublicacionHasta = DateTime.Now;
            prmFormEntity.lstAnuncios = clsLogica.clsAdmin.PcsListarAnuncios(prmFormEntity, ref prmObjects);

            ViewBag.lstGraficoAnuncios = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[0]);
            ViewBag.lstGraficoVacantes = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[1]);
            ViewBag.lstGraficoPostulaciones = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[2]);
            ViewBag.lstGrafico = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[3]);
            return View(prmFormEntity);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(entLabAnuncio prmFormEntity)
        {
            objControlLogin();
            if (appKeyUser == null) return RedirectToAction("Login", "Home");
            if (appKeyUser.IdUsuario == 0) return RedirectToAction("Login", "Home");

            List<Object> prmObjects = new List<Object>();
            prmFormEntity.lstAnuncios = clsLogica.clsAdmin.PcsListarAnuncios(prmFormEntity, ref prmObjects);

            ViewBag.lstGraficoAnuncios = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[0]);
            ViewBag.lstGraficoVacantes = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[1]);
            ViewBag.lstGraficoPostulaciones = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[2]);
            ViewBag.lstGrafico = Newtonsoft.Json.JsonConvert.SerializeObject(prmObjects[3]);
            return View(prmFormEntity);
        }



        public IActionResult Anuncios()
        {
            objControlLogin();
            
            //List<entAppUsuario> lstUsuarios = clsLogica.clsAdmin.pcsListarAnuncios();
            return View();
        }
        
        

        public IActionResult Postulaciones()
        {
            objControlLogin();
            
            //List<entAppUsuario> lstUsuarios = clsLogica.clsAdmin.pcsListarPostulaciones();
            return View();
        }
        
    }
}