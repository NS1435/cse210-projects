using System;

class Program
{
    static void Main(string[] args)
    {
        Economy economy = CreateStartingEconomy();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          INDUSTRIAL REPUBLIC");
            Console.WriteLine("       United States of America");
            Console.WriteLine("========================================");

            Console.WriteLine(economy.GetDateString());
            Console.WriteLine($"Treasury: ${economy.GetFunds():N2}");
            Console.WriteLine();

            Console.WriteLine("1. View National Economy");
            Console.WriteLine("2. View States and Industries");
            Console.WriteLine("3. View Commodities");
            Console.WriteLine("4. Advance One Month");
            Console.WriteLine("5. Advance One Year");
            Console.WriteLine("6. Upgrade Industry");
            Console.WriteLine("7. Construct Industry");
            Console.WriteLine("8. Save Game");
            Console.WriteLine("9. Load Game");
            Console.WriteLine("0. Quit");
            Console.WriteLine();

            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine(economy.GetEconomyReport());
                    break;

                case "2":
                    Console.WriteLine(economy.GetStatesReport());
                    break;

                case "3":
                    Console.WriteLine(economy.GetGoodsReport());
                    break;

                case "4":
                    Console.WriteLine(economy.SimulateMonth());
                    break;

                case "5":
                    for (int i = 0; i < 12; i++)
                    {
                        Console.WriteLine(economy.SimulateMonth());
                    }
                    break;

                case "6":
                    UpgradeIndustry(economy);
                    break;

                case "7":
                    ConstructIndustry(economy);
                    break;

                case "8":
                    Console.WriteLine(economy.Save("savegame.txt"));
                    break;

                case "9":
                    Console.WriteLine(economy.Load("savegame.txt"));
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        Console.WriteLine("Thank you for playing Industrial Republic.");
    }

    // ========================================
    // UPGRADE INDUSTRY MENU
    // ========================================

    static void UpgradeIndustry(Economy economy)
    {
        Console.WriteLine("Available Industries:");
        Console.WriteLine(economy.GetIndustryListReport());

        Console.Write("Industry number to upgrade (0 to cancel): ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        if (number == 0)
        {
            Console.WriteLine("Upgrade cancelled.");
            return;
        }

        Console.WriteLine(economy.UpgradeIndustry(number - 1));
    }

    // ========================================
    // CONSTRUCT INDUSTRY MENU
    // ========================================

    static void ConstructIndustry(Economy economy)
    {
        Console.WriteLine("Available States:");
        Console.WriteLine(economy.GetStatesMenu());

        Console.Write("State number (0 to cancel): ");

        if (!int.TryParse(Console.ReadLine(), out int stateNumber))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        if (stateNumber == 0)
        {
            Console.WriteLine("Construction cancelled.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Available Industries:");
        Console.WriteLine(economy.GetBuildMenu());

        Console.Write("Industry type number (0 to cancel): ");

        if (!int.TryParse(Console.ReadLine(), out int typeNumber))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        if (typeNumber == 0)
        {
            Console.WriteLine("Construction cancelled.");
            return;
        }

        Console.WriteLine(
            economy.ConstructIndustry(stateNumber - 1, typeNumber - 1));
    }

    // ========================================
    // STARTING WORLD
    // ========================================

    static Economy CreateStartingEconomy()
    {
        Economy economy = new Economy(50000m, 1836);

        // Create national commodities.

        economy.AddGood(new Good("Wheat", 10m));
        economy.AddGood(new Good("Cotton", 15m));
        economy.AddGood(new Good("Iron", 20m));
        economy.AddGood(new Good("Coal", 15m));
        economy.AddGood(new Good("Clothes", 40m));

        // Create Pennsylvania.

        State pennsylvania = new State("Pennsylvania");

        pennsylvania.AddIndustry(
            new Mine("Iron Mine", 1, 400m, 50, "Iron"));

        pennsylvania.AddIndustry(
            new Mine("Coal Mine", 1, 300m, 80, "Coal"));

        // Create Massachusetts.

        State massachusetts = new State("Massachusetts");

        massachusetts.AddIndustry(
            new Factory("Textile Mill", 1, 300m, 50,
                "Cotton", 100, "Clothes"));

        // Create Georgia.

        State georgia = new State("Georgia");

        georgia.AddIndustry(
            new Farm("Cotton Farm", 1, 500m, 100, "Cotton"));

        // Create Illinois.

        State illinois = new State("Illinois");

        illinois.AddIndustry(
            new Farm("Wheat Farm", 1, 400m, 100, "Wheat"));

        // Add states to the national economy.

        economy.AddState(pennsylvania);
        economy.AddState(massachusetts);
        economy.AddState(georgia);
        economy.AddState(illinois);

        return economy;
    }
}