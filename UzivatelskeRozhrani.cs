using System;
using System.Linq;

namespace EvidencePojisteni
{
    public class UzivatelskeRozhrani
    {
        private Evidence evidence = new(); //tady volám instanci třídy evidence, pro zpracování dat o pojištěných

        // ANSI escape kódy pro formátování, neb jsem zkusil přidat trochu barvy a stylu do konzole
        private const string BOLD = "\x1b[1m"; // tučný text to jsem si našlel, aby to vypadalo lépe
        private const string RESET = "\x1b[0m";// reset formátování

        public void Spust()   // hlavní metoda pro spuštění uživatelského rozhraní
        {
            bool konec = false;  // tady ošetřuji konec programu, klient musí pak zvolit konec, aby se program ukončil, jinak se bude stále vracet do hlavního menu

            while (!konec)
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Cyan;   //Barva pro nadpis, aby to bylo přehlednější
                Console.WriteLine(BOLD + "================================" + RESET);
                Console.WriteLine(BOLD + "    EVIDENCE POJIŠTĚNÝCH" + RESET);
                Console.WriteLine(BOLD + "================================" + RESET);

                Console.ForegroundColor = ConsoleColor.White;  //opět změna barvy pro zbytek textu, aby to bylo čitelné
                Console.WriteLine("1 - Přidat pojištěného");  //    tady jsou možnosti pro klienta, co může dělat, přidat pojištěného, vypsat všechny, vyhledat konkrétního a konec programu
                Console.WriteLine("2 - Vypsat všechny pojištěné"); // tady se vypíší všichni pojištění, které klient přidal do evidence
                Console.WriteLine("3 - Vyhledat pojištěného");  //  
                Console.WriteLine("4 - Konec"); //  tady se ukončí program, pokud klient zvolí tuto možnost

               Console.ForegroundColor = ConsoleColor.Cyan;  // oddělení pro lepší přehlednost, aby to nebylo všechno nalepené
                Console.WriteLine("--------------------------------");

                Console.ForegroundColor = ConsoleColor.Yellow;  //  barva pro výzvu k zadání volby, aby to bylo vidět, že se od toho hlavního menu něco změnil
                Console.Write("Vyberte akci: ");    //  tady klient zadá číslo, které odpovídá akci, kterou chce provést, a podle toho se pak spustí příslušná metoda
                Console.ForegroundColor = ConsoleColor.White;       //  opět změna barvy pro zadání, aby to bylo čitelné
                string volba = Console.ReadLine() ?? string.Empty;

                switch (volba)      //  tato metoda mi přišla lepší než for a zanořené cykly
                {
                    case "1":
                        PridejPojisteneho();
                        break;

                    case "2":
                        VypisVsechny();
                        break;

                    case "3":
                        Vyhledej();
                        break;

                    case "4":
                        konec = true;
                        break;           //vždy musí být switch zakončen breakem, jinak by se program choval nečekaně a spouštěl by i další případy, které klient nezvolil

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;  //ošetření volby , pokud klient zadá něco jiného než 1, 2, 3 nebo 4, program mu oznámí, že je to neplatná volba a vrátí ho zpět do hlavního menu
                        Console.WriteLine("Neplatná volb, zkuste to znovu.");
                        Console.ResetColor();   //  reset barvy, mažu barvu, aby to vše nebylo červené, ale jen ta hláška o neplatné volbě
                        Console.ReadKey(); // stisk klávesy pro pokračování, aby klient měl čas si přečíst hlášku, než se program vrátí do hlavního menu
                        break;
                }
            }

            Console.ResetColor();
        }

        private void PridejPojisteneho()       //zde zadává klient údaje, to se uloží do evidence

        {
            Console.Clear(); // tady se vyčistí obrazovka
            Console.ForegroundColor = ConsoleColor.Green; //barva pro klienta aby viděl, že je někde jinde než v HM (hlavní menu)
            Console.WriteLine(BOLD + "=== PŘIDAT NOVÉHO POJIŠTĚNÉHO ===" + RESET);  //zde to uvidí klient, že je v sekci pro přidání pojištěného, aby se neztratil, kde je a co dělá
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;

            string jmeno = NactiJmeno();   //   tady voláme metodu pro jmeno je omezena velikostí stringu, nesmí být větší než 100 znaků (mohu zmenšit, ale co kdyby to byl Ind)
            string prijmeni = NactiPrijmeni();  // To samé   tady voláme metodu pro jmeno je omezena velikostí stringu, nesmí být větší než 100 znaků (mohu zmenšit, ale co kdyby to byl Ind)
            int vek = NactiVek();  // věk je omezen od 0-120 
            string telefon = NactiTelefon(); //telefon jsem dal na 9 cislis, sel by osetrit lepe  jako predvolvy +420, +421 +33 FRancie atd, ale pro jednoduchost jsem to nechal jen na 9 cisel, aby to nebylo složité a klient se v tom neztratil

            Pojisteny pojisteny = new Pojisteny(jmeno, prijmeni, vek, telefon); // objekt pojisteny co jde do evidence
            evidence.Pridej(pojisteny);

            Console.WriteLine();              
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(BOLD + "✓ Pojištěný byl úspěšně přidán." + RESET);    //zde je vidět že se přidal do evidence
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Stiskněte libovolnou klávesu...");  //výzva
            Console.ResetColor();
            Console.ReadKey();
        }

        private void VypisVsechny()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(BOLD + "-----------------------------------------------" + RESET);
            Console.WriteLine(BOLD + "Jméno           Příjmení       Věk   Telefon" + RESET);
            Console.WriteLine(BOLD + "-----------------------------------------------" + RESET);
            Console.ForegroundColor = ConsoleColor.White;

            foreach (var p in evidence.VratVsechny())
            {
                Console.WriteLine(p);
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine();
            Console.WriteLine("Stiskněte libovolnou klávesu...");
            Console.ResetColor();
            Console.ReadKey();
        }

        private void Vyhledej()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(BOLD + "=== VYHLEDAT POJIŠTĚNÉHO ===" + RESET);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Jméno: ");
            string jmeno = Console.ReadLine() ?? string.Empty;

            Console.Write("Příjmení: ");
            string prijmeni = Console.ReadLine() ?? string.Empty;

            var nalezeni = evidence.Vyhledej(jmeno, prijmeni);

            Console.WriteLine();

            if (nalezeni.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(BOLD + "✗ Pojištěný nebyl nalezen." + RESET);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(BOLD + $"✓ Nalezeno {nalezeni.Count} záznamů:" + RESET);
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.White;

                foreach (var p in nalezeni)
                {
                    Console.WriteLine(p);
                }
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine();
            Console.WriteLine("Stiskněte libovolnou klávesu...");
            Console.ResetColor();
            Console.ReadKey();
        }

        private string NactiJmeno()
        {
            string jmeno;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Jméno: ");
                Console.ForegroundColor = ConsoleColor.White;
                jmeno = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(jmeno))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Jméno nesmí být prázdné.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (jmeno.Length > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Jméno může mít maximálně 100 znaků.");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }
            while (string.IsNullOrWhiteSpace(jmeno) || jmeno.Length > 100);

            return jmeno;
        }

        private string NactiPrijmeni()
        {
            string prijmeni;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Příjmení: ");
                Console.ForegroundColor = ConsoleColor.White;
                prijmeni = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(prijmeni))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Příjmení nesmí být prázdné.");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (prijmeni.Length > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Příjmení může mít maximálně 100 znaků.");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }
            while (string.IsNullOrWhiteSpace(prijmeni) || prijmeni.Length > 100);

            return prijmeni;
        }

        private int NactiVek()
        {
            int vek;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Věk: ");
                Console.ForegroundColor = ConsoleColor.White;

                if (!int.TryParse(Console.ReadLine(), out vek))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Zadejte číslo.");
                    Console.ForegroundColor = ConsoleColor.White;
                    continue;
                }

                if (vek < 0 || vek > 120)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Věk musí být v rozsahu 0 až 120.");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }
            while (vek < 0 || vek > 120);

            return vek;
        }

        private string NactiTelefon()
        {
            string telefon;

            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Telefon: ");
                Console.ForegroundColor = ConsoleColor.White;
                telefon = Console.ReadLine() ?? string.Empty;

                if (telefon.Length != 9 || !telefon.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("✗ Telefon musí obsahovat přesně 9 číslic.");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }
            while (telefon.Length != 9 || !telefon.All(char.IsDigit));

            return telefon;
        }
    }
}