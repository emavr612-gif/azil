using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace azil
{
    public static class Admin
    {

        static string putanja = "zivotinje.txt";

        public static List<string> DohvatiStatistiku()
        {
            List<string> statistika = new List<string>();

            if (!File.Exists(putanja))
                return statistika;

            string[] linije = File.ReadAllLines(putanja);

            int ukupno = linije.Length;
            int uAzilu = 0;
            int udomljeni = 0;

            List<int> dobi = new List<int>();
            Dictionary<string, int> vrste = new Dictionary<string, int>();

            foreach (string linija in linije)
            {
                string[] p = linija.Split('|');

                string vrsta = p[2];
                string status = p[6];

                int dob;
                if (!int.TryParse(p[5], out dob))
                    continue;

                dobi.Add(dob);

                if (status == "U azilu")
                    uAzilu++;

                if (status == "Udomljen")
                    udomljeni++;

                if (vrste.ContainsKey(vrsta))
                    vrste[vrsta]++;
                else
                    vrste.Add(vrsta, 1);
            }

            double prosjek = dobi.Average();

            statistika.Add("Ukupan broj životinja: " + ukupno);
            statistika.Add("Trenutno u azilu: " + uAzilu);
            statistika.Add("Udomljene životinje: " +  udomljeni);
            statistika.Add("Prosječna dob: " + prosjek.ToString("0.0"));

            statistika.Add(" Broj po vrstama ");

            foreach (var v in vrste)
            {
                statistika.Add(v.Key + ": " + v.Value);
            }

            return statistika;
        }
    }
}
