using KlasePodataka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoslovnaLogika
{
    public class OpterecenjeTerminaKlasa
    {
        private string _konekcija;

        public OpterecenjeTerminaKlasa(string konekcija)
        {
            _konekcija = konekcija;
        }

        public int DajBrojZakazanih(int lekarID, DateTime datum, TimeSpan vreme)
        {
            SPPregledDBKlasa db = new SPPregledDBKlasa(_konekcija);

            return db.ProveraTermina(lekarID, datum, vreme);
        }
    }
}
