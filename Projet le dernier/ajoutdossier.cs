using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet_le_dernier
{
    public partial class ajoutdossier: Form
    {
        public ajoutdossier()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string idPatient = textBox1.Text.Trim();
            string description = richTextBox1.Text.Trim();
            string filePath = ""; // Chemin du fichier PDF sélectionné

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    filePath = openFileDialog.FileName;

                    // Copier le fichier PDF dans un dossier de ton application
                    string destinationPath = Application.StartupPath + @"\Documents\" + Path.GetFileName(filePath);

                    // Créer le dossier Documents si pas existant
                    Directory.CreateDirectory(Application.StartupPath + @"\Documents\");

                    File.Copy(filePath, destinationPath, true);

                    string relativePath = @"Documents\" + Path.GetFileName(filePath); // Ce chemin sera enregistré dans MySQL

                    // Connexion MySQL
                    string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
                    string query = "INSERT INTO dossiers_medicaux (id_patient, date_creation, description, document_pdf) " +
                                   "VALUES (@id_patient, CURDATE(), @description, @document_pdf)";

                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        try
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(query, conn);

                            cmd.Parameters.AddWithValue("@id_patient", idPatient);
                            cmd.Parameters.AddWithValue("@description", description);
                            cmd.Parameters.AddWithValue("@document_pdf", relativePath);

                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Dossier médical (avec PDF) ajouté avec succès !");
                            textBox1.Clear();
                            richTextBox1.Clear();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erreur : " + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Aucun fichier sélectionné !");
                }
            }
        }
    }
}
