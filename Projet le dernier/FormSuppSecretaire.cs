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
    public partial class FormSuppSecretaire: Form
    {
        public FormSuppSecretaire()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;user id=root;password=;database=centremedicale;"; // adapte si besoin

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Veuillez entrer l'ID du patient à supprimer.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    int patientId = int.Parse(textBox1.Text); // récupérer l'id depuis TextBox

                    string query = "DELETE FROM secrétaire WHERE id_patient = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", patientId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("secretaire supprimé avec succès !");
                            textBox1.Clear(); // Effacer le TextBox après
                        }
                        else
                        {
                            MessageBox.Show("Aucun secretaire trouvé avec cet ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
    
}
