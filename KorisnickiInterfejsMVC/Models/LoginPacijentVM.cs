using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace KorisnickiInterfejsMVC.Models
{
    public class LoginPacijentVM
    {
        [Required(ErrorMessage = "Broj kartice je obavezan")]
        [StringLength(20, ErrorMessage = "Max 20 karaktera")]
        public string BrojKartice { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Lozinka 4-50 karaktera")]
        public string Lozinka { get; set; }
    }
}