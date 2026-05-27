using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class SPPregledDBKlasa
    {
        private string _stringKonekcije;

        public SPPregledDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        // =========================
        // SVI PREGLEDI JEDNOG PACIJENTA
        // =========================
        public DataSet DajPregledePacijenta(int pacijentID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledePacijenta", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@PacijentID", SqlDbType.Int).Value = pacijentID;

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = komanda;

                adapter.Fill(ds);
            }

            return ds;
        }
        // =========================
        // SVI PREGLEDI JEDNOG LEKARA
        // =========================
        public DataSet DajPregledePacijentaZaLekara(int lekarID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledePacijentaZaLekara", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@LekarID", SqlDbType.Int).Value = lekarID;

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = komanda;

                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // SVI PREGLEDI ZA ADMINA
        // =========================
        public DataSet DajPregledeZaAdmina()
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledeZaAdmina", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // SVI PREGLEDI ZA ADMINA PO LEKARU
        // =========================
        public DataSet DajPregledePoLekaru(int lekarID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledePoLekaru", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@LekarID", SqlDbType.Int).Value = lekarID;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // SVI PREGLEDI ZA ADMINA PO PACIJENTU
        // =========================
        public DataSet DajPregledePoPacijentu(int pacijentID)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledePoPacijentu", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@PacijentID", SqlDbType.Int).Value = pacijentID;

                SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // SVI PREGLEDI JEDNOG LEKARA PO DATUMU
        // =========================
        public DataSet DajPregledeLekaraPoDatumu(int lekarID, DateTime datum)
        {
            DataSet ds = new DataSet();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("DajPregledeLekaraPoDatumu", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@LekarID", SqlDbType.Int).Value = lekarID;
                komanda.Parameters.Add("@Datum", SqlDbType.Date).Value = datum;

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = komanda;

                adapter.Fill(ds);
            }

            return ds;
        }

        // =========================
        // PROVERA TERMINA
        // =========================
        public int ProveraTermina(int lekarID, DateTime datum, TimeSpan vreme)
        {
            int ukupno = 0;

            DataSet ds = new DataSet();

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("ProveraTermina", konekcija);
            komanda.CommandType = CommandType.StoredProcedure;

            komanda.Parameters.Add("@LekarID", SqlDbType.Int).Value = lekarID;
            komanda.Parameters.Add("@Datum", SqlDbType.Date).Value = datum;
            komanda.Parameters.Add("@Vreme", SqlDbType.Time).Value = vreme;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = komanda;

            adapter.Fill(ds);

            konekcija.Close();
            konekcija.Dispose();

            ukupno = int.Parse(ds.Tables[0].Rows[0][0].ToString());

            return ukupno;
        }

        // =========================
        // DODAVANJE
        // =========================
        public int DodajPregled(PregledKlasa pregled)
        {
            int pregledID = 0;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                using (SqlCommand komanda = new SqlCommand("DodajPregled", konekcija))
                {
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.Add("@PacijentID", SqlDbType.Int).Value = pregled.PacijentID;
                    komanda.Parameters.Add("@LekarID", SqlDbType.Int).Value = pregled.LekarID;
                    komanda.Parameters.Add("@Datum", SqlDbType.Date).Value = pregled.DatumPregleda;
                    komanda.Parameters.Add("@Vreme", SqlDbType.Time).Value = pregled.VremePregleda;
                    komanda.Parameters.Add("@Tip", SqlDbType.NVarChar, 50).Value = pregled.TipPregleda;

                    komanda.Parameters.Add("@Napomena", SqlDbType.NVarChar, 200).Value =
                        string.IsNullOrEmpty(pregled.Napomena)
                        ? (object)DBNull.Value
                        : pregled.Napomena;

                    object rezultat = komanda.ExecuteScalar();

                    if (rezultat != null)
                    {
                        pregledID = Convert.ToInt32(rezultat);
                    }
                }
            }

            return pregledID;
        }

        // =========================
        // kada se dodaje pregled sa više usluga, prvo se doda pregled, a zatim se poziva ova metoda za svaku dodatnu uslugu
        // =========================
        public void DodajStavku(int pregledID, int uslugaID)
        {
            using (SqlConnection conn = new SqlConnection(_stringKonekcije)) 
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("DodajStavkuPregleda", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PregledID", pregledID);
                cmd.Parameters.AddWithValue("@UslugaID", uslugaID);

                cmd.ExecuteNonQuery();
            }
        }

        // =========================
        // BRISANJE
        // =========================
        public bool ObrisiPregled(int id)
        {
            int rezultat = 0;

            SqlConnection konekcija = new SqlConnection(_stringKonekcije);
            konekcija.Open();

            SqlCommand komanda = new SqlCommand("ObrisiPregled", konekcija);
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
        public bool IzmeniPregled(PregledKlasa pregled)
        {
            int rezultat = 0;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                konekcija.Open();

                SqlCommand komanda = new SqlCommand("IzmeniPregled", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.Add("@ID", SqlDbType.Int).Value = pregled.ID;
                komanda.Parameters.Add("@Datum", SqlDbType.Date).Value = pregled.DatumPregleda;
                komanda.Parameters.Add("@Vreme", SqlDbType.Time).Value = pregled.VremePregleda;
                komanda.Parameters.Add("@Tip", SqlDbType.NVarChar).Value = pregled.TipPregleda;
                komanda.Parameters.Add("@Napomena", SqlDbType.NVarChar).Value = pregled.Napomena;

                rezultat = komanda.ExecuteNonQuery();
            }

            return (rezultat > 0);
        }

        // =========================
        // stampanje osnovnih informacija o pregledu 
        // =========================
        public DataRow StampajPregledMaster(int id)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("StampajPregledMaster", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PregledID", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt.Rows[0];
        }

        // =========================
        // stampanje svih usluga jednog pregleda
        // =========================
        public DataTable StampajPregledUsluge(int id)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("StampajPregledUsluge", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PregledID", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }

        // =========================
        // TRANSAKCIJA - DODAVANJE PREGLEDA SA VIŠE USLUGA
        // =========================
        public bool DodajPregledSaStavkama(PregledKlasa pregled, List<int> uslugaIDs)
        {
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                conn.Open();

                SqlTransaction trans = conn.BeginTransaction();

                try
                {
             
                    SqlCommand cmd = new SqlCommand("DodajPregled", conn, trans);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PacijentID", pregled.PacijentID);
                    cmd.Parameters.AddWithValue("@LekarID", pregled.LekarID);
                    cmd.Parameters.AddWithValue("@Datum", pregled.DatumPregleda);
                    cmd.Parameters.AddWithValue("@Vreme", pregled.VremePregleda);
                    cmd.Parameters.AddWithValue("@Tip", pregled.TipPregleda);
                    cmd.Parameters.AddWithValue("@Napomena", pregled.Napomena);

                    int pregledID = Convert.ToInt32(cmd.ExecuteScalar());

                    foreach (var uslugaID in uslugaIDs)
                    {
                        SqlCommand cmd2 = new SqlCommand("DodajStavkuPregleda", conn, trans);
                        cmd2.CommandType = CommandType.StoredProcedure;

                        cmd2.Parameters.AddWithValue("@PregledID", pregledID);
                        cmd2.Parameters.AddWithValue("@UslugaID", uslugaID);

                        cmd2.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch
                {
                    trans.Rollback();
                    return false;
                }
            }
        }
    }
}
