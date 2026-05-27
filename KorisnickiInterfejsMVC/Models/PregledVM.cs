using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;


namespace KorisnickiInterfejsMVC.Models
{
    public class PregledVM
    {
        public int PacijentID { get; set; }
        public int LekarID { get; set; }

        public string Pacijent { get; set; }
        public string Lekar { get; set; }

        public DateTime Datum { get; set; }
        public TimeSpan Vreme { get; set; }

        public string Usluge { get; set; }
        public string Tip { get; set; }
        public decimal Cena { get; set; }

        public string Napomena { get; set; }
    }
}