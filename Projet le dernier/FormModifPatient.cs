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
    public partial class FormModifPatient: Form
    {
        public FormModifPatient()
        {
            InitializeComponent();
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
                    string query = "SELECT nom, prenom FROM patient WHERE id = @id";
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
                string genre = textBox3.Text;



                string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "UPDATE patient SET NomPrenom = @nomprenom , Genre=@genre WHERE id = @id";
                    MySqlCommand command = new MySqlCommand(query, connection);


                    command.Parameters.AddWithValue("@nomprenom", nomprenom);
                    command.Parameters.AddWithValue("@genre", genre);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Informations du patient mises à jour avec succès !");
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
