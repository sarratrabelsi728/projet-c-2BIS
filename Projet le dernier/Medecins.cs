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
    public partial class Medecins: Form
    {
        public Medecins()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            suivreconsultation svr = new suivreconsultation();
            svr.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            ajoutdossier ajt = new ajoutdossier();
            ajt.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            consulteEmploi cnt = new consulteEmploi();
            cnt.Show();
        }
    }
}
