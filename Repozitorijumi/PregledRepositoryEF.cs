using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka;
using Repozitorijumi; 


namespace Repozitorijumi
{
    public class PregledRepositoryEF : IPregledRepository
    {
        private AmbulantaDBEntities db = new AmbulantaDBEntities();

        public List<PregledKlasa> GetAll()
        {
            return db.Pregleds.Select(p => new PregledKlasa
            {
                ID = p.ID,
                PacijentID = p.PacijentID,
                LekarID = p.LekarID,
                DatumPregleda = p.DatumPregleda,
                VremePregleda = p.VremePregleda,
                TipPregleda = p.TipPregleda,
                Napomena = p.Napomena
            }).ToList();
        }
    }
}
