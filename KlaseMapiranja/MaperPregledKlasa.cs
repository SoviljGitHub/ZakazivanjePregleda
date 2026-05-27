using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public class MaperPregledKlasa
    {
        public PregledKlasa Mapiraj(DataRow row)
        {
            PregledKlasa pregled = new PregledKlasa();

            pregled.ID = int.Parse(row["ID"].ToString());
            pregled.PacijentID = int.Parse(row["PacijentID"].ToString());
            pregled.LekarID = int.Parse(row["LekarID"].ToString());
            pregled.DatumPregleda = DateTime.Parse(row["DatumPregleda"].ToString());
            pregled.VremePregleda = TimeSpan.Parse(row["VremePregleda"].ToString());
            pregled.TipPregleda = row["TipPregleda"].ToString();
            pregled.Napomena = row["Napomena"].ToString();

            return pregled;
        }
    }
}
