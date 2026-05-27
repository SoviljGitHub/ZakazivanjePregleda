using System;

namespace KlasePodataka
{
    public class LekarKlasa
    {
        private int _id;
        private string _ime;
        private string _prezime;
        private string _specijalizacija;
        private string _brojLicence;   
        private string _korisnickoIme;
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

        public string Specijalizacija
        {
            get { return _specijalizacija; }
            set { _specijalizacija = value; }
        }

        public string BrojLicence
        {
            get { return _brojLicence; }
            set { _brojLicence = value; }
        }

        public string KorisnickoIme
        {
            get { return _korisnickoIme; }
            set { _korisnickoIme = value; }
        }

        public string Lozinka
        {
            get { return _lozinka; }
            set { _lozinka = value; }
        }
    }
}