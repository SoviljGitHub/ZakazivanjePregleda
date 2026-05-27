using KlasePodataka;
using KorisnickiInterfejsMVC.Models;
using PrezentacionaLogika;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace KorisnickiInterfejsMVC.Controllers
{
    public class AdminController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["admin"] == null)
            {
                filterContext.Result =
                    RedirectToAction("Login", "Account");
            }

            base.OnActionExecuting(filterContext);
        }

        string konekcija = ConfigurationManager
            .ConnectionStrings["Konekcija"].ConnectionString;

        public ActionResult Pregledi()
        {
            FormaPregledKlasa forma =
                new FormaPregledKlasa(konekcija);

            var lista = Mapiraj(forma.DajSvePregledeAdmin());

            UcitajFiltere(0, 0);

            return View(lista);
        }

        [HttpPost]
        public ActionResult Pregledi(string datum, int? lekarID, int? pacijentID)
        {
            FormaPregledKlasa forma =
                new FormaPregledKlasa(konekcija);

            var lista = Mapiraj(forma.DajSvePregledeAdmin());

            if (pacijentID.HasValue && pacijentID > 0)
                lista = lista.Where(x => x.PacijentID == pacijentID).ToList();

            if (lekarID.HasValue && lekarID > 0)
                lista = lista.Where(x => x.LekarID == lekarID).ToList();

            if (!string.IsNullOrEmpty(datum))
            {
                DateTime d = DateTime.Parse(datum);
                lista = lista.Where(x => x.Datum.Date == d.Date).ToList();
            }

            UcitajFiltere(lekarID ?? 0, pacijentID ?? 0);
            ViewBag.Datum = datum;

            return View(lista);
        }

        private void UcitajFiltere(int lekarID, int pacijentID)
        {
            FormaPacijentKlasa pacijentForma = new FormaPacijentKlasa(konekcija);
            FormaLekarKlasa lekarForma = new FormaLekarKlasa(konekcija);

            ViewBag.Pacijenti = pacijentForma.DajSvePacijente()
                .Tables[0].AsEnumerable()
                .Select(r => new SelectListItem
                {
                    Value = r["ID"].ToString(),
                    Text = r["Ime"] + " " + r["Prezime"],
                    Selected = (pacijentID.ToString() == r["ID"].ToString())
                }).ToList();

            ViewBag.Lekari = lekarForma.DajSveLekare()
                .Tables[0].AsEnumerable()
                .Select(r => new SelectListItem
                {
                    Value = r["ID"].ToString(),
                    Text = r["Ime"] + " " + r["Prezime"],
                    Selected = (lekarID.ToString() == r["ID"].ToString())
                }).ToList();
        }

        private List<PregledVM> Mapiraj(DataSet ds)
        {
            return ds.Tables[0].AsEnumerable()
                .Select(r => new PregledVM
                {
                    PacijentID = Convert.ToInt32(r["PacijentID"]),
                    LekarID = Convert.ToInt32(r["LekarID"]),

                    Pacijent = r["Pacijent"].ToString(),
                    Lekar = r["Lekar"].ToString(),

                    Datum = Convert.ToDateTime(r["DatumPregleda"]),
                    Vreme = (TimeSpan)r["VremePregleda"],

                    Usluge = r["Usluge"].ToString(), 
                    Tip = r["TipPregleda"].ToString(),
                    Cena = Convert.ToDecimal(r["Cena"]),

                    Napomena = r["Napomena"].ToString()
                }).ToList();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DodajLekara()
        {
            FormaLekarKlasa forma = new FormaLekarKlasa(konekcija);

            var lista = forma.DajSveLekare().Tables[0].AsEnumerable()
                .Select(r => new LekarVM
                {
                    ID = Convert.ToInt32(r["ID"]),
                    Ime = r["Ime"].ToString(),
                    Prezime = r["Prezime"].ToString(),
                    Specijalizacija = r["Specijalizacija"].ToString(),
                    BrojLicence = r["BrojLicence"].ToString()
                }).ToList();

            return View(lista);
        }

        [HttpPost]
        public ActionResult DodajLekara(LekarVM model)
        {
            FormaLekarKlasa forma = new FormaLekarKlasa(konekcija);

            if (string.IsNullOrWhiteSpace(model.Ime) ||
                string.IsNullOrWhiteSpace(model.Prezime) ||
                string.IsNullOrWhiteSpace(model.Specijalizacija) ||
                string.IsNullOrWhiteSpace(model.BrojLicence))
            {
                TempData["Poruka"] = "Sva polja su obavezna!";
                return RedirectToAction("DodajLekara");
            }

            forma.DodajLekara(
                model.Ime,
                model.Prezime,
                model.Specijalizacija,
                model.BrojLicence
            );

            TempData["Poruka"] = "Lekar uspešno dodat!";
            return RedirectToAction("DodajLekara");
        }

        public ActionResult ObrisiLekara(int id)
        {
            FormaLekarKlasa forma = new FormaLekarKlasa(konekcija);

            forma.ObrisiLekara(id);

            TempData["Poruka"] = "Lekar obrisan!";
            return RedirectToAction("DodajLekara");
        }

        public ActionResult DodajUslugu()
        {
            FormaUslugaKlasa forma = new FormaUslugaKlasa(konekcija);

            var lista = forma.DajSveUsluge().Tables[0].AsEnumerable()
                .Select(r => new UslugaVM
                {
                    ID = Convert.ToInt32(r["ID"]),
                    Naziv = r["Naziv"].ToString(),
                    Trajanje = Convert.ToInt32(r["Trajanje"]),
                    Cena = Convert.ToDecimal(r["Cena"])
                }).ToList();

            return View(lista);
        }

        [HttpPost]
        public ActionResult DodajUslugu(UslugaVM model)
        {
            FormaUslugaKlasa forma = new FormaUslugaKlasa(konekcija);

            if (string.IsNullOrWhiteSpace(model.Naziv))
            {
                TempData["Poruka"] = "Naziv je obavezan!";
                return RedirectToAction("DodajUslugu");
            }

            forma.DodajUslugu(
                model.Naziv,
                model.Trajanje,
                model.Cena
            );

            TempData["Poruka"] = "Usluga dodata!";
            return RedirectToAction("DodajUslugu");
        }

        public ActionResult ObrisiUslugu(int id)
        {
            FormaUslugaKlasa forma = new FormaUslugaKlasa(konekcija);

            forma.ObrisiUslugu(id);

            TempData["Poruka"] = "Usluga obrisana!";
            return RedirectToAction("DodajUslugu");
        }
    }
}