using KlasePodataka;
using KorisnickiInterfejsMVC.Models;
using PoslovnaLogika;
using PrezentacionaLogika;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using Repozitorijumi;

namespace KorisnickiInterfejsMVC.Controllers
{
    public class PacijentController : Controller
    {
        string konekcija = ConfigurationManager
            .ConnectionStrings["Konekcija"].ConnectionString;

        public ActionResult MojiPregledi()
        {
            if (Session["pacijentID"] == null)
            {
                return RedirectToAction("LoginPacijent", "Account");
            }

            int pacijentID = Convert.ToInt32(Session["pacijentID"]);

            FormaPregledKlasa forma =
                new FormaPregledKlasa(konekcija);

            var lista = forma.DajMojePreglede(pacijentID)
                .Tables[0].AsEnumerable()
                .Select(r => new LicniPregledVM
                {
                    Lekar = r["Lekar"].ToString(),
                    Specijalizacija = r["Specijalizacija"].ToString(),
                    Datum = Convert.ToDateTime(r["DatumPregleda"]),
                    Vreme = (TimeSpan)r["VremePregleda"],
                    Usluga = r["Usluga"].ToString(),
                    Cena = Convert.ToDecimal(r["Cena"])
                }).ToList();

            return View(lista);
        }

        public ActionResult Zakazivanje()
        {
            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            ZakazivanjeVM vm = new ZakazivanjeVM();

            using (SqlConnection conn = new SqlConnection(konekcija))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ID, Ime + ' ' + Prezime + ' - ' + Specijalizacija AS Naziv FROM Lekar",
                    conn);

                SqlDataReader dr = cmd.ExecuteReader();

                vm.Lekari = new List<SelectListItem>();

                while (dr.Read())
                {
                    vm.Lekari.Add(new SelectListItem
                    {
                        Value = dr["ID"].ToString(),
                        Text = dr["Naziv"].ToString()
                    });
                }

                dr.Close();

                cmd = new SqlCommand("SELECT ID, Naziv FROM Usluga", conn);
                dr = cmd.ExecuteReader();

                vm.Usluge = new List<SelectListItem>();

                while (dr.Read())
                {
                    vm.Usluge.Add(new SelectListItem
                    {
                        Value = dr["ID"].ToString(),
                        Text = dr["Naziv"].ToString()
                    });
                }
            }

            ViewBag.Ime = Session["ime"];
            ViewBag.Prezime = Session["prezime"];

            return View(vm);
        }

        [HttpPost]
        public ActionResult Zakazivanje(ZakazivanjeVM model)
        {
            if (model.UslugaIDs == null || !model.UslugaIDs.Any())
            {
                ModelState.AddModelError("UslugaIDs", "Izaberite bar jednu uslugu.");
            }

            if (!ModelState.IsValid)
            {
                model = PopuniListe(model);
                return View(model);
            }

            int pacijentID = Convert.ToInt32(Session["pacijentID"]);
            TimeSpan vreme = TimeSpan.Parse(model.Vreme);

            IPregledRepository repo = new PregledRepositorySP(konekcija);

            ZakazivanjePregledaKlasa logika =
                new ZakazivanjePregledaKlasa(konekcija, repo);

            PregledKlasa pregled = new PregledKlasa
            {
                PacijentID = pacijentID,
                LekarID = model.LekarID,
                DatumPregleda = model.Datum,
                VremePregleda = vreme,
                TipPregleda = model.Tip,
                Napomena = model.Napomena
            };

            bool uspeh = logika.ZakaziSaUslugama(pregled, model.UslugaIDs);

            TempData["Poruka"] = uspeh
                ? "Pregled uspešno zakazan!"
                : "Greška ili termin zauzet!";

            return RedirectToAction("Zakazivanje");
        }

        private ZakazivanjeVM PopuniListe(ZakazivanjeVM vm)
        {
            string konekcija = ConfigurationManager
                .ConnectionStrings["Konekcija"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(konekcija))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ID, Ime + ' ' + Prezime + ' - ' + Specijalizacija AS Naziv FROM Lekar",
                    conn);

                SqlDataReader dr = cmd.ExecuteReader();

                vm.Lekari = new List<SelectListItem>();

                while (dr.Read())
                {
                    vm.Lekari.Add(new SelectListItem
                    {
                        Value = dr["ID"].ToString(),
                        Text = dr["Naziv"].ToString()
                    });
                }

                dr.Close();

                cmd = new SqlCommand("SELECT ID, Naziv FROM Usluga", conn);
                dr = cmd.ExecuteReader();

                vm.Usluge = new List<SelectListItem>();

                while (dr.Read())
                {
                    vm.Usluge.Add(new SelectListItem
                    {
                        Value = dr["ID"].ToString(),
                        Text = dr["Naziv"].ToString()
                    });
                }
            }

            return vm;
        }

    }
}