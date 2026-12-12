public class TemperatureAnalysis
{
    // Array med plats för varje dag i maj
    private int[] temperatures = new int[31];

    // Konstruktor som fyller arrayen när objektet skapas
    public TemperatureAnalysis()
    {
        Random random = new Random();

        // Fyller arrayen med slumpvalda temperaturer mellan 5-25 för att få varierad testdata utan att behöva fylla i det manuellt
        for (int i = 0; i < temperatures.Length; i++)
        {
            temperatures[i] = random.Next(5, 26);
        }

    }

    // Visar temperaturen för varje dag i maj
    public void ShowTemperatures()
    {
        Console.WriteLine("\n=== Temperaturer i maj ===");

        for (int i = 0; i < temperatures.Length; i++)
        {
            Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
        }
    }

    // Beräknar och visar medeltemperaturen för maj
    public void ShowAverage()
    {
        double sum = 0;

        // Summerar alla temperaturer i arrayen
        for (int i = 0; i < temperatures.Length; i++)
        {
            sum += temperatures[i];
        }

        // Dividerar summan med antalet dagar
        double average = sum / temperatures.Length;

        Console.WriteLine($"Medeltemperatur: {average:F2} °C");
    }

    // Hittar och visar den högsta temperaturen
    public void ShowHighest()
    {
        int highest = temperatures[0];

        // Letar efter den högsta temperaturen
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] > highest)
            {
                highest = temperatures[i];
            }
        }

        Console.WriteLine($"Högsta temperatur: {highest} °C");

        // Visar alla dagar med den högsta temperaturen
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] == highest)
            {
                Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
            }
        }
    }

    // Hittar och visar den lägsta temperaturen
    public void ShowLowest()
    {
        int lowest = temperatures[0];

        // Letar efter den lägsta temperaturen
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] < lowest)
            {
                lowest = temperatures[i];
            }
        }

        Console.WriteLine($"Lägsta temperatur: {lowest} °C");

        // Visar alla dagar med den lägsta temperaturen
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] == lowest)
            {
                Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
            }
        }
    }

    // Beräknar och visar mediantemperaturen
    public void ShowMedian()
    {
        // Kopierar arrayen för att behålla originalets ordning
        int[] sorted = (int[])temperatures.Clone();

        // Sorterar kopian i stigande ordning
        Array.Sort(sorted);

        // Hämtar det mittersta värdet
        int median = sorted[sorted.Length / 2];

        Console.WriteLine($"Mediantemperatur: {median} °C");
    }


    // Sorterar temperaturerna utan att ändra originalarrayen
    public void ShowSorted()
    {
        // Skapar en kopia av temperaturerna
        int[] sorted = (int[])temperatures.Clone();

        // Skapar en array som innehåller dagarnas datum
        int[] days = new int[temperatures.Length];

        for (int i = 0; i < days.Length; i++)
        {
            days[i] = i + 1;
        }

        Console.WriteLine("1. Stigande ordning");
        Console.WriteLine("2. Fallande ordning");
        Console.Write("Ange ditt val: ");

        string choice = Console.ReadLine();

        // Sorterar temperaturerna och motsvarande dagar tillsammans
        Array.Sort(sorted, days);

        // Vänder på båda arrayerna vid fallande ordning
        if (choice == "2")
        {
            Array.Reverse(sorted);
            Array.Reverse(days);
        }
        else if (choice != "1")
        {
            Console.WriteLine("Ogiltigt val.");
            return;
        }

        // Skriver ut temperaturerna tillsammans med rätt datum
        for (int i = 0; i < sorted.Length; i++)
        {
            Console.WriteLine($"{days[i]} maj: {sorted[i]} °C");
        }
    }

    // Visar alla dagar med temperatur över ett angivet värde
    public void ShowFiltered()
    {
        Console.Write("Ange ett tröskelvärde: ");

        // Kontrollerar att användaren anger ett giltigt heltal
        if (!int.TryParse(Console.ReadLine(), out int threshold))
        {
            Console.WriteLine("Ogiltig inmatning.");
            return;
        }

        bool found = false;

        // Går igenom alla temperaturer och jämför med tröskelvärdet
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (temperatures[i] > threshold)
            {
                Console.WriteLine($"{i + 1} maj: {temperatures[i]} °C");
                found = true;
            }
        }

        // Meddelar användaren om inga temperaturer överstiger värdet
        if (!found)
        {
            Console.WriteLine("Inga temperaturer överstiger tröskelvärdet.");
        }
    }

    // Visar temperaturen för en vald dag och närliggande dagar.
    public void ShowDay()
    {
        int day;

        Console.Write("Ange en dag i maj (1-31): ");

        // Upprepar inmatningen tills användaren anger en giltig dag.
        while (!int.TryParse(Console.ReadLine(), out day) || day < 1 || day > 31)
        {
            Console.Write("Ogiltig dag. Ange en dag mellan 1 och 31: ");
        }

        // Omvandlar dagen till arrayens index.
        int index = day - 1;

        // Visar temperaturen för den valda dagen.
        Console.WriteLine($"{day} maj: {temperatures[index]} °C");

        // Visar temperaturen för föregående dag om den finns.
        if (day > 1)
        {
            Console.WriteLine($"Dagen före: {temperatures[index - 1]} °C");
        }
        else
        {
            Console.WriteLine("Det finns ingen föregående dag i maj.");
        }

        // Visar temperaturen för nästa dag om den finns.
        if (day < 31)
        {
            Console.WriteLine($"Dagen efter: {temperatures[index + 1]} °C");
        }
        else
        {
            Console.WriteLine("Det finns ingen efterföljande dag i maj.");
        }
    }

    // Hittar och visar de vanligast förekommande temperaturerna
    public void ShowMostCommon()
    {
        int[] counts = new int[temperatures.Length];
        int maxCount = 0;

        // Räknar hur många gånger varje temperatur förekommer
        for (int i = 0; i < temperatures.Length; i++)
        {
            for (int j = 0; j < temperatures.Length; j++)
            {
                if (temperatures[i] == temperatures[j])
                {
                    counts[i]++;
                }
            }

            // Sparar det högsta antalet förekomster
            if (counts[i] > maxCount)
            {
                maxCount = counts[i];
            }
        }

        // Kontrollerar om alla temperaturer är unika
        if (maxCount == 1)
        {
            Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
            return;
        }

        Console.WriteLine("Vanligast förekommande temperaturer:");

        // Visar alla temperaturer som förekommer flest gånger
        for (int i = 0; i < temperatures.Length; i++)
        {
            if (counts[i] == maxCount)
            {
                Console.WriteLine($"{temperatures[i]} °C ({maxCount} gånger)");

                // Förhindrar att samma temperatur skrivs ut flera gånger
                for (int j = i + 1; j < temperatures.Length; j++)
                {
                    if (temperatures[j] == temperatures[i])
                    {
                        counts[j] = 0;
                    }
                }
            }
        }
    }


}