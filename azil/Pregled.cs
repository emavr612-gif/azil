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

namespace azil
{
    public partial class Pregled : Form
    {
        public Pregled()
        {
            InitializeComponent();
        }

        private void lstZapisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstZapisi.SelectedItem == null)
                return;

            string odabraniZapis = lstZapisi.SelectedItem.ToString();
            string[] podaci = odabraniZapis.Split('|');

    
            string putanjaSlike = podaci[7];

            if (File.Exists(putanjaSlike))
            {
                pictureBox1.Image = Image.FromFile(putanjaSlike);
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Pregled_Load(object sender, EventArgs e)
        {

        }
    }
}
