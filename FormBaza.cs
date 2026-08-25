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
    public partial class FormBaza : Form
    {
        public FormBaza()
        {
            InitializeComponent();
            IncarcaAsigurari();
        }
        private void IncarcaAsigurari()
        {
            List<Asigurare> listaAsigurari = new List<Asigurare>
            {
                new Asigurare { TipAsigurareId = 1, Denumire = "RCA Auto", Descriere = "Asigurare obligatorie", PretBaza = 800 },
                new Asigurare { TipAsigurareId = 2, Denumire = "CASCO", Descriere = "Asigurare facultativa", PretBaza = 2500 },
                new Asigurare { TipAsigurareId = 3, Denumire = "Asigurare de Viata", Descriere = "Protectie completa", PretBaza = 120 },
                new Asigurare { TipAsigurareId = 4, Denumire = "Asigurare Locuinta (PAD + Facultativă)", Descriere = "Protecție împotriva dezastrelor și daunelor", PretBaza = 500 },
                new Asigurare { TipAsigurareId = 5, Denumire = "Asigurare Medicala Privata", Descriere = "Acces la clinici și spitale private", PretBaza = 1800 },
                new Asigurare { TipAsigurareId = 6, Denumire = "Asigurare de Calatorie", Descriere = "Acoperire medicala si bagaje in strainatate", PretBaza = 60 },
                new Asigurare { TipAsigurareId = 7, Denumire = "Raspundere Civila Profesionala", Descriere = "Acoperire pentru erori profesionale", PretBaza = 1500 },
                new Asigurare { TipAsigurareId = 8, Denumire = "Asigurare Bunuri/Echipamente", Descriere = "Protectie pentru electronice si utilaje", PretBaza = 350 }
            };
            cmbAsigurari.DataSource = listaAsigurari;
        }
            private void button1_Click(object sender, EventArgs e)
        {
            if (cmbAsigurari.SelectedItem != null)
            {
                Asigurare asigurareSelectata = (Asigurare)cmbAsigurari.SelectedItem;

               
                FormDateClient form2 = new FormDateClient(asigurareSelectata);
                form2.Show();
                //this.Hide();
            }
            else
            {
                MessageBox.Show("Va rugam sa selectati o asigurare", "Atentie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void vizualizareClientiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormBD f = new FormBD();
            f.Show();
        }

        private void cmbAsigurari_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAsigurari.SelectedItem != null)
            {
                Asigurare asigurareSelectata = (Asigurare)cmbAsigurari.SelectedItem;

                lblAsig.Text = $"Pret de baza: {asigurareSelectata.PretBaza} RON";
            }
        }
    }
}
