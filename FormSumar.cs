using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REST_1059_RUSU_ANA_IOANA
{
    public partial class FormSumar : Form
    {
        private Asigurare _asigurareSelectata;
        private Client _clientCurent;
        public FormSumar(Asigurare asigurare, Client client)
        {
            InitializeComponent();
            _asigurareSelectata = asigurare;
            _clientCurent = client;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            lblSumarClient.Text = $"Nume: {_clientCurent.Nume}\n" +
                      $"Prenume: {_clientCurent.Prenume}\n" +
                      $"CNP: {_clientCurent.CNP}\n" +
                      $"Telefon: {_clientCurent.Telefon}\n" +
                      $"Email: {_clientCurent.Email}";
            lblSumarAsigurare.Text = $"Tip: {_asigurareSelectata.Denumire}\nPret de baza: {_asigurareSelectata.PretBaza} RON";
            cmbPerioada.Items.Add("6 Luni");
            cmbPerioada.Items.Add("12 Luni");
            cmbPerioada.SelectedIndex = 1;
            dtpDataStart.MinDate = DateTime.Now;
            ActualizeazaPretFinal();
        }
        
        private void ActualizeazaPretFinal()
        {
            decimal pret = _asigurareSelectata.PretBaza;
            if (cmbPerioada.SelectedItem.ToString() == "6 Luni")
            {
                pret = _asigurareSelectata.PretBaza * 0.9m;
                lblTotalPlata.Text = $"{pret} RON";
            } else if (cmbPerioada.SelectedItem.ToString() == "12 Luni")
            {
                pret = _asigurareSelectata.PretBaza;
                lblTotalPlata.Text = $"{pret} RON";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime dataInceput = dtpDataStart.Value;
            DateTime dataExpirare = cmbPerioada.SelectedItem.ToString() == "12 Luni"
                                    ? dataInceput.AddYears(1)
                                    : dataInceput.AddMonths(6);

            decimal pretCalculat = cmbPerioada.SelectedItem.ToString() == "12 Luni"
                                   ? _asigurareSelectata.PretBaza
                                   : _asigurareSelectata.PretBaza * 0.6m;

            PolitaAsigurare politaNoua = new PolitaAsigurare
            {
                PolitaId = new Random().Next(1000, 9999),
                ClientId = _clientCurent.ClientId,
                TipAsigurareId = _asigurareSelectata.TipAsigurareId,

                DataStart = dataInceput,
                DataExpirare = dataExpirare,
                PretFinal = pretCalculat,

                Status = StatusPolita.Activa
            };
                if (politaNoua.EsteValabila())
                {
                    string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AsigurariDB.mdf;Integrated Security=True";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                    string query = "INSERT INTO ClientiPolite (Nume, Prenume, CNP, Telefon, Email, TipAsigurare, DataStart, DataExpirare, PretFinal) " +
           "VALUES (@Nume, @Prenume, @CNP, @Telefon, @Email, @TipAsig, @Start, @Expirare, @Pret)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nume", _clientCurent.Nume);
                        cmd.Parameters.AddWithValue("@Prenume", _clientCurent.Prenume);
                        cmd.Parameters.AddWithValue("@CNP", _clientCurent.CNP);
                        cmd.Parameters.AddWithValue("@Telefon", _clientCurent.Telefon);
                        cmd.Parameters.AddWithValue("@Email", _clientCurent.Email); // Am adăugat Email-ul
                        cmd.Parameters.AddWithValue("@TipAsig", _asigurareSelectata.Denumire);
                        cmd.Parameters.AddWithValue("@Start", politaNoua.DataStart);
                        cmd.Parameters.AddWithValue("@Expirare", politaNoua.DataExpirare);
                        cmd.Parameters.AddWithValue("@Pret", politaNoua.PretFinal);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                    MessageBox.Show(
                    $"Polița #{politaNoua.PolitaId} a fost emisă cu succes!\n\n" +
                    $"Client: {_clientCurent.NumeComplet}\n" +
                    $"Asigurare: {_asigurareSelectata.Denumire}\n" +
                    $"Valabilitate: {politaNoua.DataStart.ToShortDateString()} - {politaNoua.DataExpirare.ToShortDateString()}\n" +
                    $"Preț plătit: {politaNoua.PretFinal} RON",
                    "Confirmare Emitere",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Datele introduse sunt invalide. Polița nu s-a putut emite.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        private void cmbPerioada_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizeazaPretFinal();
        }

        private void btnPagPrincipala_Click(object sender, EventArgs e)
        {
            FormBaza formPrincipal = (FormBaza)Application.OpenForms["Form1"];
           
            if (formPrincipal != null)
            {
                formPrincipal.Show();
            }

            this.Close();
        }
    }
}
