using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class UslugaListaKlasa
    {
        private List<UslugaKlasa> _listaUsluga;

        public List<UslugaKlasa> ListaUsluga
        {
            get { return _listaUsluga; }
            set { _listaUsluga = value; }
        }

        public UslugaListaKlasa()
        {
            _listaUsluga = new List<UslugaKlasa>();
        }

        public void Dodaj(UslugaKlasa usluga)
        {
            _listaUsluga.Add(usluga);
        }

        public void Obrisi(UslugaKlasa usluga)
        {
            _listaUsluga.Remove(usluga);
        }

        public void Izmeni(int index, UslugaKlasa novaUsluga)
        {
            _listaUsluga[index] = novaUsluga;
        }
    }
}
