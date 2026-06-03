using System;
using System.Collections.Generic;
using System.Linq;

namespace EvidencePojistenych
{
    public class Pojisteny
    {
        private static int dalsiId = 1;

        public int Id { get; }                     // Unikátní identifikátor pro každého pojištěného viz níže, který se automaticky zvyšuje s každým novým pojištěným
        public string Jmeno { get; set; }
        public string Prijmeni { get; set; }
        public int Vek { get; set; }
        public string Telefon { get; set; }

        public Pojisteny(string jmeno, string prijmeni, int vek, string telefon)    // Konstruktor, který přijímá jméno, příjmení, věk a telefonní číslo a zároveň přiřazuje unikátní ID
        {
            Id = dalsiId++;

            Jmeno = jmeno;
            Prijmeni = prijmeni;
            Vek = vek;
            Telefon = telefon;
        }

        public override string ToString()
        {
            return $"{Id,-5} {Jmeno,-15} {Prijmeni,-15} {Vek,-5} {Telefon}";
        }
    }
}

