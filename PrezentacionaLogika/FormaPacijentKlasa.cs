using System;
using System.Data;
using KlasePodataka;

namespace PrezentacionaLogika
{
    public class FormaPacijentKlasa
    {
        private string _konekcija;

        public FormaPacijentKlasa(string konekcija)
        {
            _konekcija = konekcija;
        }
        public bool LoginPacijent(string brojKartice, string lozinka)
        {
            return new SPPacijentDBKlasa(_konekcija)
                .LoginPacijent(brojKartice, lozinka);
        }

        public PacijentKlasa DajPacijenta(string brojKartice, string lozinka)
        {
            return new SPPacijentDBKlasa(_konekcija)
                .DajPacijentaZaLogin(brojKartice, lozinka);
        }

        public DataSet DajSvePacijente()
        {
            return new SPPacijentDBKlasa(_konekcija)
                .DajSvePacijente();
        }

        public DataSet DajPacijenteZaDDL()
        {
            return new SPPacijentDBKlasa(_konekcija)
                .DajPacijenteZaDDL();
        }

        public string DodajPacijenta(
            string ime,
            string prezime,
            DateTime datum,
            string tel,
            string email,
            string brojKartice,
            string lozinka
        )
        {
            PacijentKlasa p = new PacijentKlasa()
            {
                Ime = ime,
                Prezime = prezime,
                DatumRodjenja = datum,
                Telefon = tel,
                Email = email,
                BrojKartice = brojKartice,
                Lozinka = lozinka
            };

            return new SPPacijentDBKlasa(_konekcija)
                .DodajPacijenta(p) ? "Pacijent dodat." : "Greška.";
        }
    }
}