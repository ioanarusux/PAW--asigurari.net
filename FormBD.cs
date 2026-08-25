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
    public partial class FormBD : Form
    {
        public FormBD()
        {
            InitializeComponent();
            ConfigurareListView();
            IncarcaDateDinBaza();
        }

        private void ConfigurareListView()
        {
            this.Text = "Registru Polite Emise";

            lstClienti.View = View.Details;
            lstClienti.FullRowSelect = true;
            lstClienti.GridLines = true;

            lstClienti.Columns.Clear();

            lstClienti.Columns.Clear();
            lstClienti.Columns.Add("ID", 40);
            lstClienti.Columns.Add("Nume", 100);
            lstClienti.Columns.Add("Prenume", 100);
            lstClienti.Columns.Add("CNP", 120);
            lstClienti.Columns.Add("Telefon", 100);
            lstClienti.Columns.Add("Email", 140);
            lstClienti.Columns.Add("Asigurare", 100);
            lstClienti.Columns.Add("Data Start", 80);
            lstClienti.Columns.Add("Data Expirare", 80);
            lstClienti.Columns.Add("Pret (RON)", 70);
        }

        private void IncarcaDateDinBaza()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AsigurariDB.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Nume, Prenume, CNP, Telefon, Email, TipAsigurare, DataStart, DataExpirare, PretFinal FROM ClientiPolite";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = cmd.ExecuteReader();

                        lstClienti.Items.Clear(); 

                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["Id"].ToString());
                            item.SubItems.Add(reader["Nume"].ToString());
                            item.SubItems.Add(reader["Prenume"].ToString());
                            item.SubItems.Add(reader["CNP"].ToString());
                            item.SubItems.Add(reader["Telefon"].ToString());
                            item.SubItems.Add(reader["Email"].ToString());
                            item.SubItems.Add(reader["TipAsigurare"].ToString());
                            item.SubItems.Add(Convert.ToDateTime(reader["DataStart"]).ToShortDateString());
                            item.SubItems.Add(Convert.ToDateTime(reader["DataExpirare"]).ToShortDateString());
                            item.SubItems.Add(reader["PretFinal"].ToString());

                            lstClienti.Items.Add(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Eroare la incarcarea datelor: " + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (lstClienti.SelectedItems.Count == 0)
            {
                MessageBox.Show("Va rugam sa selectati o polita din lista pentru a o sterge!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idSelectat = lstClienti.SelectedItems[0].Text;
            string numeClient = lstClienti.SelectedItems[0].SubItems[1].Text;

            DialogResult raspuns = MessageBox.Show($"Sigur doriti sa stergeti polita clientului {numeClient} (ID: {idSelectat})?", "Confirmare stergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (raspuns == DialogResult.Yes)
            {
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AsigurariDB.mdf;Integrated Security=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ClientiPolite WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", int.Parse(idSelectat));

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                IncarcaDateDinBaza();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstClienti.SelectedItems.Count == 0)
            {
                MessageBox.Show("\"Va rugam sa selectati un client din lista pentru editare!", "Atenție", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem randSelectat = lstClienti.SelectedItems[0];

            int id = int.Parse(randSelectat.Text);
            string nume = randSelectat.SubItems[1].Text;
            string prenume = randSelectat.SubItems[2].Text;
            string cnp = randSelectat.SubItems[3].Text;
            string telefon = randSelectat.SubItems[4].Text;
            string email = randSelectat.SubItems[5].Text;

            FormEditare fereastraEditare = new FormEditare(id, nume, prenume, cnp, telefon, email);

            if (fereastraEditare.ShowDialog() == DialogResult.OK)
            {
                IncarcaDateDinBaza();
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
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
