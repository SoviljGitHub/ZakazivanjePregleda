using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace Servisi
{
    public class OgranicenjaServis
    {
        private dynamic ucitaj()
        {
            string putanja = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "ogranicenja.json"
            );

            string json = File.ReadAllText(putanja);
            return JsonConvert.DeserializeObject(json);
        }

        public int DajMaxBrojTermina()
        {
            var obj = ucitaj();
            return (int)obj.maxTermina;
        }

        public TimeSpan DajPocetakRadnogVremena()
        {
            var obj = ucitaj();
            return TimeSpan.Parse(obj.pocetakRadnogVremena.ToString());
        }

        public TimeSpan DajKrajRadnogVremena()
        {
            var obj = ucitaj();
            return TimeSpan.Parse(obj.krajRadnogVremena.ToString());
        }
    }
}
