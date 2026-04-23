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
    public partial class Udomi : Form
    {
        public Udomi()
        {
            InitializeComponent();
        }

        List<string> prikazLista = new List<string>();
        List<string> originalLista = new List<string>();

        private void frmUdomi_Load(object sender, EventArgs e)
        {
            lstZivotinje.Items.Clear();

            if (!File.Exists("zivotinje.txt"))
                return;

            string[] linije = File.ReadAllLines("zivotinje.txt");

            foreach (string linija in linije)
            {
                    string[] podaci = linija.Split('|');

                    if (podaci.Length < 7)
                        continue;

                    if (podaci[6] == "U azilu")
                    {
                        string prikaz = $"{podaci[1]} | {podaci[2]} | {podaci[3]} | Dob: {podaci[5]}";

                        lstZivotinje.Items.Add(prikaz);
                        originalLista.Add(linija);
                    }
            }
        }


        private void lstZivotinje_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (lstZivotinje.SelectedItem == null)
                return;

            string zapis = originalLista[lstZivotinje.SelectedIndex];
            string[] podaci = zapis.Split('|');

            string putanja = podaci[7];

            if (File.Exists(putanja))
            {
                pbSlika.Image = Image.FromFile(putanja);
                pbSlika.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void txtUdomitelj_TextChanged(object sender, EventArgs e)
        {

        }

        private void mtbBroj_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void pbSlika_Click(object sender, EventArgs e)
        {

        }

        private void btnUdomi_Click(object sender, EventArgs e)
        {
            if (lstZivotinje.SelectedItem == null)
            {
                MessageBox.Show("Odaberite životinju.");
                return;
            }

            string[] linije = File.ReadAllLines("zivotinje.txt");
            string odabrani = lstZivotinje.SelectedItem.ToString();

            for (int i = 0; i < linije.Length; i++)
            {
                if (linije[i] == odabrani)
                {
                    string[] podaci = linije[i].Split('|');

                    podaci[6] = "Udomljen"; 
                    podaci[9] = dtpUdomi.Value.ToShortDateString(); 
                    podaci[13] = txtUdomitelj.Text;
                    podaci[14] = mtbBroj.Text; 

                    linije[i] = string.Join("|", podaci);
                }
            }

            File.WriteAllLines("zivotinje.txt", linije);

            MessageBox.Show("Životinja je uspješno udomljena!");
        }

        private void dtpUdomi_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
