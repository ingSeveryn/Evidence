
using System;
using System.Collections.Generic;
using System.Linq;

namespace EvidencePojisteni
{
    public class Evidence                         //toto je třída , která bude uchovávat seznam pojištěných a poskytovat metody pro přidávání, vyhledávání a zobrazení všech pojištěných
    {
        private List<Pojisteny> pojisteni = new();

        public void Pridej(Pojisteny pojisteny)   // zde nový pojisteny jde do seznamu ojisteni , ktery je ted list, lepsi by bylo pouzit SQL
        {
            pojisteni.Add(pojisteny);
        }

        public List<Pojisteny> VratVsechny()   //  tady mi to vypise vsechny pojisteny, ktery jsou tam zapsany
        {
            return pojisteni;
        }

        public List<Pojisteny> Vyhledej(string jmeno, string prijmeni)  // zde hledam pojistenyho podle jmena a prijmeni, porovnavam to bez ohledu na velikost pismen , jinak bych je musel prevade toUpper nebo toLower a porovnavat, tady to jde jednoduseji
        {
            return pojisteni
                .Where(p =>
                    p.Jmeno.Equals(jmeno, StringComparison.OrdinalIgnoreCase) &&
                    p.Prijmeni.Equals(prijmeni, StringComparison.OrdinalIgnoreCase))
                .ToList();     //výpis
        }
    }
}