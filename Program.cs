namespace EvidencePojistenych
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Evidence pojištěných";   

            UzivatelskeRozhrani ui = new();      // Vytvoření instance uživatelského rozhraní
            ui.Spust();
        }
    }
}