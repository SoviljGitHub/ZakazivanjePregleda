using System;
using System.Web.Mvc;
using Servisi;

namespace KorisnickiInterfejsMVC.Controllers
{
    public class ServisController : Controller
    {
        private OgranicenjaServis servis = new OgranicenjaServis();

        private const string API_KEY = "12345";
        private bool ValidanToken()
        {
            string key = Request["key"];

            string headerKey = Request.Headers["X-API-KEY"];

            return key == API_KEY || headerKey == API_KEY;
        }

        // GET: /Servis/MaxTermina
        public JsonResult MaxTermina()
        {
            if (!ValidanToken())
            {
                Response.StatusCode = 401;
                return Json(new { error = "Neautorizovan pristup!" }, JsonRequestBehavior.AllowGet);
            }

            return Json(
                new { max = servis.DajMaxBrojTermina() },
                JsonRequestBehavior.AllowGet
            );
        }

        // GET: /Servis/RadnoVreme
        public JsonResult RadnoVreme()
        {
            if (!ValidanToken())
            {
                Response.StatusCode = 401;
                return Json(new { error = "Neautorizovan pristup!" }, JsonRequestBehavior.AllowGet);
            }

            return Json(
                new
                {
                    pocetak = servis.DajPocetakRadnogVremena(),
                    kraj = servis.DajKrajRadnogVremena()
                },
                JsonRequestBehavior.AllowGet
            );
        }
    }
}