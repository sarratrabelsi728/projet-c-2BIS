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
    public partial class consulteDossier: Form
    {
        public consulteDossier()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void consulteDossier_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    string query = "SELECT dm.description, dm.date_creation " +
                                   "FROM dossiers_medicaux dm " +
                                   "JOIN reservation r ON dm.id_patient = r.id_reservation " +
                                   "WHERE r.nom_patient = @NomPatient AND r.prenom_patient = @PrenomPatient";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NomPatient", textBox1.Text);
                        command.Parameters.AddWithValue("@PrenomPatient", textBox2.Text);

                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                richTextBox2.Text = reader["description"].ToString();
                                textBox3.Text = Convert.ToDateTime(reader["date_creation"]).ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                MessageBox.Show("Aucun dossier trouvé pour ce patient.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la consultation du dossier : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
