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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace azil
{
    public partial class Filtriranje : Form
    {
        public Filtriranje()
        {
            InitializeComponent();
        }

  

        private void lstPregled_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cb1.SelectedIndex = -1;
            lstPregled.Items.Clear();

            if (File.Exists("zivotinje.txt"))
            {
                string[] linije = File.ReadAllLines("zivotinje.txt");
                lstPregled.Items.AddRange(linije);
            }
        }

        private void cb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstPregled.Items.Clear();

            if (!File.Exists("zivotinje.txt"))
                return;

            string odabrano = cb1.SelectedItem.ToString();
            string[] linije = File.ReadAllLines("zivotinje.txt");

            foreach (string linija in linije)
            {
                string[] podaci = linija.Split('|');

                string vrsta = podaci[2];
                string status = podaci[6];

                if (vrsta == odabrano || status == odabrano)
                {
                    lstPregled.Items.Add(linija);
                }
            }
        }

        private void lstPregled_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
