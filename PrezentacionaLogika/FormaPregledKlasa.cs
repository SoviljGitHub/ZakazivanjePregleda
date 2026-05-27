using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KlasePodataka;
using PoslovnaLogika;
using Repozitorijumi;

namespace PrezentacionaLogika
{
    public class FormaPregledKlasa
    {
        private string _konekcija;

        public FormaPregledKlasa(string konekcija)
        {
            _konekcija = konekcija;
        }

        public DataSet DajMojePreglede(int pacijentID)
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledePacijenta(pacijentID);
        }

        public DataSet DajPregledeLekara(int lekarID)
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledePacijentaZaLekara(lekarID);
        }

        public DataSet DajPregledePoDatumu(int lekarID, DateTime datum)
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledeLekaraPoDatumu(lekarID, datum);
        }

        public DataSet DajSvePregledeAdmin()
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledeZaAdmina();
        }

        public DataSet DajPregledePoLekaru(int lekarID)
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledePoLekaru(lekarID);
        }

        public DataSet DajPregledePoPacijentu(int pacijentID)
        {
            return new SPPregledDBKlasa(_konekcija)
                .DajPregledePoPacijentu(pacijentID);
        }

        public DataRow StampajPregledMaster(int id)
        {
            return new SPPregledDBKlasa(_konekcija)
                .StampajPregledMaster(id);
        }

        public DataTable StampajPregledUsluge(int id)
        {
            return new SPPregledDBKlasa(_konekcija)
                .StampajPregledUsluge(id);
        }

        public void DodajStavku(int pregledID, int uslugaID)
        {
            new SPPregledDBKlasa(_konekcija)
                .DodajStavku(pregledID, uslugaID);
        }

        public int DodajPregled(
     int pacijentID,
     int lekarID,
     DateTime datum,
     TimeSpan vreme,
     string tip,
     string napomena
 )
        {
            PregledKlasa p = new PregledKlasa()
            {
                PacijentID = pacijentID,
                LekarID = lekarID,
                DatumPregleda = datum,
                VremePregleda = vreme,
                TipPregleda = tip,
                Napomena = napomena
            };

            IPregledRepository repo = new PregledRepositorySP(_konekcija);

            ZakazivanjePregledaKlasa logika =
                new ZakazivanjePregledaKlasa(_konekcija, repo);



            return logika.Zakazi(p);
        }

        public string ObrisiPregled(int id)
        {
            return new SPPregledDBKlasa(_konekcija).ObrisiPregled(id) ? "Obrisan." : "Greška.";
        }

        public string IzmeniPregled(
             int id,
             DateTime datum,
             TimeSpan vreme,
             string tip,
             string napomena
            )
        {
            PregledKlasa p = new PregledKlasa()
            {
                ID = id,
                DatumPregleda = datum,
                VremePregleda = vreme,
                TipPregleda = tip,
                Napomena = napomena
            };

            return new SPPregledDBKlasa(_konekcija)
                .IzmeniPregled(p) ? "Izmenjen." : "Greška.";
        }


    }
}
