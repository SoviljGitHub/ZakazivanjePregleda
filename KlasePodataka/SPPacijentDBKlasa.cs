using System;
using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPPacijentDBKlasa
    {
        private string _stringKonekcije;

        public SPPacijentDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        // =========================
        // SVI PACIJENTI
        // =========================
        public DataSet DajSvePacijente()
        {
            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("DajSvePacijente", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adapter = new SqlDataAdapter(komanda);
            adapter.Fill(ds);

            konekcija.Close();

            return ds;
        }

        // =========================
        // Pacijenti za DropDownList
        // =========================
        public DataSet DajPacijenteZaDDL()
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPacijenteZaDDL", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // DODAVANJE
        // =========================
        public bool DodajPacijenta(PacijentKlasa pacijent)
        {
            int rezultat;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DodajPacijenta", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@Ime", SqlDbType.NVarChar).Value = pacijent.Ime;
                komanda.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value = pacijent.Prezime;
                komanda.Parameters.Add("@DatumRodjenja", SqlDbType.Date).Value = pacijent.DatumRodjenja;
                komanda.Parameters.Add("@Telefon", SqlDbType.NVarChar).Value = pacijent.Telefon;
                komanda.Parameters.Add("@Email", SqlDbType.NVarChar).Value = pacijent.Email;
                komanda.Parameters.Add("@BrojKartice", SqlDbType.NVarChar).Value = pacijent.BrojKartice;
                komanda.Parameters.Add("@Lozinka", SqlDbType.NVarChar).Value = pacijent.Lozinka;

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }

        // =========================
        // LOGIN PACIJENTA
        // =========================
        public bool LoginPacijent(string brojKartice, string lozinka)
        {
            int broj = 0;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("LoginPacijent", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@BrojKartice", brojKartice);
                komanda.Parameters.AddWithValue("@Lozinka", lozinka);

                broj = (int)komanda.ExecuteScalar();
            }

            return (broj > 0);
        }

        // =========================
        // PROVERI STA JE OVO?! NEMA U SP
        // =========================
        public PacijentKlasa DajPacijentaZaLogin(string brojKartice, string lozinka)
        {
            PacijentKlasa pacijent = null;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand(
                    "SELECT ID, Ime, Prezime, BrojKartice, Lozinka FROM Pacijent WHERE BrojKartice=@bk AND Lozinka=@loz",
                    konekcija);

                komanda.Parameters.AddWithValue("@bk", brojKartice);
                komanda.Parameters.AddWithValue("@loz", lozinka);

                SqlDataReader reader = komanda.ExecuteReader();

                if (reader.Read())
                {
                    pacijent = new PacijentKlasa()
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        Ime = reader["Ime"].ToString(),
                        Prezime = reader["Prezime"].ToString(),
                        BrojKartice = reader["BrojKartice"].ToString(),
                        Lozinka = reader["Lozinka"].ToString()
                    };
                }
            }

            return pacijent;
        }

    }
}