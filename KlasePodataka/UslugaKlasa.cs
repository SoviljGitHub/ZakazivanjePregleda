using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class UslugaKlasa
    {
        private int _id;
        private string _naziv;
        private int _trajanje;
        private decimal _cena;

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Naziv
        {
            get { return _naziv; }
            set { _naziv = value; }
        }

        public int Trajanje
        {
            get { return _trajanje; }
            set { _trajanje = value; }
        }

        public decimal Cena
        {
            get { return _cena; }
            set { _cena = value; }
        }
    }
}
