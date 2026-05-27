using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class PregledListaKlasa
    {
        private List<PregledKlasa> _listaPregleda;

        public List<PregledKlasa> ListaPregleda
        {
            get { return _listaPregleda; }
            set { _listaPregleda = value; }
        }

        public PregledListaKlasa()
        {
            _listaPregleda = new List<PregledKlasa>();
        }

        public void Dodaj(PregledKlasa pregled)
        {
            _listaPregleda.Add(pregled);
        }

        public void Obrisi(PregledKlasa pregled)
        {
            _listaPregleda.Remove(pregled);
        }

        public void ObrisiNaPoziciji(int index)
        {
            _listaPregleda.RemoveAt(index);
        }

        public void Izmeni(int index, PregledKlasa noviPregled)
        {
            _listaPregleda[index] = noviPregled;
        }
    }
}
