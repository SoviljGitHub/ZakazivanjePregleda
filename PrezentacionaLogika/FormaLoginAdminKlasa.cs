using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrezentacionaLogika
{
    public class FormaLoginAdminKlasa
    {
        public bool Login(string korisnickoIme, string sifra)
        {
            if (korisnickoIme == "admin22" && sifra == "medicplus")
                return true;
            else
                return false;
        }
    }
}
