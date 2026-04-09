using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_le_dernier
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }
        string role;
        private void AdminForm_Load(object sender, EventArgs e)
        {
            List<string> roles = new List<string> { "Admin", "Médecin", "Patient", "Secrétaire" };

            comboBox1.Items.AddRange(roles.ToArray());
            comboBox2.Items.AddRange(roles.ToArray());
            comboBox3.Items.AddRange(roles.ToArray());
            comboBox4.Items.Add("Suivi des Consultations");
            comboBox4.Items.Add("Analyse Médicale");
            comboBox4.Items.Add("Exporter Données");

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            role = comboBox1.SelectedItem.ToString();
            if (comboBox1.SelectedItem == null) return;
            switch (role)
            {
                case "Admin":
                    FormAjoutAdmin fAdmin = new FormAjoutAdmin();
                    fAdmin.ShowDialog();
                    break;

                case "Médecin":
                    FormAjoutMedecin fMed = new FormAjoutMedecin();
                    fMed.ShowDialog();
                    break;

                case "Patient":
                    FormAjoutPatient fPat = new FormAjoutPatient();
                    fPat.ShowDialog();
                    break;

                case "Secrétaire":
                    FormAjoutSecretaire fSec = new FormAjoutSecretaire();
                    fSec.ShowDialog();
                    break;
            }
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null) return;
            role = comboBox2.SelectedItem.ToString();

            switch (role)
            {
                case "Admin":
                    FormModifAdmin fAdmin = new FormModifAdmin();
                    fAdmin.ShowDialog();
                    break;

                case "Médecin":
                    FormModifMedecin fMed = new FormModifMedecin();
                    fMed.ShowDialog();
                    break;

                case "Patient":
                    FormModifPatient fPat = new FormModifPatient();
                    fPat.ShowDialog();
                    break;

                case "Secrétaire":
                    FormModifSecretaire fSec = new FormModifSecretaire();
                    fSec.ShowDialog();
                    break;
            }
           
        }


        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            role = comboBox3.SelectedItem.ToString();
            if (comboBox3.SelectedItem == null) return;
            switch (role)
            {
                case "Admin":
                    FormSuppAdmin fAdmin = new FormSuppAdmin();
                    fAdmin.ShowDialog();
                    break;

                case "Médecin":
                    FormSuppMedecin fMed = new FormSuppMedecin();
                    fMed.ShowDialog();
                    break;

                case "Patient":
                    FormSuppPatient fPat = new FormSuppPatient();
                    fPat.ShowDialog();
                    break;

                case "Secrétaire":
                    FormSuppSecretaire fSec = new FormSuppSecretaire();
                    fSec.ShowDialog();
                    break;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dispomed dispo = new dispomed();
            dispo.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           generefacturepdf gf = new generefacturepdf();
            gf.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            gestiondespaiement gp = new gestiondespaiement();
            gp.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tableaudebord tb = new tableaudebord();
            tb.ShowDialog();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox4.SelectedItem == null) return;

            string choix = comboBox4.SelectedItem.ToString();

            if (choix == "Suivi des Consultations")
            {
                suivie_consultation sc = new suivie_consultation();
                sc.Show();
            }
            else if (choix == "Analyse Médicale")
            {
                Analysetendance an = new Analysetendance();
                an.Show();
            }
            else if (choix == "Exporter Données")
            {
                exporterdonnees ed = new exporterdonnees();
                ed.Show();
            }
        }

    }
}
    
