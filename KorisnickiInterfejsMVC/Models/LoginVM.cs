using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno")]
        [StringLength(50)]
        public string KorisnickoIme { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Lozinka 4-50 karaktera")]
        public string Lozinka { get; set; }
    }
}