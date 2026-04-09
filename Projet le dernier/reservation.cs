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
    public partial class reservation: Form
    {
        public reservation()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = "INSERT INTO reservation (nom_patient, prenom_patient, date_rdv, heure_rdv) " +
                                   "VALUES (@NomPatient, @PrenomPatient, @DateRdv, @HeureRdv)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Ajout des paramètres à la commande
                        command.Parameters.AddWithValue("@NomPatient", textBox1.Text);
                        command.Parameters.AddWithValue("@PrenomPatient", textBox2.Text);
                        command.Parameters.AddWithValue("@DateRdv", dateTimePicker1.Value.Date); // Date de RDV
                        command.Parameters.AddWithValue("@HeureRdv", dateTimePicker2.Value.ToString("HH:mm:ss")); // Heure de RDV
      

                        connection.Open();
                        command.ExecuteNonQuery();

                        // Message de succès
                        MessageBox.Show("Consultation prise avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Notification système
                        notifyIcon1.BalloonTipTitle = "Consultation Confirmée";
                        notifyIcon1.BalloonTipText = "Votre consultation a été prise en compte avec succès.";
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                        notifyIcon1.ShowBalloonTip(3000); // Afficher la notification pendant 3 secondes
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la réservation : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void reservation_Load(object sender, EventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
    }
}
