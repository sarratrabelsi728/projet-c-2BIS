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
    public partial class FormAjoutPatient: Form
    {
        public FormAjoutPatient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nomprenom = textBox1.Text;
            int id = int.Parse(textBox2.Text);
            string genre = textBox3.Text;
            string datenaiss = textBox4.Text;
            string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO patient (id,date_naissance,Genre,NomPrenom) VALUES (@id,@datenaiss,@genre,@nomprenom)";
                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@nomprenom", nomprenom);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@datenaiss", datenaiss);
                    command.Parameters.AddWithValue("@genre", genre);




                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Patient enregistré avec succès !");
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
