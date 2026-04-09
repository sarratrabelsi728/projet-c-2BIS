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
    public partial class secRole: Form
    {
        public secRole()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            gererendezvous gr = new gererendezvous();
            gr.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gestiondossieradmin gda = new gestiondossieradmin();
            gda.Show();
        }
    }
}
