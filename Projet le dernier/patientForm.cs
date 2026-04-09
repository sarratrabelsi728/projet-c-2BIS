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
    public partial class patientForm: Form
    {
        public patientForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reservation rsv = new reservation();
            rsv.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            consulteDossier cslt = new consulteDossier();
            cslt.Show();
        }
    }
}
