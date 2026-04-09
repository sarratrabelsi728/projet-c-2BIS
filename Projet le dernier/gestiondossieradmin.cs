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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Projet_le_dernier
{
    public partial class gestiondossieradmin : Form
    {
        public gestiondossieradmin()
        {
            InitializeComponent();
        }
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        private void button1_Click(object sender, EventArgs e)
        {
            string nom = textBox1.Text.Trim();
            DateTime dateNaissance = dateTimePicker1.Value;
            string id = textBox2.Text.Trim();
            string genre = textBox3.Text.Trim();


            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    if (!string.IsNullOrEmpty(id)) // Si ID existe, on modifie
                    {
                        int ID = Convert.ToInt32(id);

                        string updateQuery = @"UPDATE Patient
                                               SET NomPrenom = @Nom,id=@id, DateNaissance = @DateNaissance, Genre=@genre
                                               WHERE id = @id";

                        MySqlCommand cmd = new MySqlCommand(updateQuery, conn);
                        cmd.Parameters.AddWithValue("@Nom", nom);
                        cmd.Parameters.AddWithValue("@DateNaissance", dateNaissance);
                        cmd.Parameters.AddWithValue("@genre", genre);
                        cmd.Parameters.AddWithValue("@id", id);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Patient mis à jour avec succès !");
                        else
                            MessageBox.Show("Aucun patient trouvé avec cet ID.");
                    }
                    else // Sinon, on ajoute un nouveau patient
                    {
                        string insertQuery = @"INSERT INTO Patients (NomPrenom, id, DateNaissance, Genre,)
                                               VALUES (@Nom, @DateNaissance, @genre, @id)";

                        MySqlCommand cmd = new MySqlCommand(insertQuery, conn);
                        cmd.Parameters.AddWithValue("@Nom", nom);
                        cmd.Parameters.AddWithValue("@DateNaissance", dateNaissance);
                        cmd.Parameters.AddWithValue("@genre", genre);
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Nouveau patient ajouté avec succès !");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message);
                }
            }
        }

        private void gestiondossieradmin_Load(object sender, EventArgs e)
        {

        }
    }
}