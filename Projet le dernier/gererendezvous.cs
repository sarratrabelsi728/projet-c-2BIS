using MySql.Data.MySqlClient;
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
    public partial class gererendezvous: Form
    {
        public gererendezvous()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void button1_Click(object sender, EventArgs e)
        {
            // Récupération des valeurs saisies
            int idPatient = Convert.ToInt32(textBox1.Text.Trim()); // ID du patient
            int idMedecin = Convert.ToInt32(comboBox1.SelectedValue); // ID du médecin sélectionné
            DateTime dateRendezVous = dateTimePicker1.Value; // Date du rendez-vous

            // Requête pour ajouter un nouveau rendez-vous
            string query = @"INSERT INTO RendezVous (IdPatient, IdMedecin, DateRendezVous, Statut) 
                             VALUES (@IdPatient, @IdMedecin, @DateRendezVous, @Statut)";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdPatient", idPatient);
                    cmd.Parameters.AddWithValue("@IdMedecin", idMedecin);
                    cmd.Parameters.AddWithValue("@DateRendezVous", dateRendezVous);
                    cmd.Parameters.AddWithValue("@Statut", "En attente"); // Par défaut, le statut est "En attente"

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Rendez-vous ajouté avec succès!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }
             private void GestionRendezVous_Load(object sender, EventArgs e)
        {
            LoadMedecins();
        }
        private void LoadMedecins()
        {
            string query = "SELECT id, NomPrenom FROM Medecins";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "Nom";
                    comboBox1.ValueMember = "Id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void gererendezvous_Load(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    // Requête pour récupérer l'id et le nom/prénom du médecin
                    string query = "SELECT id, CONCAT(NomPrenom,  ' - ', spécialité)AS NomPrenomSpecialite FROM medecins";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Lier les données au ComboBox
                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "NomPrenomSpecialite";  // Affichage du NomPrenom
                    comboBox1.ValueMember = "id_medecin";   // Valeur associée à l'id_medecin
                    comboBox1.SelectedIndex = -1;  // Rien sélectionné par défaut
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des médecins : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
