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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace azil
{
    public partial class Pregled : Form
    {
        List<string> sviZapisi = new List<string>();
        public Pregled()
        {
            InitializeComponent();
        }

        private void lstZapisi_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lstZapisi.SelectedIndex;

            if (index == -1)
                return;

            string[] podaci = sviZapisi[index].Split('|');

            string putanja = podaci[7];

            if (File.Exists(putanja))
            {
                pictureBox1.Image = Image.FromFile(putanja);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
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
            lstZapisi.Items.Clear();

            if (!File.Exists("zivotinje.txt"))
                return;

            sviZapisi = File.ReadAllLines("zivotinje.txt").ToList();

            foreach (string linija in sviZapisi)
            {
                string[] p = linija.Split('|');

                if (p.Length < 7)
                    continue;

                lstZapisi.Items.Add(
                    $"Ime: {p[1]} | Vrsta: {p[2]} | Pasmina: {p[3]} | Dob: {p[5]} | Status: {p[6]}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lstZapisi.SelectedIndex == -1)
            {
                MessageBox.Show("Odaberite životinju.");
                return;
            }

            string odabrani = sviZapisi[lstZapisi.SelectedIndex];

            List<string> linije = File.ReadAllLines("zivotinje.txt").ToList();

            linije.Remove(odabrani);

            File.WriteAllLines("zivotinje.txt", linije);

            MessageBox.Show("Životinja obrisana.");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int index = lstZapisi.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Odaberite zapis.");
                return;
            }

            string[] linije = File.ReadAllLines("zivotinje.txt");

            string[] p = linije[index].Split('|');

            p[1] = textBox1.Text;
            p[2] = textBox2.Text;
            p[3] = textBox3.Text;
            p[5] = numericUpDown1.Value.ToString();
            p[6] = comboBox1.Text;

            linije[index] = string.Join("|", p);

            File.WriteAllLines("zivotinje.txt", linije);

            MessageBox.Show("Izmjene spremljene.");

            Pregled_Load(null, null);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}