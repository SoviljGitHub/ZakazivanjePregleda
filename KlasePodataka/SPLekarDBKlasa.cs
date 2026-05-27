using System;
using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPLekarDBKlasa
    {
        private string _stringKonekcije;

        public SPLekarDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        // =========================
        // SVI LEKARI
        // =========================
        public DataSet DajSveLekare()
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajSveLekare", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // Lekari za DropDownList
        // =========================
        public DataSet DajLekareZaDDL()
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajLekareZaDDL", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // DODAVANJE
        // =========================
        public bool DodajLekara(LekarKlasa lekar)
        {
            int rezultat;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DodajLekara", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@Ime", SqlDbType.NVarChar).Value = lekar.Ime;
                komanda.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value = lekar.Prezime;
                komanda.Parameters.Add("@Specijalizacija", SqlDbType.NVarChar).Value = lekar.Specijalizacija;
                komanda.Parameters.Add("@BrojLicence", SqlDbType.NVarChar).Value = lekar.BrojLicence;

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }

        // =========================
        // REGISTRACIJA LEKARA
        // =========================
        public bool RegistrujLekara(string brojLicence, string korisnickoIme, string lozinka)
        {
            int rezultat;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("RegistrujLekara", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@BrojLicence", brojLicence);
                komanda.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                komanda.Parameters.AddWithValue("@Lozinka", lozinka);

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }


        // =========================
        // BRISANJE
        // =========================
        public bool ObrisiLekara(int id)
        {
            int rezultat;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("ObrisiLekara", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }

        // =========================
        // IZMENA
        // =========================
        public bool IzmeniLekara(LekarKlasa lekar)
        {
            int rezultat;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("IzmeniLekara", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@ID", SqlDbType.Int).Value = lekar.ID;
                komanda.Parameters.Add("@Ime", SqlDbType.NVarChar).Value = lekar.Ime;
                komanda.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value = lekar.Prezime;
                komanda.Parameters.Add("@Specijalizacija", SqlDbType.NVarChar).Value = lekar.Specijalizacija;
                komanda.Parameters.Add("@BrojLicence", SqlDbType.NVarChar).Value = lekar.BrojLicence;

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }

        // =========================
        // LOGIN LEKARA 
        // =========================
        public DataRow LoginLekar(string korisnickoIme, string lozinka)
        {
            DataTable dt = new DataTable();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("LoginLekar", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                komanda.Parameters.AddWithValue("@Lozinka", lozinka);

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(dt);
            }

            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            else
                return null;
        }
    }
}