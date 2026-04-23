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
        List<string> sviZapisi = new List<string>();
        List<string> filtriraniZapisi = new List<string>();

        public Filtriranje()
        {
            InitializeComponent();
        }

        private void Filtriranje_Load_1(object sender, EventArgs e)
        {
            if (!File.Exists("zivotinje.txt"))
                return;

            sviZapisi = File.ReadAllLines("zivotinje.txt").ToList();

          
            comboBox1.Items.Clear();

            comboBox1.Items.Add("U azilu");
            comboBox1.Items.Add("Udomljen");

            foreach (string linija in sviZapisi)
            {
                string[] p = linija.Split('|');

                if (p.Length < 3)
                    continue;

                string vrsta = p[2];

                if (!comboBox1.Items.Contains(vrsta))
                    comboBox1.Items.Add(vrsta);
            }
            PrikaziListu(sviZapisi);
        }

        private void listBox1_SelectedindexChanged(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            if (index == -1)
                return;

            string zapis;


            if (comboBox1.SelectedIndex != -1)
                zapis = filtriraniZapisi[index];
            else
                zapis = sviZapisi[index];

            string[] podaci = zapis.Split('|');

            string putanjaSlike = podaci[7];
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
                return;

            string odabrano = comboBox1.SelectedItem.ToString();

            filtriraniZapisi = new List<string>();

            foreach (string linija in sviZapisi)
            {
                string[] p = linija.Split('|');

                if (p.Length < 6)
                    continue;

                string vrsta = p[2];   
                string status = p[6];  

                if (vrsta == odabrano || status == odabrano)
                {
                    filtriraniZapisi.Add(linija);
                }
            }

            PrikaziListu(filtriraniZapisi);
        }
    

        private void button1_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            PrikaziListu(sviZapisi);
        }
    

        private void PrikaziListu(List<string> lista)
        {
            listBox1.Items.Clear();

            foreach (string linija in lista)
            {
                string[] p = linija.Split('|');

                if (p.Length < 3)
                    continue;

                listBox1.Items.Add($"{p[1]} ({p[2]})");
            }
        }
    }
}




