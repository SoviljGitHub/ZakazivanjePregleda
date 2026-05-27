using KlasePodataka;
using KorisnickiInterfejsMVC.Models;
using PoslovnaLogika;
using PrezentacionaLogika;
using Repozitorijumi;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public class LekarController : Controller
{
    string konekcija = ConfigurationManager
        .ConnectionStrings["Konekcija"].ConnectionString;

    protected override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        if (Session["lekarID"] == null)
        {
            filterContext.Result =
                RedirectToAction("LoginLekar", "Account");
        }

        base.OnActionExecuting(filterContext);
    }

    public ActionResult Pregledi()
    {
        int lekarID = Convert.ToInt32(Session["lekarID"]);

        FormaPregledKlasa forma =
            new FormaPregledKlasa(konekcija);

        var lista = Mapiraj(forma.DajPregledeLekara(lekarID));

        ViewBag.Ime = Session["ime"];
        ViewBag.Prezime = Session["prezime"];

        return View(lista);
    }

    [HttpPost]
    public ActionResult Pregledi(string datum)
    {
        int lekarID = Convert.ToInt32(Session["lekarID"]);

        FormaPregledKlasa forma =
            new FormaPregledKlasa(konekcija);

        var lista = Mapiraj(forma.DajPregledeLekara(lekarID));

        if (!string.IsNullOrEmpty(datum))
        {
            DateTime d = DateTime.Parse(datum);
            lista = lista.Where(x => x.Datum.Date == d.Date).ToList();
        }

        ViewBag.Ime = Session["ime"];
        ViewBag.Prezime = Session["prezime"];

        return View(lista);
    }

    public ActionResult Obrisi(int id)
    {
        FormaPregledKlasa forma =
            new FormaPregledKlasa(konekcija);

        forma.ObrisiPregled(id);

        return RedirectToAction("Pregledi");
    }

    [HttpPost]
    public ActionResult Izmeni(int id, string datum, string vreme, string tip, string napomena)
    {
        FormaPregledKlasa forma =
            new FormaPregledKlasa(konekcija);

        forma.IzmeniPregled(
            id,
            DateTime.Parse(datum),
            TimeSpan.Parse(vreme),
            tip,
            napomena
        );

        return RedirectToAction("Pregledi");
    }

    private List<PregledLekarVM> Mapiraj(DataSet ds)
    {
        return ds.Tables[0].AsEnumerable()
            .Select(r => new PregledLekarVM
            {
                ID = Convert.ToInt32(r["ID"]),
                Pacijent = r["Pacijent"].ToString(),
                Datum = Convert.ToDateTime(r["DatumPregleda"]),
                Vreme = (TimeSpan)r["VremePregleda"],
                Usluga = r["Usluga"].ToString(),
                Tip = r["TipPregleda"].ToString(),
                Napomena = r["Napomena"].ToString()
            }).ToList();
    }

    public ActionResult Stampaj(int id)
    {
        IPregledRepository repo = new PregledRepositorySP(konekcija);

        ZakazivanjePregledaKlasa logika =
            new ZakazivanjePregledaKlasa(konekcija, repo);

        var data = logika.PripremiZaStampu(id);

        var vm = new KorisnickiInterfejsMVC.Models.StampajPregledVM
        {
            Pregled = data.Pregled,
            Usluge = data.Usluge,
            Pacijent = data.Pacijent,
            Lekar = data.Lekar
        };

        return View(vm);
    }
}