using System;
using System.Data;
using KlasePodataka;

namespace PrezentacionaLogika
{
    public class FormaLekarKlasa
    {
        private string _konekcija;

        public FormaLekarKlasa(string konekcija)
        {
            _konekcija = konekcija;
        }

        public DataSet DajSveLekare()
        {
            return new SPLekarDBKlasa(_konekcija).DajSveLekare();
        }

        public DataSet DajLekareZaDDL()
        {
            return new SPLekarDBKlasa(_konekcija)
                .DajLekareZaDDL();
        }

        public string DodajLekara(
              string ime,
              string prezime,
              string spec,
              string brojLicence
            )
        {
            LekarKlasa l = new LekarKlasa()
            {
                Ime = ime,
                Prezime = prezime,
                Specijalizacija = spec,
                BrojLicence = brojLicence
            };

            return new SPLekarDBKlasa(_konekcija)
                .DodajLekara(l) ? "Lekar dodat." : "Greška.";
        }

        public string ObrisiLekara(int id)
        {
            return new SPLekarDBKlasa(_konekcija)
                .ObrisiLekara(id) ? "Obrisan." : "Greška.";
        }

        public string IzmeniLekara(
                int id,
                string ime,
                string prezime,
                string spec,
                string brojLicence
            )
        {
            LekarKlasa l = new LekarKlasa()
            {
                ID = id,
                Ime = ime,
                Prezime = prezime,
                Specijalizacija = spec,
                BrojLicence = brojLicence
            };

            return new SPLekarDBKlasa(_konekcija)
                .IzmeniLekara(l) ? "Izmenjen." : "Greška.";
        }

        public DataRow LoginLekar(string korisnickoIme, string lozinka)
        {
            return new SPLekarDBKlasa(_konekcija)
                .LoginLekar(korisnickoIme, lozinka);
        }

        public string RegistrujLekara(
            string brojLicence,
            string korisnickoIme,
            string lozinka
)
        {
            return new SPLekarDBKlasa(_konekcija)
                .RegistrujLekara(brojLicence, korisnickoIme, lozinka)
                ? "Uspešna registracija." : "Greška.";
        }

    }
}