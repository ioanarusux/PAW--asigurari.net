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
    public partial class FormEditare : Form
    {
        private int _idSelectat;
        public FormEditare(int id, string nume, string prenume, string cnp, string telefon, string email)
        {
            InitializeComponent();
            _idSelectat = id;
            txtNume.Text = nume;
            txtPrenume.Text = prenume;
            txtCNP.Text = cnp;
            txtTelefon.Text = telefon;
            txtEmail.Text = email;
        }

        private void btnSalveazaEdit_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\AsigurariDB.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE ClientiPolite SET Nume = @nume, Prenume = @prenume, CNP = @cnp, Telefon = @telefon, Email = @email WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@nume", txtNume.Text.Trim());
                    cmd.Parameters.AddWithValue("@prenume", txtPrenume.Text.Trim());
                    cmd.Parameters.AddWithValue("@cnp", txtCNP.Text.Trim());
                    cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", _idSelectat);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
