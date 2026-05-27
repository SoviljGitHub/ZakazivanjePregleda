using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KlasePodataka;

namespace PrezentacionaLogika
{
    public class FormaUslugaKlasa
    {
        private string _konekcija;

        public FormaUslugaKlasa(string konekcija)
        {
            _konekcija = konekcija;
        }

        public DataSet DajSveUsluge()
        {
            return new SPUslugaDBKlasa(_konekcija).DajSveUsluge();
        }

        public string DodajUslugu(string naziv, int trajanje, decimal cena)
        {
            UslugaKlasa u = new UslugaKlasa()
            {
                Naziv = naziv,
                Trajanje = trajanje,
                Cena = cena
            };

            return new SPUslugaDBKlasa(_konekcija).DodajUslugu(u) ? "Dodata." : "Greška.";
        }

        public string ObrisiUslugu(int id)
        {
            return new SPUslugaDBKlasa(_konekcija).ObrisiUslugu(id) ? "Obrisana." : "Greška.";
        }

        public string IzmeniUslugu(int id, string naziv, int trajanje, decimal cena)
        {
            UslugaKlasa u = new UslugaKlasa()
            {
                ID = id,
                Naziv = naziv,
                Trajanje = trajanje,
                Cena = cena
            };

            return new SPUslugaDBKlasa(_konekcija).IzmeniUslugu(u) ? "Izmenjena." : "Greška.";
        }
    }
}
