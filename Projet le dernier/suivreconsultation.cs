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
    public partial class suivreconsultation : Form
    {
        public suivreconsultation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
                int idRecherche;

                if (int.TryParse(textBox1.Text.Trim(), out idRecherche)) // Vérifie si l'ID entré est valide
                {
                    string query = @"SELECT 
                            c.date_consultation AS 'Date',
                            p.NOMpRENOM AS 'Nom Patient',
                            c.diagnostic AS 'Diagnostic',
                            c.traitement AS 'Traitement'
                         FROM consultations c
                         JOIN patient p ON c.id_patient = p.id
                         WHERE c.id_medecin = @id
                         ORDER BY c.date_consultation DESC"; // Affiche toutes les consultations du médecin

                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", idRecherche); // Passe l'ID du médecin à la requête

                            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dataGridView1.DataSource = dt; // Affiche les résultats dans le DataGridView
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur : " + ex.Message); // Gère les erreurs
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez entrer un ID valide."); // Message d'erreur si l'ID n'est pas valide
                }
            }
        }
    }
}