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
    public partial class dispomed: Form
    {
        public dispomed()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void dispomed_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    string query = @"SELECT 
                                        m.NomPrenom AS 'NomPrenom',
                                        m.spécialité AS specialite ,
                                        d.jour_semaine AS 'Jour',
                                        d.heure_debut AS 'Heure Début',
                                        d.heure_fin AS 'Heure Fin'
                                     FROM medecins m
                                     JOIN Disponibilites d ON m.id = d.id_medecin
                                     ORDER BY m.NomPrenom, d.jour_semaine, d.heure_debut";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}
