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
    public partial class Statistika : Form
    {
        public Statistika()
        {
            InitializeComponent();
        } 

        private void lstStats_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstStats.Items.Clear();

            List<string> stat = Admin.DohvatiStatistiku();

            foreach (string s in stat)
            {
                lstStats.Items.Add(s);
            }
        }

        private void Statistika_Load(object sender, EventArgs e)
        {
            lstStats.Items.Clear();


            List<string> stat = Admin.DohvatiStatistiku();

            foreach (string s in stat)
            {
                lstStats.Items.Add(s);
            }
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {

        }
    }
}
