using System;
using System.ComponentModel.DataAnnotations;

namespace KorisnickiInterfejsMVC.Models
{
    public class RegistracijaPacijentVM
    {
        [Required(ErrorMessage = "Ime je obavezno")]
        [StringLength(50, ErrorMessage = "Ime može imati najviše 50 karaktera")]
        public string Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        [StringLength(50, ErrorMessage = "Prezime može imati najviše 50 karaktera")]
        public string Prezime { get; set; }

        [Required(ErrorMessage = "Datum rođenja je obavezan")]
        [DataType(DataType.Date)]
        public DateTime DatumRodjenja { get; set; }

        [Required(ErrorMessage = "Telefon je obavezan")]
        [RegularExpression(@"^[0-9]{9,10}$", ErrorMessage = "Telefon mora imati 9 ili 10 cifara")]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Broj kartice je obavezan")]
        [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "Broj kartice mora imati tačno 11 cifara")]
        public string BrojKartice { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Lozinka mora imati minimum 5 karaktera")]
        public string Lozinka { get; set; }
    }
}