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
using System.IO;
using OfficeOpenXml; // Pour Excel (bibliothèque EPPlus)
using iTextSharp.text;
using iTextSharp.text.pdf; // Pour PDF

namespace Projet_le_dernier
{
    public partial class exporterdonnees: Form
    {
        string connectionString = "server=localhost;user id=root;password=;database=centremedicale;";
        DataTable dataTable;
        public exporterdonnees()
        {
            InitializeComponent();
        }

        private void exporterdonnees_Load(object sender, EventArgs e)
        {
            ChargerDonnees();
        }
        private void ChargerDonnees()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM consultations ORDER BY date_consultation DESC";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (ExcelPackage pck = new ExcelPackage())
                    {
                        ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Consultations");
                        ws.Cells["A1"].LoadFromDataTable(dataTable, true);
                        File.WriteAllBytes(sfd.FileName, pck.GetAsByteArray());
                        MessageBox.Show("Données exportées en Excel !");
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF Files|*.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document();
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();

                    PdfPTable table = new PdfPTable(dataTable.Columns.Count);
                    foreach (DataColumn column in dataTable.Columns)
                    {
                        table.AddCell(new Phrase(column.ColumnName));
                    }

                    foreach (DataRow row in dataTable.Rows)
                    {
                        foreach (var cell in row.ItemArray)
                        {
                            table.AddCell(new Phrase(cell.ToString()));
                        }
                    }

                    doc.Add(table);
                    doc.Close();
                    MessageBox.Show("Données exportées en PDF !");
                }
            }
        }
    }
}
