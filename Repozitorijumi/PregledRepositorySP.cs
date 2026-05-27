using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KlasePodataka;

namespace Repozitorijumi
{
    public class PregledRepositorySP : IPregledRepository
    {
        private string _konekcija;

        public PregledRepositorySP(string konekcija)
        {
            _konekcija = konekcija;
        }

        public List<PregledKlasa> GetAll()
        {
            var db = new SPPregledDBKlasa(_konekcija);
            var ds = db.DajPregledeZaAdmina();

            List<PregledKlasa> lista = new List<PregledKlasa>();

            foreach (DataRow r in ds.Tables[0].Rows)
            {
                lista.Add(new PregledKlasa
                {
                    ID = (int)r["ID"],
                    PacijentID = (int)r["PacijentID"],
                    LekarID = (int)r["LekarID"],
                    DatumPregleda = (DateTime)r["DatumPregleda"],
                    VremePregleda = (TimeSpan)r["VremePregleda"],
                    TipPregleda = r["TipPregleda"].ToString(),
                    Napomena = r["Napomena"].ToString()
                });
            }

            return lista;
        }
    }
}
