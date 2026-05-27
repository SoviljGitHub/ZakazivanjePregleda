using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PoslovnaLogika
{
    public class TerminKlasa
    {
        public int LekarID { get; set; }
        public DateTime Datum { get; set; }
        public TimeSpan Vreme { get; set; }
        public bool ValidanTermin()
        {
            TimeSpan pocetak = new TimeSpan(8, 0, 0);
            TimeSpan kraj = new TimeSpan(20, 0, 0);

            return (Vreme >= pocetak && Vreme <= kraj);
        }
        public bool ValidanRazmak(TimeSpan drugoVreme)
        {
            return Math.Abs((Vreme - drugoVreme).TotalMinutes) >= 15;
        }


    }
}
