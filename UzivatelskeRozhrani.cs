using System;
using System.Collections.Generic;
using System.Linq;

namespace EvidencePojistenych
{
    public class UzivatelskeRozhrani   // třída pro uživatelské rozhraní
    {
        private Evidence evidence = new();

        public void Spust()
        {
            bool konec = false;           // hlavní rozcestník
            while (!konec)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.WriteLine("=================================");
                Console.WriteLine("      EVIDENCE POJIŠTĚNÝCH");
                Console.WriteLine("=================================");

                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("1 - Přidat pojištěného");          // nabídka akcí
                Console.WriteLine("2 - Vypsat všechny pojištěné");
                Console.WriteLine("3 - Vyhledat pojištěného");
                Console.WriteLine("4 - Konec");

                Console.ResetColor();
                Console.Write("\nVyberte akci: ");

                string volba = Console.ReadLine() ?? "" ;

                switch (volba)
                {
                    case "1":
                        PridejPojisteneho();
                        break;
                    case "2":
                        VypisVsechny();
                        break;
                    case "3":
                        VyhledejPojisteneho();
                        break;
                    case "4":
                        konec = true;
                        break;
                    default:
                        Console.WriteLine("Neplatná volba!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void PridejPojisteneho()
        {
            Console.WriteLine("\n--- PŘIDÁNÍ POJIŠTĚNÉHO ---");

            string jmeno;

            do
            {
                Console.Write("Zadejte jméno (0 = zpět): ");
                jmeno = Console.ReadLine() ?? "";

                if (jmeno == "0")
                    return;

                if (string.IsNullOrWhiteSpace(jmeno))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Jméno nesmí být prázdné.");
                    Console.ResetColor();
                }
                else if (jmeno.Length > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Jméno může mít maximálně 100 znaků.");
                    Console.ResetColor();
                }

            }
            while (string.IsNullOrWhiteSpace(jmeno) ||
                   jmeno.Length > 100);

            string prijmeni;

            do
            {
                Console.Write("Zadejte příjmení (0 = zpět): ");
                prijmeni = Console.ReadLine() ?? "";

                if (prijmeni == "0")
                    return;

                if (string.IsNullOrWhiteSpace(prijmeni))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Příjmení nesmí být prázdné.");
                    Console.ResetColor();
                }
                else if (prijmeni.Length > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Příjmení může mít maximálně 100 znaků.");
                    Console.ResetColor();
                }

            }
            while (string.IsNullOrWhiteSpace(prijmeni) ||
                   prijmeni.Length > 100);

            int vek;

            while (true)
            {
                Console.Write("Zadejte věk (X = zpět): ");                                             //validace věku , musí být číslo mezi 1 a 120 a zároveň musí být zadáno , jinak se vypíše hláška a uživatel musí zadat znovu


                string vstup = Console.ReadLine() ?? "";

                if (vstup.ToUpper() == "X")
                    return;

                if (int.TryParse(vstup, out vek) && vek >= 1 && vek <= 120)
                    break;

                Console.WriteLine("Neplatný věk!");
            }

            Console.Write("Zadejte telefonní číslo (9 číslic, 0 = zpět): ");          //validace telefonního čísla, šla by udělat i přes předvolby , ale pro jednoduchost jsem zvolil tento způsob

            string telefon;

            while (true)
            {
                telefon = Console.ReadLine() ?? "";

                if (telefon == "0")
                    return;

                if (!telefon.All(char.IsDigit) || telefon.Length != 9)
                {
                    Console.Write("Neplatné telefonní číslo! Zadejte 9 číslic: ");
                    continue;
                }

                if (evidence.ExistujeTelefon(telefon))
                {
                    Console.Write("Toto telefonní číslo již existuje. Zadejte jiné: ");
                    continue;
                }

                break;
            }


            Pojisteny novyPojisteny = new Pojisteny(jmeno, prijmeni, vek, telefon);
            evidence.Pridej(novyPojisteny);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPojištěný byl úspěšně přidán!");
            Console.ResetColor();

            Console.WriteLine("\nStiskněte libovolnou klávesu...");
            Console.ReadKey();
        }

        private void VypisVsechny()
      {
         Console.WriteLine("\n--- SEZNAM POJIŠTĚNÝCH ---");
         var pojisteni = evidence.VratVsechny();

         if (pojisteni.Count == 0)
          {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Žádní pojištění nejsou evidováni.");
        Console.ResetColor();
          }
        else
        {
        // Záhlaví sloupců
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{"Jméno",-15} {"Příjmení",-15} {"Věk",-5} Kontakt");
        Console.WriteLine(new string('-', 50));
        Console.ResetColor();

        // Výpis pojištěných
        foreach (var p in pojisteni)
        {
            Console.WriteLine(p);
        }
        }

         Console.WriteLine("\nStiskněte libovolnou klávesu...");
         Console.ReadKey();
       }

        private void VyhledejPojisteneho()                             // metoda pro vyhledávání pojištěných podle různých kritérií
        {
            Console.WriteLine("\n--- VYHLEDÁNÍ POJIŠTĚNÉHO ---");
            Console.WriteLine("1 - Podle jména");
            Console.WriteLine("2 - Podle příjmení");
            Console.WriteLine("3 - Podle jména a příjmení");
            Console.WriteLine("4 - Podle telefonu");
            Console.WriteLine("0 - Zpět");


            Console.Write("\nVolba: ");
            string volba = Console.ReadLine() ?? "";

            List<Pojisteny> nalezeni = new();

            switch (volba)
            {
                case "1":
                    Console.Write("Zadejte jméno: ");
                    string jmeno = Console.ReadLine() ?? "";
                    nalezeni = evidence.VyhledejPodleJmena(jmeno);
                    break;

                case "2":
                    Console.Write("Zadejte příjmení: ");
                    string prijmeni = Console.ReadLine() ?? "";
                    nalezeni = evidence.VyhledejPodlePrijmeni(prijmeni);
                    break;

                case "3":
                    Console.Write("Zadejte jméno: ");
                    string j = Console.ReadLine() ?? "";

                    Console.Write("Zadejte příjmení: ");
                    string p = Console.ReadLine() ?? "";

                    nalezeni = evidence.Vyhledej(j, p);
                    break;
                case "4":
                    Console.Write("Zadejte telefon (0 = zpět): ");
                    string telefon = Console.ReadLine() ?? "";

                    if (telefon == "0")
                        return;

                    nalezeni = evidence.VyhledejPodleTelefonu(telefon);
                    break;

                case "0":
                    return;

                default:
                    return;
            }
            if (nalezeni.Count == 0)                                                     //kdyby nebyl nalezen žádný pojištěný, vypíše se hláška
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nPojištěný nebyl nalezen.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"\n--- NALEZENO: {nalezeni.Count} ---");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{"Jméno",-15} {"Příjmení",-15} {"Věk",-5} Kontakt");
                Console.WriteLine(new string('-', 50));
                Console.ResetColor();

                foreach (var p in nalezeni)
                {
                    Console.WriteLine(p);
                }
            }

            // výpis výsledků

            Console.WriteLine("\nStiskněte libovolnou klávesu...");
            Console.ReadKey();
}

        

        
    }
}