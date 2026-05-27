using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class LekarVM
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Ime je obavezno")]
        [StringLength(50)]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        [StringLength(50)]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Specijalizacija je obavezna")]
        [StringLength(100)]
        public string Specijalizacija { get; set; }

        [Required(ErrorMessage = "Broj licence je obavezan")]
        [StringLength(20)]
        public string BrojLicence { get; set; }
    }
}