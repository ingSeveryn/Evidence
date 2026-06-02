
using System;

namespace EvidencePojisteni
{
    public class Pojisteny      //třída pro pojisteny  má vlastnosti.
    {
        public string Jmeno { get; set; }     // vlastnost pro jmeno pojistenyho
        public string Prijmeni { get; set; }  // vlastnost pro prijmeni pojistenyho
        public int Vek { get; set; }
        public string Telefon { get; set; }

        public Pojisteny(string jmeno, string prijmeni, int vek, string telefon)    // konstruktor

        {
            Jmeno = jmeno;
            Prijmeni = prijmeni;
            Vek = vek;
            Telefon = telefon;
        }

        public override string ToString()
        {
            return $"{Jmeno,-15} {Prijmeni,-15} {Vek,-5} {Telefon}";
        }
    }
}