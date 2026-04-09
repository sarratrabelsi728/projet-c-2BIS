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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

    

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
    

            AdminForm Admin = new AdminForm(); // Crée une nouvelle instance de Form2
            Admin.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Medecins med = new Medecins();
            med.Show();
            
                }

        private void button3_Click(object sender, EventArgs e)
        {
            patientForm pt = new patientForm();
            pt.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            secRole sr = new secRole();
            sr.Show();
        }
    }
}
