using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REST_1059_RUSU_ANA_IOANA
{
    public partial class FormDateClient : Form
    {
        private Asigurare _asigurareSelectata;
        public FormDateClient(Asigurare asigurare)
        {
            InitializeComponent();
            _asigurareSelectata = asigurare;
        }

        private void btnCatreForm3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("Va rugam sa completati campul Nume!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNume.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrenume.Text))
            {
                MessageBox.Show("Va rugam sa completati campul Prenume!", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenume.Focus();
                return;
            }
            //validare cnp ca nu a mers sa pun cu || for some reason
            if (string.IsNullOrWhiteSpace(txtCNP.Text))
            {
                MessageBox.Show("CNP invalid (camp necompletat)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCNP.Focus();
                return;
            }
            else if (txtCNP.Text.Length != 13)
            {
                MessageBox.Show("CNP invalid (trebuie sa aiba exact 13 cifre)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCNP.Focus();
                return;
            }
            else if (!txtCNP.Text.All(char.IsDigit))
            {
                MessageBox.Show("CNP invalid (contine litere sau alte caractere)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCNP.Focus();
                return;
            }
            //validare telefon
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Numar de telefon invalid (camp necompletat)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }
            else if (!txtTelefon.Text.StartsWith("07"))
            {
                MessageBox.Show("Numar de telefon invalid (trebuie sa inceapa cu 07)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }
            else if (!txtTelefon.Text.All(char.IsDigit))
            {
                MessageBox.Show("Numar de telefon invalid (contine litere sau alte caractere)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }
            else if (txtTelefon.Text.Length != 10)
            {
                MessageBox.Show("Numar de telefon invalid (trebuie sa aiba exact 10 cifre)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return;
            }
            //validare mail
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Adresa de e-mail invalida (camp necompletat)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            else if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Adresa de e-mail invalida (lipseste @)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            else if (!txtEmail.Text.Contains(".com") && !txtEmail.Text.Contains(".ro"))
            {
                MessageBox.Show("Adresa de e-mail invalida (trebuie sa se termine in .com sau .ro)", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            Client clientNou = new Client
            {
                Nume = txtNume.Text.Trim(),
                Prenume = txtPrenume.Text.Trim(),
                CNP = txtCNP.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };


            FormSumar form3 = new FormSumar(_asigurareSelectata, clientNou);
            form3.Show();
            this.Hide();
        }
    }
}
