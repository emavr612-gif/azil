using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace azil
{
    public partial class Unos : Form
    {
        public Unos()
        {
            InitializeComponent();
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Slike (*.jpg; *.png)|*.jpg; *.png";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pb.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }
    }
}
