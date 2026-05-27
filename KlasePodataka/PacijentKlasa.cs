using System;

namespace KlasePodataka
{
    public class PacijentKlasa
    {
        private int _id;
        private string _ime;
        private string _prezime;
        private DateTime _datumRodjenja;
        private string _telefon;
        private string _email;
        private string _brojKartice;
        private string _lozinka;

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Ime
        {
            get { return _ime; }
            set { _ime = value; }
        }

        public string Prezime
        {
            get { return _prezime; }
            set { _prezime = value; }
        }

        public DateTime DatumRodjenja
        {
            get { return _datumRodjenja; }
            set { _datumRodjenja = value; }
        }

        public string Telefon
        {
            get { return _telefon; }
            set { _telefon = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string BrojKartice
        {
            get { return _brojKartice; }
            set { _brojKartice = value; }
        }

        public string Lozinka
        {
            get { return _lozinka; }
            set { _lozinka = value; }
        }
    }
}