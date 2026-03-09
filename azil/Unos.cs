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
    public partial class Unos : Form
    {
        public Unos()
        {
            InitializeComponent();
        }

        string Slika = "";
        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "image Files|*.jpg;* jpeg;*.png";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Slika = openFileDialog1.FileName;
                pb.Image = Image.FromFile(Slika);
            }
        }

        private void txtIme_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtVrsta_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPasmina_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbM_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbZ_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void nud1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbCijep_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbKast_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtNapomena_TextChanged(object sender, EventArgs e)
        {

        }

        private void pb_Click(object sender, EventArgs e)
        {

        }

        private void btnSpremi_Click(object sender, EventArgs e)
        {
            string id = Guid.NewGuid().ToString();
            string ime = txtIme.Text;
            string vrsta = txtVrsta.Text;
            string pasmina = txtPasmina.Text;
            string spol = rbM.Checked ? "M" : "Ž";
            int dob = (int)nud1.Value;
            string status = "U azilu";
            string datumDolaska = dateTimePicker1.Value.ToShortDateString();
            string cijepljen = cbCijep.Checked ? "DA" : "NE";
            string kastriran = cbKast.Checked ? "DA" : "NE";

            string zapis = id + "|" + ime + "|" + vrsta + "|" + pasmina + "|" +
                           spol + "|" + dob + "|" + status + "|" + Slika + "|" +
                           datumDolaska + "|-|" + cijepljen + "|" + kastriran +
                           "|" + txtNapomena.Text + "|-| -";

            File.AppendAllText("zivotinje.txt", zapis + Environment.NewLine);

            MessageBox.Show("Životinja uspješno spremljena!");
        }
    }
}
