using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class LekarListaKlasa
    {
        private List<LekarKlasa> _listaLekara;

        public List<LekarKlasa> ListaLekara
        {
            get { return _listaLekara; }
            set { _listaLekara = value; }
        }

        public LekarListaKlasa()
        {
            _listaLekara = new List<LekarKlasa>();
        }

        public void Dodaj(LekarKlasa lekar)
        {
            _listaLekara.Add(lekar);
        }

        public void Obrisi(LekarKlasa lekar)
        {
            _listaLekara.Remove(lekar);
        }

        public void Izmeni(int index, LekarKlasa noviLekar)
        {
            _listaLekara[index] = noviLekar;
        }
    }
}
