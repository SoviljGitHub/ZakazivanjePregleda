using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class PacijentListaKlasa
    {
        private List<PacijentKlasa> _listaPacijenata;

        public List<PacijentKlasa> ListaPacijenata
        {
            get { return _listaPacijenata; }
            set { _listaPacijenata = value; }
        }

        public PacijentListaKlasa()
        {
            _listaPacijenata = new List<PacijentKlasa>();
        }

        public void Dodaj(PacijentKlasa pacijent)
        {
            _listaPacijenata.Add(pacijent);
        }

        public void Obrisi(PacijentKlasa pacijent)
        {
            _listaPacijenata.Remove(pacijent);
        }

        public void Izmeni(int index, PacijentKlasa noviPacijent)
        {
            _listaPacijenata[index] = noviPacijent;
        }
    }
}
