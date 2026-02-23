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
    public partial class Pocetna : Form
    {
        public Pocetna()
        {
            InitializeComponent();
        }

        private void btnStat_Click(object sender, EventArgs e)
        {
            Statistika forma = new Statistika();
            forma.ShowDialog();
        }

        private void btnUnos_Click(object sender, EventArgs e)
        {
            Unos forma = new Unos();
            forma.ShowDialog();
        }

        private void btnPregled_Click(object sender, EventArgs e)
        {
            Pregled forma = new Pregled();
            forma.ShowDialog();
        }

        private void btnFilt_Click(object sender, EventArgs e)
        {
            Filtriranje forma = new Filtriranje();
            forma.ShowDialog();
        }

        private void btnUdom_Click(object sender, EventArgs e)
        {
            Udomi forma = new Udomi();
            forma.ShowDialog();
        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }
    }
}
