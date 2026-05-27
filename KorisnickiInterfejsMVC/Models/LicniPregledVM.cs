using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace KorisnickiInterfejsMVC.Models
{
    public class LicniPregledVM
    {
        public string Lekar { get; set; }
        public string Specijalizacija { get; set; }
        public DateTime Datum { get; set; }
        public TimeSpan Vreme { get; set; }
        public string Usluga { get; set; }
        public decimal Cena { get; set; }
    }
}