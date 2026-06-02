using EvidencePojisteni;

namespace EvidencePojisteni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UzivatelskeRozhrani ui = new UzivatelskeRozhrani();  // Vytvoření instance uživatelského rozhraní
            ui.Spust(); 
        }
    }
}