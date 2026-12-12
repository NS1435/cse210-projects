using System;

// Main class for Industrial Republic.
// Handles user interaction, menus, campaign messages,
// and initialization of the starting economy.

class Program
{
    // Entry point of the program.
    static void Main(string[] args)
    {
        // Create the starting economy and display the introduction.
        Economy economy = CreateEconomy();
        ShowIntroduction();

        // Controls whether the main menu continues running.
        bool running = true;

        while (running)
        {
            ClearScreen();
            DisplayMenu(economy);

            // Receive the player's menu selection.
            // The ?? operator provides an empty string
            // if Console.ReadLine returns null.
            Console.Write("Select an option: ");
            string choice = Console.ReadLine() ?? "";

            ClearScreen();

            // Perform the action selected by the player.
            switch (choice)
            {
                case "1":
                    Console.WriteLine(economy.GetMarketReport());
                    break;

                case "2":
                    ViewRegions(economy);
                    break;

                case "3":
                    Construct(economy);
                    break;

                case "4":
                    Upgrade(economy);
                    break;

                case "5":
                    AdvanceTime(economy);
                    break;

                case "6":
                    // Save the current campaign to a text file.
                    Console.WriteLine(
                        economy.Save("campaign_save.txt"));
                    break;

                case "7":
                    // Restore a previously saved campaign.
                    Console.WriteLine(
                        economy.Load("campaign_save.txt"));
                    break;

                case "8":
                    // Ask for confirmation before replacing
                    // the current campaign with a new economy.
                    Console.Write("Start a new game? (y/n): ");
                    string answer = Console.ReadLine() ?? "";

                    // ToLower allows either uppercase or lowercase Y.
                    if (answer.ToLower() == "y")
                    {
                        economy = CreateEconomy();
                        ShowIntroduction();

                        // Return directly to the beginning
                        // of the main menu loop.
                        continue;
                    }

                    break;

                case "0":
                    // End the main menu loop and exit the program.
                    running = false;
                    Console.WriteLine("Thank you for playing!");
                    break;

                default:
                    // Handle unrecognized menu selections.
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            // Allow the player to read the results before
            // returning to the main menu.
            if (running)
            {
                Pause();
            }
        }
    }

    // Displays the national dashboard and available menu options.
    static void DisplayMenu(Economy economy)
    {
        DisplayTitle();

        // Economy provides the current national statistics.
        Console.WriteLine(economy.GetDashboard());

        Console.WriteLine("1. View Market");
        Console.WriteLine("2. View Regions");
        Console.WriteLine("3. Construct Industry");
        Console.WriteLine("4. Upgrade Industry");
        Console.WriteLine("5. Advance Time");
        Console.WriteLine("6. Save Game");
        Console.WriteLine("7. Load Game");
        Console.WriteLine("8. New Game");
        Console.WriteLine("0. Quit");

        Console.WriteLine();
    }

    // Displays the title used throughout the program.
    static void DisplayTitle()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("           INDUSTRIAL REPUBLIC");
        Console.WriteLine("==========================================");
        Console.WriteLine();
    }

    // Introduces the historical setting and campaign objectives.
    // Displayed when the program starts or a new game is created.
    static void ShowIntroduction()
    {
        ClearScreen();
        DisplayTitle();

        Console.WriteLine("United States of America, 1836");
        Console.WriteLine();

        Console.WriteLine("The Industrial Revolution is transforming");
        Console.WriteLine("the American economy.");
        Console.WriteLine();

        Console.WriteLine("As the nation's economic administrator,");
        Console.WriteLine("you must develop agriculture, mining,");
        Console.WriteLine("and manufacturing to improve national");
        Console.WriteLine("prosperity.");
        Console.WriteLine();

        // Explain the conditions required to win the campaign.
        Console.WriteLine("YOUR OBJECTIVES");
        Console.WriteLine();

        Console.WriteLine("  - Achieve a standard of living of 80.");
        Console.WriteLine("  - Accumulate $100,000 in the treasury.");
        Console.WriteLine("  - Maintain positive monthly profits.");
        Console.WriteLine("  - Complete these objectives by 1856.");
        Console.WriteLine();

        // Warn the player about the possibility of bankruptcy.
        Console.WriteLine("Manage your resources carefully.");
        Console.WriteLine("Poor investments may lead to bankruptcy.");
        Console.WriteLine();

        Console.WriteLine("==========================================");

        Console.Write("Press Enter to begin...");
        Console.ReadLine();
    }

    // Allows the player to select and examine a geographical region.
    static void ViewRegions(Economy economy)
    {
        Console.WriteLine(economy.GetRegionsMenu());

        int region = ReadNumber("Select region (0 to cancel): ");

        // Zero returns the player to the main menu.
        if (region == 0)
        {
            return;
        }

        // Subtract one because menu numbering starts at one,
        // while list indexing starts at zero.
        Console.WriteLine(economy.GetRegionReport(region - 1));
    }

    // Allows the player to construct an industry in a region.
    static void Construct(Economy economy)
    {
        // First, select the geographical region.
        Console.WriteLine(economy.GetRegionsMenu());

        int region = ReadNumber("Select region (0 to cancel): ");

        if (region == 0)
        {
            return;
        }

        // Display regional information to help the player
        // determine which industries can be constructed.
        Console.WriteLine(economy.GetRegionReport(region - 1));

        // Display available industries and their construction costs.
        Console.WriteLine(economy.GetBuildMenu());

        int industry = ReadNumber("Select industry (0 to cancel): ");

        if (industry == 0)
        {
            return;
        }

        // Economy checks regional capacity and available funds.
        // Program only receives and displays the result.
        string result = economy.Construct(region - 1, industry - 1);

        Console.WriteLine(result);
    }

    // Allows the player to upgrade an existing industry.
    static void Upgrade(Economy economy)
    {
        // Display all industries and their upgrade costs.
        Console.WriteLine(economy.GetIndustryMenu());

        int industry = ReadNumber("Select industry (0 to cancel): ");

        if (industry == 0)
        {
            return;
        }

        // Economy determines whether the upgrade is possible.
        string result = economy.Upgrade(industry - 1);

        Console.WriteLine(result);
    }

    // Allows the player to advance the economic simulation.
    static void AdvanceTime(Economy economy)
    {
        // Prevent time from advancing after campaign failure.
        if (economy.HasLost())
        {
            Console.WriteLine(
                "Campaign failed. Load or start a new game.");

            return;
        }

        // Allow the player to simulate between one and twelve months.
        int months = ReadNumber("Months to advance (1-12): ");

        // Validate the requested number of months.
        if (months < 1 || months > 12)
        {
            Console.WriteLine(
                "Please enter a number between 1 and 12.");

            return;
        }

        // Record whether victory was achieved before advancing time.
        // This prevents the victory screen from appearing repeatedly.
        bool previouslyWon = economy.HasWon();

        // Simulate each requested month individually.
        for (int i = 0; i < months; i++)
        {
            // Economy performs the monthly economic calculations.
            string result = economy.SimulateMonth();

            Console.WriteLine(result);

            // Stop advancing time if the campaign fails.
            if (economy.HasLost())
            {
                break;
            }

            // Stop advancing time when victory is first achieved.
            if (economy.HasWon() && !previouslyWon)
            {
                break;
            }
        }

        Console.WriteLine();

        // Display the appropriate campaign results.
        if (economy.HasLost())
        {
            ShowCampaignResults(economy);
        }
        else if (economy.HasWon() && !previouslyWon)
        {
            ShowCampaignResults(economy);
        }
        else
        {
            // Display updated statistics if the campaign continues.
            Console.WriteLine(economy.GetDashboard());
        }
    }

    // Displays the final results when the campaign is won or lost.
    static void ShowCampaignResults(Economy economy)
    {
        Console.WriteLine();
        Console.WriteLine("==========================================");

        // Bankruptcy takes priority over other campaign outcomes.
        if (economy.IsBankrupt())
        {
            Console.WriteLine("           NATIONAL BANKRUPTCY");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("The national treasury has been exhausted.");
            Console.WriteLine("Your economy can no longer support its");
            Console.WriteLine("industrial operating expenses.");
        }
        else if (economy.HasWon())
        {
            // Display the victory message.
            Console.WriteLine("     INDUSTRIAL PROSPERITY ACHIEVED");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("Congratulations!");
            Console.WriteLine();

            Console.WriteLine("You have successfully industrialized");
            Console.WriteLine("the American economy and achieved");
            Console.WriteLine("all national objectives.");
        }
        else
        {
            // Display the deadline failure message.
            Console.WriteLine("        CAMPAIGN DEADLINE REACHED");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine("The year is 1856.");
            Console.WriteLine();

            Console.WriteLine("The national economic objectives were");
            Console.WriteLine("not completed within the allotted time.");
        }

        // Display the final national economic statistics.
        Console.WriteLine();
        Console.WriteLine("FINAL CAMPAIGN RESULTS");
        Console.WriteLine("------------------------------------------");

        Console.WriteLine(economy.GetDashboard());

        Console.WriteLine("==========================================");

        // Failed campaigns cannot continue.
        // Successful campaigns may continue beyond the objectives.
        if (economy.HasLost())
        {
            Console.WriteLine(
                "Load a saved campaign or start a new game.");
        }
        else
        {
            Console.WriteLine(
                "You may continue developing your economy.");
        }

        Console.WriteLine("==========================================");
    }

    // Receives and validates numerical input from the player.
    static int ReadNumber(string prompt)
    {
        Console.Write(prompt);

        string input = Console.ReadLine() ?? "";

        int number;

        // TryParse attempts to convert text into an integer
        // without throwing an exception if the input is invalid.
        if (int.TryParse(input, out number))
        {
            return number;
        }
        else
        {
            // Return an invalid selection when conversion fails.
            return -1;
        }
    }

    // Pauses the program so the player can read the displayed results.
    static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }

    // Clears the console when running interactively.
    static void ClearScreen()
    {
        // Avoid clearing the console when output is redirected.
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }

    // Creates the complete starting economy.
    // Each region is initialized in a separate method
    // to keep the initialization process organized.
    static Economy CreateEconomy()
    {
        Economy economy = new Economy();

        CreateNewEngland(economy);
        CreateMiddleStates(economy);
        CreateChesapeake(economy);
        CreateSouthAtlantic(economy);
        CreateOldNorthwest(economy);
        CreateTransAppalachia(economy);
        CreateOldSouthwest(economy);
        CreateWesternTerritories(economy);

        return economy;
    }

    // ---------------------------------------------------------
    // GEOGRAPHICAL AND ECONOMIC INITIALIZATION
    // ---------------------------------------------------------
    //
    // Each region contains individual states and territories.
    //
    // State constructor arguments:
    // Name, Population, Wheat, Cotton, Iron, Coal
    //
    // Resource values are simplified ratings used to determine
    // regional industrial capacity.
    //
    // States provide geographical information, while regions
    // manage industrial development.
    //
    // Starting industries represent existing economic activity
    // and are included without charging construction costs.

    // Creates the New England region.
    static void CreateNewEngland(Economy economy)
    {
        Region region = new Region("New England");

        region.AddState(
            new State("Maine", 450000, 15, 0, 10, 0));

        region.AddState(
            new State("New Hampshire", 280000, 10, 0, 15, 0));

        region.AddState(
            new State("Vermont", 280000, 25, 0, 15, 0));

        region.AddState(
            new State("Massachusetts", 650000, 10, 0, 5, 0));

        region.AddState(
            new State("Rhode Island", 100000, 5, 0, 0, 0));

        region.AddState(
            new State("Connecticut", 300000, 15, 0, 15, 0));

        // New England begins with a textile manufacturing industry.
        region.AddIndustry(
            economy.CreateIndustry("Textile Mill", 1));

        economy.AddRegion(region);
    }

    // Creates the Middle States region.
    static void CreateMiddleStates(Economy economy)
    {
        Region region = new Region("Middle States");

        region.AddState(
            new State("New York", 2100000, 80, 0, 30, 5));

        region.AddState(
            new State("New Jersey", 350000, 25, 0, 25, 5));

        region.AddState(
            new State("Pennsylvania", 1500000, 40, 0, 85, 100));

        region.AddState(
            new State("Delaware", 75000, 15, 0, 0, 0));

        // The Middle States begin with iron and coal mining.
        region.AddIndustry(
            economy.CreateIndustry("Iron Mine", 1));

        region.AddIndustry(
            economy.CreateIndustry("Coal Mine", 1));

        economy.AddRegion(region);
    }

    // Creates the Chesapeake region.
    static void CreateChesapeake(Economy economy)
    {
        Region region = new Region("Chesapeake");

        region.AddState(
            new State("Maryland", 450000, 40, 0, 25, 30));

        region.AddState(
            new State("Virginia", 1300000, 70, 25, 45, 60));

        // This region begins without industries.
        economy.AddRegion(region);
    }

    // Creates the South Atlantic region.
    static void CreateSouthAtlantic(Economy economy)
    {
        Region region = new Region("South Atlantic");

        region.AddState(
            new State("North Carolina", 750000, 40, 45, 25, 10));

        region.AddState(
            new State("South Carolina", 580000, 15, 85, 10, 0));

        region.AddState(
            new State("Georgia", 650000, 15, 90, 15, 10));

        region.AddState(
            new State("Florida Territory", 45000, 5, 30, 0, 0));

        // The South Atlantic begins with cotton production.
        // This supplies the starting textile mill in New England.
        region.AddIndustry(
            economy.CreateIndustry("Cotton Farm", 1));

        economy.AddRegion(region);
    }

    // Creates the Old Northwest region.
    static void CreateOldNorthwest(Economy economy)
    {
        Region region = new Region("Old Northwest");

        region.AddState(
            new State("Ohio", 1250000, 85, 0, 40, 80));

        region.AddState(
            new State("Indiana", 550000, 90, 0, 20, 60));

        region.AddState(
            new State("Illinois", 350000, 100, 0, 15, 70));

        // The Old Northwest begins with wheat production
        // to provide food for the national population.
        region.AddIndustry(
            economy.CreateIndustry("Wheat Farm", 1));

        economy.AddRegion(region);
    }

    // Creates the Trans-Appalachia region.
    static void CreateTransAppalachia(Economy economy)
    {
        Region region = new Region("Trans-Appalachia");

        region.AddState(
            new State("Kentucky", 750000, 65, 10, 35, 70));

        region.AddState(
            new State("Tennessee", 750000, 55, 35, 50, 60));

        // This region begins without industries.
        economy.AddRegion(region);
    }

    // Creates the Old Southwest region.
    static void CreateOldSouthwest(Economy economy)
    {
        Region region = new Region("Old Southwest");

        region.AddState(
            new State("Alabama", 450000, 20, 95, 50, 45));

        region.AddState(
            new State("Mississippi", 300000, 15, 100, 5, 5));

        region.AddState(
            new State("Louisiana", 300000, 10, 70, 0, 0));

        // This region begins without industries.
        economy.AddRegion(region);
    }

    // Creates the Western Territories region.
    static void CreateWesternTerritories(Economy economy)
    {
        Region region = new Region("Western Territories");

        region.AddState(
            new State("Missouri", 300000, 65, 10, 50, 40));

        region.AddState(
            new State("Arkansas Territory", 70000, 30, 40, 20, 15));

        region.AddState(
            new State("Michigan Territory", 150000, 40, 0, 50, 10));

        region.AddState(
            new State("Unorganized West", 50000, 80, 0, 30, 30));

        // This region begins without industries.
        economy.AddRegion(region);
    }
}