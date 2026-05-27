using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace KorisnickiInterfejsMVC.Models
{
    public class ZakazivanjeVM
    {
        [Required(ErrorMessage = "Morate izabrati lekara")]
        public int LekarID { get; set; }

        public List<int> UslugaIDs { get; set; }

        [Required(ErrorMessage = "Datum je obavezan")]
        [DataType(DataType.Date)]
        public DateTime Datum { get; set; }

        [Required(ErrorMessage = "Vreme je obavezno")]
        public string Vreme { get; set; }

        [Required(ErrorMessage = "Tip pregleda je obavezan")]
        [StringLength(50, ErrorMessage = "Tip može imati najviše 50 karaktera")]
        public string Tip { get; set; }

        [StringLength(200, ErrorMessage = "Napomena može imati najviše 200 karaktera")]
        public string Napomena { get; set; }

        public List<SelectListItem> Lekari { get; set; }
        public List<SelectListItem> Usluge { get; set; }
    }
}