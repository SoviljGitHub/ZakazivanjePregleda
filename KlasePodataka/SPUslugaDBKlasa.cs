using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPUslugaDBKlasa
    {
        private string _stringKonekcije;

        public SPUslugaDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        // =========================
        // SVE USLUGE
        // =========================
        public DataSet DajSveUsluge()
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("DajSveUsluge", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;

            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            return ds;
        }

        // =========================
        // DODAVANJE
        // =========================
        public bool DodajUslugu(UslugaKlasa usluga)
        {
            int rezultat = 0;

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("DodajUslugu", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.Add("@Naziv", SqlDbType.NVarChar).Value = usluga.Naziv;
            komanda.Parameters.Add("@Trajanje", SqlDbType.Int).Value = usluga.Trajanje;
            komanda.Parameters.Add("@Cena", SqlDbType.Decimal).Value = usluga.Cena;

            rezultat = komanda.ExecuteNonQuery();

            konekcija.Close();
            konekcija.Dispose();

            return (rezultat > 0);
        }

        // =========================
        // BRISANJE
        // =========================
        public bool ObrisiUslugu(int id)
        {
            int rezultat = 0;

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("ObrisiUslugu", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.Add("@ID", SqlDbType.Int).Value = id;

            rezultat = komanda.ExecuteNonQuery();

            konekcija.Close();
            konekcija.Dispose();

            return (rezultat > 0);
        }

        // =========================
        // IZMENA
        // =========================
        public bool IzmeniUslugu(UslugaKlasa usluga)
        {
            int rezultat = 0;

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("IzmeniUslugu", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.Add("@ID", SqlDbType.Int).Value = usluga.ID;
            komanda.Parameters.Add("@Naziv", SqlDbType.NVarChar).Value = usluga.Naziv;
            komanda.Parameters.Add("@Trajanje", SqlDbType.Int).Value = usluga.Trajanje;
            komanda.Parameters.Add("@Cena", SqlDbType.Decimal).Value = usluga.Cena;

            rezultat = komanda.ExecuteNonQuery();

            konekcija.Close();
            konekcija.Dispose();

            return (rezultat > 0);
        }
    }
}
