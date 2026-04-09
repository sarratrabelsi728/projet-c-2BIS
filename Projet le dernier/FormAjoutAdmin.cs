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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Projet_le_dernier
{
    public partial class FormAjoutAdmin: Form
    {
        public FormAjoutAdmin()
        {
            InitializeComponent();
        }
        private void FormAjoutAdmin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nomprenom = textBox1.Text;
            int id = int.Parse(textBox2.Text);
            string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO administrateur (NomPrenom ,id) VALUES (@nomprenom,@id)";
                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@nomprenom", nomprenom);
                    command.Parameters.AddWithValue("@id", id);
                    
           

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Administrateur enregistré avec succès !");
                    else
                        MessageBox.Show("Échec de l'enregistrement.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }

        }
    }
}
