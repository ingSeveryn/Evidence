using System;
using System.Collections.Generic;
using System.Linq;

namespace EvidencePojistenych
{
    public class Evidence
    {
        private List<Pojisteny> pojisteni = new();

        public void Pridej(Pojisteny pojisteny)
        {
            pojisteni.Add(pojisteny);
        }

        public List<Pojisteny> VratVsechny()
        {
            return pojisteni;
        }

        public bool ExistujeTelefon(string telefon)
        {
            return pojisteni.Any(p => p.Telefon == telefon);
        }

        public List<Pojisteny> Vyhledej(string jmeno, string prijmeni)
        {
            return pojisteni
                .Where(p =>
                    p.Jmeno.Equals(jmeno, StringComparison.OrdinalIgnoreCase) &&
                    p.Prijmeni.Equals(prijmeni, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Pojisteny> VyhledejPodleJmena(string jmeno)
        {
            return pojisteni
                .Where(p =>
                    p.Jmeno.Contains(jmeno, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Pojisteny> VyhledejPodlePrijmeni(string prijmeni)
        {
            return pojisteni
                .Where(p =>
                    p.Prijmeni.Contains(prijmeni, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Pojisteny> VyhledejPodleTelefonu(string telefon)
        {
            return pojisteni
                .Where(p => p.Telefon == telefon)
                .ToList();
        }
    }
}