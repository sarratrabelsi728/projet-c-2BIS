using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Projet_le_dernier
{
    public partial class generefacturepdf: Form
    {
        public generefacturepdf()
        {
            InitializeComponent();
            ChargerMethodesPaiement();
        }
        private void ChargerMethodesPaiement()
        {
            comboBox1.Items.Add("Espèces");
            comboBox1.Items.Add("Carte Bancaire");
            comboBox1.Items.Add("Assurance");
            comboBox1.SelectedIndex = 0; // Choisir "Espèces" par défaut
        }
        private void GenererFacture(string nomPatient, decimal montant, string methodePaiement)
        {
            Document doc = new Document();
            string chemin = @"C:\Factures\facture_" + nomPatient + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

            Directory.CreateDirectory(@"C:\Factures"); // Crée dossier si pas existant
            PdfWriter.GetInstance(doc, new FileStream(chemin, FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("Facture Centre Médical"));
            doc.Add(new Paragraph("Date: " + DateTime.Now.ToString()));
            doc.Add(new Paragraph("Nom du Patient: " + nomPatient));
            doc.Add(new Paragraph("Montant Total: " + montant + " TND"));
            doc.Add(new Paragraph("Méthode de Paiement: " + methodePaiement));

            doc.Close();

            MessageBox.Show("Facture générée avec succès !");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string nomPatient = textBox1.Text.Trim();
            decimal montant;
            string methodePaiement = comboBox1.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(nomPatient) || !decimal.TryParse(textBox2.Text, out montant))
            {
                MessageBox.Show("Veuillez remplir correctement le nom et le montant.");
                return;
            }

            // Générer la facture
            GenererFacture(nomPatient, montant, methodePaiement);
        }
    }
}
