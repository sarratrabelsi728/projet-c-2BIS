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
    public partial class Analysetendance: Form
    {
        public Analysetendance()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void Analysetendance_Load(object sender, EventArgs e)
        {
            ChargerTendances();
        }
        private void ChargerTendances()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        CASE 
                            WHEN MONTH(date_consultation) IN (3,4,5) THEN 'Printemps'
                            WHEN MONTH(date_consultation) IN (6,7,8) THEN 'Été'
                            WHEN MONTH(date_consultation) IN (9,10,11) THEN 'Automne'
                            ELSE 'Hiver'
                        END AS 'Saison',
                        COUNT(id) AS 'Nombre de consultations'
                    FROM consultations
                    GROUP BY Saison
                    ORDER BY Nombre de consultations DESC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}
