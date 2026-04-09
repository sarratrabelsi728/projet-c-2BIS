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
    public partial class suivie_consultation: Form
    {
        public suivie_consultation()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void suivie_consultation_Load(object sender, EventArgs e)
        {
            ChargerConsultations();
        }
        private void ChargerConsultations()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        m.NomPrenom AS 'Médecin',
                        m.spécialité AS 'Spécialité',
                        COUNT(c.id) AS 'Nombre de consultations'
                    FROM consultations c
                    JOIN medecins m ON c.id = m.id
                    GROUP BY m.NomPrenom, m.spécialité
                    ORDER BY 'Nombre de consultations' DESC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
    }
}
