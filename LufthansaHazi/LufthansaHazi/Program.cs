using System;
using System.Collections.Generic;
using System.IO;

namespace Lufthansa
{
    struct Csomag
    {
        public string azonosito;
        public double suly;
        public double terfogat;
    }

    struct CsaladiCsomagok
    {
        public string csaladAzonosito;
        public double osszSuly;
        public double osszTerfogat;
        public List<Csomag> csomagok;
    }

    struct Kontener
    {
        public int azonosito;
        public int erokar;
        public double jelenlegiSuly;
        public double jelenlegiTerfogat;
        public List<CsaladiCsomagok> betoltottCsaladok;
    }

    class Program
    {
        // 1. FELADAT
        static Dictionary<string, CsaladiCsomagok> Beolvas(string fajlNev)
        {
            Dictionary<string, CsaladiCsomagok> csaladok = new Dictionary<string, CsaladiCsomagok>();
            StreamReader sr = new StreamReader(fajlNev);

            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine();
                string[] adatok = sor.Split(';');

                string csomagAz = adatok[0];
                string csaladAz = adatok[1];
                double suly = Convert.ToDouble(adatok[2]);
                double terfogat = Convert.ToDouble(adatok[3]);

                Csomag uj = new Csomag();
                uj.azonosito = csomagAz;
                uj.suly = suly;
                uj.terfogat = terfogat;

                if (csaladok.ContainsKey(csaladAz))
                {
                    CsaladiCsomagok temp = csaladok[csaladAz];
                    temp.osszSuly += suly;
                    temp.osszTerfogat += terfogat;
                    temp.csomagok.Add(uj);
                    csaladok[csaladAz] = temp;
                }
                else
                {
                    CsaladiCsomagok ujCsalad = new CsaladiCsomagok();
                    ujCsalad.csaladAzonosito = csaladAz;
                    ujCsalad.osszSuly = suly;
                    ujCsalad.osszTerfogat = terfogat;
                    ujCsalad.csomagok = new List<Csomag>();
                    ujCsalad.csomagok.Add(uj);

                    csaladok.Add(csaladAz, ujCsalad);
                }
            }

            sr.Close();
            return csaladok;
        }

        // 2. FELADAT
        static Kontener[] KontenerekInicializalasa()
        {
            Kontener[] kontenerek = new Kontener[5];
            int[] erokarok = { -2, -1, 0, 1, 2 };

            for (int i = 0; i < 5; i++)
            {
                kontenerek[i] = new Kontener();
                kontenerek[i].azonosito = i + 1;
                kontenerek[i].erokar = erokarok[i];
                kontenerek[i].jelenlegiSuly = 0;
                kontenerek[i].jelenlegiTerfogat = 0;
                kontenerek[i].betoltottCsaladok = new List<CsaladiCsomagok>();
            }

            return kontenerek;
        }

        static bool Belefer(Kontener kontener, CsaladiCsomagok csalad)
        {
            if (kontener.jelenlegiSuly + csalad.osszSuly > 1500)
                return false;

            if (kontener.jelenlegiTerfogat + csalad.osszTerfogat > 6.0)
                return false;

            return true;
        }

        // 3. FELADAT – K-adik legnehezebb
        static CsaladiCsomagok KAdikLegnehezebb(Dictionary<string, CsaladiCsomagok> csaladok, int k)
        {
            List<CsaladiCsomagok> lista = new List<CsaladiCsomagok>();

            foreach (var elem in csaladok)
                lista.Add(elem.Value);

            for (int i = 0; i < lista.Count - 1; i++)
            {
                for (int j = 0; j < lista.Count - i - 1; j++)
                {
                    if (lista[j].osszSuly < lista[j + 1].osszSuly)
                    {
                        CsaladiCsomagok temp = lista[j];
                        lista[j] = lista[j + 1];
                        lista[j + 1] = temp;
                    }
                }
            }

            return lista[k - 1];
        }

        // 4. FELADAT – CG számítás
        static double CGSzamitas(Kontener[] kontenerek)
        {
            double osszNyomatek = 0;
            double osszSuly = 0;

            for (int i = 0; i < kontenerek.Length; i++)
            {
                osszNyomatek += kontenerek[i].jelenlegiSuly * kontenerek[i].erokar;
                osszSuly += kontenerek[i].jelenlegiSuly;
            }

            if (osszSuly == 0)
                return 0;

            return osszNyomatek / osszSuly;
        }

        // 5. FELADAT – Mohó algoritmus
        static void Pakolas(Dictionary<string, CsaladiCsomagok> csaladok, Kontener[] kontenerek)
        {
            foreach (var elem in csaladok)
            {
                CsaladiCsomagok csalad = elem.Value;

                int legjobbIndex = -1;
                double legjobbElt = double.MaxValue;

                for (int i = 0; i < kontenerek.Length; i++)
                {
                    if (Belefer(kontenerek[i], csalad))
                    {
                        Kontener masolat = kontenerek[i];
                        masolat.jelenlegiSuly += csalad.osszSuly;

                        double ujCG = IdeiglenesCG(kontenerek, i, csalad.osszSuly);
                        double elt = Math.Abs(ujCG);

                        if (elt < legjobbElt)
                        {
                            legjobbElt = elt;
                            legjobbIndex = i;
                        }
                    }
                }

                if (legjobbIndex != -1)
                {
                    kontenerek[legjobbIndex].jelenlegiSuly += csalad.osszSuly;
                    kontenerek[legjobbIndex].jelenlegiTerfogat += csalad.osszTerfogat;
                    kontenerek[legjobbIndex].betoltottCsaladok.Add(csalad);
                }
            }
        }

        static double IdeiglenesCG(Kontener[] kontenerek, int index, double pluszSuly)
        {
            double osszNyomatek = 0;
            double osszSuly = 0;

            for (int i = 0; i < kontenerek.Length; i++)
            {
                double suly = kontenerek[i].jelenlegiSuly;

                if (i == index)
                    suly += pluszSuly;

                osszNyomatek += suly * kontenerek[i].erokar;
                osszSuly += suly;
            }

            if (osszSuly == 0)
                return 0;

            return osszNyomatek / osszSuly;
        }

        static void Main(string[] args)
        {
            Dictionary<string, CsaladiCsomagok> csaladok = Beolvas("csomagok.csv");
            Kontener[] kontenerek = KontenerekInicializalasa();

            // 3. feladat teszt
            CsaladiCsomagok legnehezebb = KAdikLegnehezebb(csaladok, 1);
            Console.WriteLine("Legnehezebb család súlya: " + legnehezebb.osszSuly);

            // 5. feladat – Mohó algoritmus
            Pakolas(csaladok, kontenerek);

            double cg = CGSzamitas(kontenerek);

            Console.WriteLine("\nVÉGSŐ CG: " + cg);

            if (Math.Abs(cg) < 0.5)
                Console.WriteLine("A gép felszállhat!");
            else
                Console.WriteLine("Nem biztonságos az elosztás!");

            Console.ReadKey();
        }
    }
}