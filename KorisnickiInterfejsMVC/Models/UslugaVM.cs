using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace KorisnickiInterfejsMVC.Models
{
    public class UslugaVM
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan")]
        [StringLength(100, ErrorMessage = "Max 100 karaktera")]
        public string Naziv { get; set; }

        [Required(ErrorMessage = "Trajanje je obavezno")]
        [Range(1, 480, ErrorMessage = "Trajanje mora biti između 1 i 480 minuta")]
        public int Trajanje { get; set; }

        [Required(ErrorMessage = "Cena je obavezna")]
        [Range(1, 100000, ErrorMessage = "Cena mora biti pozitivna")]
        public decimal Cena { get; set; }
    }
}