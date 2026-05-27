using System;
using System.Collections.Generic;
using System.Data;
using DBUtils;
using KlasePodataka;

namespace Repozitorijumi
{
    public class PregledRepositoryTabela : TabelaKlasa, IPregledRepository
    {
        public PregledRepositoryTabela(string konekcija)
            : base(new KonekcijaKlasa(konekcija), "Pregled")
        {
        }

        public List<PregledKlasa> GetAll()
        {
            List<PregledKlasa> lista = new List<PregledKlasa>();

            DataSet ds = DajPodatke("SELECT * FROM Pregled");
            DataTable dt = ds.Tables[0];

            foreach (DataRow dr in dt.Rows)
            {
                lista.Add(new PregledKlasa
                {
                    ID = Convert.ToInt32(dr["ID"]),
                    PacijentID = Convert.ToInt32(dr["PacijentID"]),
                    LekarID = Convert.ToInt32(dr["LekarID"]),
                    DatumPregleda = Convert.ToDateTime(dr["DatumPregleda"]),
                    VremePregleda = (TimeSpan)dr["VremePregleda"],
                    TipPregleda = dr["TipPregleda"].ToString(),
                    Napomena = dr["Napomena"].ToString()
                });
            }

            return lista;
        }
    }
}