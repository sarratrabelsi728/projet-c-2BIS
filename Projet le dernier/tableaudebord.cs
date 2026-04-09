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
    public partial class tableaudebord: Form
    {
        public tableaudebord()
        {
            InitializeComponent();
        }
         string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChargerPaiements();
        }
        private void ChargerPaiements()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT 
                                        nom_patient AS 'Patient', 
                                        montant AS 'Montant', 
                                        methode_paiement AS 'Méthode', 
                                        date_paiement AS 'Date'
                                     FROM paiements
                                     ORDER BY date_paiement DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des paiements : " + ex.Message);
                }
            }
        }
    }
}
