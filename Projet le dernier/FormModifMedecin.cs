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
    public partial class FormModifMedecin: Form
    {
        public FormModifMedecin()
        {
            InitializeComponent();
        }

        private void FormModifMedecin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                int id = int.Parse(textBox1.Text);
                string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT NomPrenom FROM medecins WHERE id = @id";
                    MySqlCommand command = new MySqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textBox2.Text = reader["nomprenom"].ToString();

                            MessageBox.Show("Patient trouvé !");
                        }
                        else
                        {
                            MessageBox.Show("Aucun patient trouvé avec cet ID.");
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("L'ID doit être un nombre.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string nomprenom = textBox2.Text;
                string specialite = textBox3.Text;
                string disponibilité = textBox4.Text;



                string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "UPDATE medecins SET NomPrenom = @nomprenom , spécialité=@specialite , disponibilité=@disponibilité WHERE id = @id";
                    MySqlCommand command = new MySqlCommand(query, connection);


                    command.Parameters.AddWithValue("@nomprenom", nomprenom);
                    command.Parameters.AddWithValue("@specialite", specialite);
                    command.Parameters.AddWithValue("@disponibilité", disponibilité);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Informations du medecin mises à jour avec succès !");
                    }
                    else
                    {
                        MessageBox.Show("Aucune correspondance trouvée pour cet ID.");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("ID invalide. Il doit être numérique.");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erreur MySQL : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}
