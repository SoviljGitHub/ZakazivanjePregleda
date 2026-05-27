using System.Web.Mvc;
using PrezentacionaLogika;
using KorisnickiInterfejsMVC.Models;
using System.Configuration;
using KlasePodataka;


namespace KorisnickiInterfejsMVC.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult LoginAdmin()
        {
            return View();
        }

        [HttpPost]
        public ActionResult LoginAdmin(LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            FormaLoginAdminKlasa login = new FormaLoginAdminKlasa();

            bool uspeh = login.Login(model.KorisnickoIme, model.Lozinka);

            if (uspeh)
            {
                Session["admin"] = true;
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Poruka = "Pogrešni podaci!";
            return View(model);
        }

       
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        public ActionResult LoginPacijent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LoginPacijent(LoginPacijentVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            FormaPacijentKlasa forma =
                new FormaPacijentKlasa(konekcija);

            PacijentKlasa pacijent = forma.DajPacijenta(
                model.BrojKartice,
                model.Lozinka
            );

            if (pacijent != null)
            {
                Session["pacijentID"] = pacijent.ID;
                Session["ime"] = pacijent.Ime;
                Session["prezime"] = pacijent.Prezime;

                return RedirectToAction("Zakazivanje", "Pacijent");
            }

            ViewBag.Poruka = "Pogrešan broj kartice ili lozinka!";
            return View(model);
        }
        public ActionResult RegistracijaLekar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RegistracijaLekar(RegistracijaLekarVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            FormaLekarKlasa forma = new FormaLekarKlasa(konekcija);

            string rezultat = forma.RegistrujLekara(
                model.BrojLicence,
                model.Username,
                model.Password
            );

            TempData["Poruka"] = rezultat;

            return RedirectToAction("RegistracijaLekar");
        }

        public ActionResult RegistracijaPacijent()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RegistracijaPacijent(RegistracijaPacijentVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            FormaPacijentKlasa forma = new FormaPacijentKlasa(konekcija);

            string rezultat = forma.DodajPacijenta(
                model.Ime,
                model.Prezime,
                model.DatumRodjenja,
                model.Telefon,
                model.Email,
                model.BrojKartice,
                model.Lozinka
            );

            TempData["Poruka"] = rezultat;

            return RedirectToAction("RegistracijaPacijent");
        }

        public ActionResult LoginLekar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult LoginLekar(LoginVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            FormaLekarKlasa forma = new FormaLekarKlasa(konekcija);

            var lekar = forma.LoginLekar(model.KorisnickoIme, model.Lozinka);

            if (lekar != null)
            {
                Session["lekarID"] = lekar["ID"];
                Session["ime"] = lekar["Ime"];
                Session["prezime"] = lekar["Prezime"];

                return RedirectToAction("Pregledi", "Lekar");
            }

            ViewBag.Poruka = "Pogrešno korisničko ime ili lozinka!";
            return View(model);
        }
    }
}