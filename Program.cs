using System;

class Program
{
    static void Main(string[] args)
    {
        // Skapar objektet som hanterar temperaturdatan
        TemperatureAnalysis analysis = new TemperatureAnalysis();

        bool running = true;

        // Visar menyn tills användaren väljer ett alternativ
        while (running)
        {
            Console.WriteLine("\n=== Disas temperaturanalys ===");
            Console.WriteLine("1. Visa alla temperaturer");
            Console.WriteLine("2. Visa medeltemperatur");
            Console.WriteLine("3. Visa högsta temperatur");
            Console.WriteLine("4. Visa lägsta temperatur");
            Console.WriteLine("5. Visa mediantemperatur");
            Console.WriteLine("6. Sortera temperaturer");
            Console.WriteLine("7. Filtrera temperaturer");
            Console.WriteLine("8. Sök efter en specifik dag");
            Console.WriteLine("9. Visa vanligaste temperatur");
            Console.WriteLine("0. Avsluta");

            Console.Write("\nAnge ditt val: ");
            string choice = Console.ReadLine();

            // Kör en funktion baserat på användarens val
            switch (choice)
            {
                case "1":
                    analysis.ShowTemperatures();
                    break;
                case "2":
                    analysis.ShowAverage();
                    break;
                case "3":
                    analysis.ShowHighest(); 
                    break;
                case "4":
                    analysis.ShowLowest();
                    break;
                case "5":
                    analysis.ShowMedian();
                    break;
                case "6":
                    analysis.ShowSorted();  
                    break;
                case "7":
                    analysis.ShowFiltered();
                    break;
                case "8":
                    analysis.ShowDay();
                    break;
                case "9":
                    analysis.ShowMostCommon();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }
}