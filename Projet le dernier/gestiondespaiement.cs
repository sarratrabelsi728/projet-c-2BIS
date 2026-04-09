using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; 

namespace Projet_le_dernier
{
    public partial class gestiondespaiement: Form
    {
        public gestiondespaiement()
        {
            InitializeComponent();
            ChargerMethodesPaiement();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";


        private void ChargerMethodesPaiement()
        {
            comboBox1.Items.Add("Espèces");
            comboBox1.Items.Add("Carte Bancaire");
            comboBox1.Items.Add("Assurance");
            comboBox1.SelectedIndex = 0; // Sélectionne le premier par défaut
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string nomPatient = textBox1.Text.Trim();
            decimal montant;
            string methodePaiement = comboBox1.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(nomPatient) || !decimal.TryParse(textBox2.Text, out montant))
            {
                MessageBox.Show("Veuillez entrer un nom valide et un montant numérique.");
                return;
            }

            EnregistrerPaiement(nomPatient, montant, methodePaiement);
        }
        private void EnregistrerPaiement(string nomPatient, decimal montant, string methodePaiement)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string insertQuery = @"INSERT INTO paiements (nom_patient, montant, methode_paiement, date_paiement)
                                           VALUES (@NomPatient, @Montant, @MethodePaiement, NOW())";

                    MySqlCommand cmd = new MySqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@NomPatient", nomPatient);
                    cmd.Parameters.AddWithValue("@Montant", montant);
                    cmd.Parameters.AddWithValue("@MethodePaiement", methodePaiement);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Paiement enregistré avec succès !");
                    ViderChamps();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message);
                }
            }
        }
        private void ViderChamps()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = 0;
        }
    }
}
