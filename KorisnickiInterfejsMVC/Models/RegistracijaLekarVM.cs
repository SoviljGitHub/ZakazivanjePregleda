using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class RegistracijaLekarVM
    {
        [Required(ErrorMessage = "Broj licence je obavezan")]
        [StringLength(20, ErrorMessage = "Max 20 karaktera")]
        public string BrojLicence { get; set; }

        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50, ErrorMessage = "Max 50 karaktera")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Lozinka 4-50 karaktera")]
        public string Password { get; set; }
    }
}