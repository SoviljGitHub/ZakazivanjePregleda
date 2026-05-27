using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class PregledLekarVM
    {
        public int ID { get; set; }

        public string Pacijent { get; set; }
        public DateTime Datum { get; set; }
        public TimeSpan Vreme { get; set; }

        public string Usluga { get; set; }
        public string Tip { get; set; }
        public string Napomena { get; set; }
    }
}