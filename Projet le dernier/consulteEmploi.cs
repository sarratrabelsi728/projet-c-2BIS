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
    public partial class consulteEmploi: Form
    {
        public consulteEmploi()
        {
            InitializeComponent();
        }

        private void consulteEmploi_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            string idMedecin = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(idMedecin))
            {
                MessageBox.Show("Veuillez entrer l'ID du médecin.");
                return;
            }

            string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
            string query = @"SELECT 
                        m.NomPrenom AS 'Nom',
                        m.spécialité AS 'Spécialité',
                        e.jour_semaine AS 'Jour',
                        e.heure_debut AS 'Heure Début',
                        e.heure_fin AS 'Heure Fin',
                        e.salle AS 'salle'
                     FROM medecins m
                     JOIN emploisdutemps e ON m.id = e.id_medecin
                     WHERE m.id = @idMedecin
                     ORDER BY e.jour_semaine, e.heure_debut";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idMedecin", idMedecin);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("Aucune disponibilité trouvée pour ce médecin.");
                    }

                    dataGridView1.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }
    }
}
