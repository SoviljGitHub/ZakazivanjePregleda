using KlasePodataka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class StampajPregledVM
    {
        public PregledKlasa Pregled { get; set; }
        public List<UslugaKlasa> Usluge { get; set; }

        public string Pacijent { get; set; }
        public string Lekar { get; set; }
    }
}