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
    public partial class FormAjoutMedecin: Form
    {
        public FormAjoutMedecin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string nomprenom = textBox1.Text;
            int id = int.Parse(textBox2.Text);
            string specialite = textBox3.Text;
            string disponibilite = textBox4.Text;
            string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO medecins (NomPrenom ,id , spécialité,disponibilité) VALUES (@nomprenom,@id,@specialite,@disponibilites)";
                    MySqlCommand command = new MySqlCommand(query, connection);

                    command.Parameters.AddWithValue("@nomprenom", nomprenom);
                    command.Parameters.AddWithValue("@id", id);
                    command.Parameters.AddWithValue("@specialite", specialite);
                    command.Parameters.AddWithValue("@disponibilites", disponibilite);




                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Médecin enregistré avec succès !");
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
