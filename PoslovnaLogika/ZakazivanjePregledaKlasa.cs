using KlasePodataka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repozitorijumi;

namespace PoslovnaLogika
{
    public class ZakazivanjePregledaKlasa
    {
        private readonly IPregledRepository _repo;
        private readonly string _konekcija;

        public ZakazivanjePregledaKlasa(string konekcija, IPregledRepository repo)
        {
            _konekcija = konekcija;
            _repo = repo;
        }

        public int Zakazi(PregledKlasa pregled)
        {
            if (!ValidanPregled(pregled))
                return 0;

            var lista = _repo.GetAll(); 

            SPPregledDBKlasa db = new SPPregledDBKlasa(_konekcija);
            return db.DodajPregled(pregled);
        }

        public bool ZakaziSaUslugama(PregledKlasa pregled, List<int> uslugaIDs)
        {
            if (uslugaIDs == null || uslugaIDs.Count == 0)
                return false;

            if (!ValidanPregled(pregled))
                return false;

            SPPregledDBKlasa db = new SPPregledDBKlasa(_konekcija);

            return db.DodajPregledSaStavkama(pregled, uslugaIDs);
        }

        private bool ValidanPregled(PregledKlasa pregled)
        {
            TerminKlasa termin = new TerminKlasa()
            {
                LekarID = pregled.LekarID,
                Datum = pregled.DatumPregleda,
                Vreme = pregled.VremePregleda
            };

            if (!termin.ValidanTermin())
                return false;

            var sviPregledi = _repo.GetAll();

            foreach (var p in sviPregledi)
            {
                if (p.LekarID == pregled.LekarID &&
                    p.DatumPregleda.Date == pregled.DatumPregleda.Date)
                {
                    if (!termin.ValidanRazmak(p.VremePregleda))
                        return false;
                }
            }

            OpterecenjeTerminaKlasa opterecenje =
                new OpterecenjeTerminaKlasa(_konekcija);

            int brojZakazanih = opterecenje.DajBrojZakazanih(
                pregled.LekarID,
                pregled.DatumPregleda,
                pregled.VremePregleda
            );

            Servisi.OgranicenjaServis servis =
                new Servisi.OgranicenjaServis();

            int max = servis.DajMaxBrojTermina();

            return brojZakazanih < max;
        }


        public StampajPregledVM PripremiZaStampu(int id)
        {
            SPPregledDBKlasa db = new SPPregledDBKlasa(_konekcija);

            var master = db.StampajPregledMaster(id);
            var dtUsluge = db.StampajPregledUsluge(id);

            List<UslugaKlasa> usluge = new List<UslugaKlasa>();

            foreach (System.Data.DataRow r in dtUsluge.Rows)
            {
                usluge.Add(new UslugaKlasa
                {
                    Naziv = r["Naziv"].ToString(),
                    Trajanje = Convert.ToInt32(r["Trajanje"]),
                    Cena = Convert.ToDecimal(r["Cena"])
                });
            }

            return new StampajPregledVM
            {
                Pregled = new PregledKlasa
                {
                    ID = Convert.ToInt32(master["ID"]),
                    DatumPregleda = Convert.ToDateTime(master["DatumPregleda"]),
                    VremePregleda = (TimeSpan)master["VremePregleda"],
                    TipPregleda = master["TipPregleda"].ToString(),
                    Napomena = master["Napomena"].ToString()
                },

                Usluge = usluge,
                Pacijent = master["Pacijent"].ToString(),
                Lekar = master["Lekar"].ToString()
            };
        }
    }
}