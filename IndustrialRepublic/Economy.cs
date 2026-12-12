using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

// Manages the national economy.
// Coordinates regions, industries, commodities, finances,
// monthly simulation, campaign objectives, and saved games.

public class Economy
{
    // Current amount of money in the national treasury.
    private decimal _funds;

    // Profit or loss from the most recent month.
    private decimal _profit;

    // National standard of living on a scale from 0 to 100.
    private decimal _living;

    // Determines whether monthly statistics are available.
    private bool _hasSimulated;

    // Records whether the campaign objectives have been achieved.
    private bool _won;

    // Current campaign date and deadline.
    private DateTime _date;
    private DateTime _deadline;

    // Stores all geographical regions in the economy.
    private List<Region> _regions;

    // Stores national commodities by their names.
    private Dictionary<string, Good> _goods;

    // Available industry types and their construction costs.
    // Each industry corresponds to the cost at the same array index.
    private string[] _types =
    {
        "Wheat Farm",
        "Cotton Farm",
        "Iron Mine",
        "Coal Mine",
        "Textile Mill"
    };

    private decimal[] _costs =
    {
        5000m,
        6000m,
        8000m,
        8000m,
        10000m
    };

    // Initializes a new national economy.
    public Economy()
    {
        // Starting treasury and economic statistics.
        _funds = 25000m;
        _profit = 0;
        _living = 0;

        // No months have been simulated or objectives completed.
        _hasSimulated = false;
        _won = false;

        // The campaign begins in 1836 and ends in 1856.
        _date = new DateTime(1836, 1, 1);
        _deadline = new DateTime(1856, 1, 1);

        // Initialize the regional and commodity collections.
        _regions = new List<Region>();
        _goods = new Dictionary<string, Good>();

        // Create each national commodity with its fixed unit price.
        _goods.Add("Wheat", new Good("Wheat", 8m));
        _goods.Add("Cotton", new Good("Cotton", 12m));
        _goods.Add("Iron", new Good("Iron", 12m));
        _goods.Add("Coal", new Good("Coal", 10m));
        _goods.Add("Clothes", new Good("Clothes", 30m));
    }

    // Adds a geographical region to the national economy.
    public void AddRegion(Region region)
    {
        _regions.Add(region);
    }

    // Calculates the total national population.
    // Each region calculates its own population from its states.
    public int GetPopulation()
    {
        int population = 0;

        foreach (Region region in _regions)
        {
            population += region.GetPopulation();
        }

        return population;
    }

    // Returns whether the campaign objectives have been achieved.
    public bool HasWon()
    {
        return _won;
    }

    // Determines whether the national treasury is bankrupt.
    public bool IsBankrupt()
    {
        if (_funds < 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // Determines whether the campaign has failed.
    // Failure occurs through bankruptcy or reaching the deadline
    // without completing the national objectives.
    public bool HasLost()
    {
        if (IsBankrupt())
        {
            return true;
        }

        if (_date >= _deadline && !_won)
        {
            return true;
        }

        return false;
    }

    // Checks whether all three victory requirements are satisfied.
    // Once victory is achieved, the player may continue playing.
    private void CheckVictory()
    {
        if (_living >= 80 && _funds >= 100000 && _profit > 0)
        {
            _won = true;
        }
    }

    // Creates the national dashboard displayed on the main menu.
    public string GetDashboard()
    {
        string report = "";

        // Display the current date, treasury, and population.
        report += $"Date: {_date:MMMM yyyy}\n";
        report += $"Treasury: ${_funds:N2}\n";
        report += $"Population: {GetPopulation():N0}\n";
        report += $"Deadline: {_deadline:MMMM yyyy}\n";

        // Monthly statistics are only available after simulation.
        if (_hasSimulated)
        {
            report += $"Monthly Profit: ${_profit:N2}\n";
            report += $"Standard of Living: {_living:F2}/100\n";
        }
        else
        {
            report += "Advance time to update statistics.\n";
        }

        // Display progress toward the national objectives.
        report += "\nNATIONAL OBJECTIVES\n";
        report += $"Standard of Living: {_living:F2}/80\n";
        report += $"Treasury: ${_funds:N0}/$100,000\n";
        report += "Maintain positive monthly profit.\n";

        // Display the current campaign outcome.
        // Bankruptcy takes priority over other outcomes.
        if (IsBankrupt())
        {
            report += "\nNATIONAL BANKRUPTCY\n";
        }
        else if (_won)
        {
            report += "\nINDUSTRIAL PROSPERITY ACHIEVED!\n";
        }
        else if (HasLost())
        {
            report += "\nCAMPAIGN DEADLINE REACHED\n";
        }

        return report;
    }

    // Creates a table of national commodity statistics.
    public string GetMarketReport()
    {
        // Prevent displaying market statistics before simulation.
        if (!_hasSimulated)
        {
            return "Advance time to update market statistics.";
        }

        string report = "\nNATIONAL MARKET\n\n";

        // Create aligned column headings for the market table.
        report += $"{"Commodity",-12}{"Supply",10}{"Demand",10}{"Shortage",10}\n";
        report += "------------------------------------------\n";

        // Each commodity provides its own formatted statistics.
        foreach (Good good in _goods.Values)
        {
            report += good.GetDisplayString() + "\n";
        }

        return report;
    }

    // Creates a numbered menu of all geographical regions.
    public string GetRegionsMenu()
    {
        string report = "\nREGIONS\n\n";

        for (int i = 0; i < _regions.Count; i++)
        {
            // Add one because menu numbering begins at one,
            // while list indexing begins at zero.
            report += $"{i + 1}. {_regions[i].GetName()}\n";
        }

        return report;
    }

    // Returns a detailed report for a selected region.
    public string GetRegionReport(int index)
    {
        // Validate the index before accessing the list.
        if (index < 0 || index >= _regions.Count)
        {
            return "Invalid region.";
        }

        // Region is responsible for creating its own report.
        return _regions[index].GetDisplayString();
    }

    // Creates a menu of available industries and construction costs.
    public string GetBuildMenu()
    {
        string report = "\nAVAILABLE INDUSTRIES\n\n";

        for (int i = 0; i < _types.Length; i++)
        {
            report += $"{i + 1}. {_types[i]} - ${_costs[i]:N0}\n";
        }

        return report;
    }

    // Creates an industry using its name and development level.
    // Centralizing industry creation prevents repeating the same
    // production rates and costs throughout the program.
    public Industry CreateIndustry(string type, int level)
    {
        switch (type)
        {
            // Farm and mine constructor arguments:
            // Name, output, level, production rate,
            // monthly operating cost, and base upgrade cost.

            case "Wheat Farm":
                return new Farm(
                    "Wheat Farm", "Wheat",
                    level, 100, 500m, 2000m);

            case "Cotton Farm":
                return new Farm(
                    "Cotton Farm", "Cotton",
                    level, 100, 400m, 2500m);

            case "Iron Mine":
                return new Mine(
                    "Iron Mine", "Iron",
                    level, 50, 400m, 3000m);

            case "Coal Mine":
                return new Mine(
                    "Coal Mine", "Coal",
                    level, 80, 500m, 3000m);

            // Factories also require an input commodity
            // and an input amount per industrial level.
            case "Textile Mill":
                return new Factory(
                    "Textile Mill", "Clothes",
                    level, 50, 700m, 4000m,
                    "Cotton", 100);

            // Reject industry names that are not recognized.
            default:
                throw new ArgumentException("Unknown industry.");
        }
    }

    // Constructs a new level-one industry in a selected region.
    public string Construct(int regionIndex, int typeIndex)
    {
        // Prevent construction after campaign failure.
        if (HasLost())
        {
            return "The campaign has ended.";
        }

        // Validate the selected region.
        if (regionIndex < 0 || regionIndex >= _regions.Count)
        {
            return "Invalid region.";
        }

        // Validate the selected industry type.
        if (typeIndex < 0 || typeIndex >= _types.Length)
        {
            return "Invalid industry.";
        }

        // Retrieve the region and create the proposed industry.
        Region region = _regions[regionIndex];
        Industry industry = CreateIndustry(_types[typeIndex], 1);

        // Check whether the region has enough natural resources.
        if (!region.CanExpand(industry))
        {
            return "Regional resource capacity reached or unavailable.";
        }

        // Retrieve the construction cost.
        decimal cost = _costs[typeIndex];

        // Prevent construction if the treasury cannot afford it.
        if (_funds < cost)
        {
            return "Insufficient funds.";
        }

        // Deduct the construction cost and add the industry.
        _funds -= cost;
        region.AddIndustry(industry);

        return $"{industry.GetName()} constructed in {region.GetName()}.";
    }

    // Collects industries from every region into one national list.
    // The list contains farms, mines, and factories through
    // their shared parent class, Industry.
    private List<Industry> GetIndustries()
    {
        List<Industry> industries = new List<Industry>();

        foreach (Region region in _regions)
        {
            foreach (Industry industry in region.GetIndustries())
            {
                industries.Add(industry);
            }
        }

        return industries;
    }

    // Creates a numbered menu of all national industries.
    // Displays their location, production capacity, and upgrade cost.
    public string GetIndustryMenu()
    {
        string report = "\nNATIONAL INDUSTRIES\n\n";
        int number = 1;

        foreach (Region region in _regions)
        {
            foreach (Industry industry in region.GetIndustries())
            {
                report += $"{number}. {region.GetName()} | ";
                report += industry.GetDisplayString();
                report += $" | Upgrade: ${industry.GetUpgradeCost():N0}\n";

                number++;
            }
        }

        return report;
    }

    // Upgrades an existing industry by one development level.
    public string Upgrade(int index)
    {
        // Prevent upgrades after campaign failure.
        if (HasLost())
        {
            return "The campaign has ended.";
        }

        int number = 0;

        // Search industries in the same order used by the menu.
        foreach (Region region in _regions)
        {
            foreach (Industry industry in region.GetIndustries())
            {
                if (number == index)
                {
                    // Check whether another level can be supported.
                    if (!region.CanExpand(industry))
                    {
                        return "Regional resource capacity reached.";
                    }

                    // Calculate the cost of the next level.
                    decimal cost = industry.GetUpgradeCost();

                    // Check whether the treasury can afford the upgrade.
                    if (_funds < cost)
                    {
                        return "Insufficient funds.";
                    }

                    // Deduct the cost and increase the industry level.
                    _funds -= cost;
                    industry.Upgrade();

                    return $"{industry.GetName()} upgraded to level {industry.GetLevel()}.";
                }

                number++;
            }
        }

        // No industry matched the requested index.
        return "Invalid industry.";
    }

    // Resets market statistics and calculates monthly consumer demand.
    private void ResetMarket()
    {
        // Clear the previous month's commodity statistics.
        foreach (Good good in _goods.Values)
        {
            good.Reset(0);
        }

        // Convert the national population into thousands of people.
        decimal population = GetPopulation() / 1000m;

        // Calculate consumer demand using fixed population ratios.
        // Math.Ceiling rounds demand upward to a whole unit.
        int wheatDemand = (int)Math.Ceiling(population * 0.10m);
        int coalDemand = (int)Math.Ceiling(population * 0.05m);
        int clothesDemand = (int)Math.Ceiling(population * 0.04m);
        int ironDemand = (int)Math.Ceiling(population * 0.02m);

        // Assign consumer demand to each commodity.
        _goods["Wheat"].Reset(wheatDemand);
        _goods["Coal"].Reset(coalDemand);
        _goods["Clothes"].Reset(clothesDemand);
        _goods["Iron"].Reset(ironDemand);

        // Cotton has no direct consumer demand.
        // Its demand comes from textile mills during production.
    }

    // Simulates production from all national industries.
    private void ProduceGoods()
    {
        List<Industry> industries = GetIndustries();

        // Stage 1: Farms and mines produce raw materials.
        foreach (Industry industry in industries)
        {
            if (industry.GetStage() == 1)
            {
                industry.Produce(_goods);
            }
        }

        // Stage 2: Factories consume raw materials
        // and produce finished goods.
        foreach (Industry industry in industries)
        {
            if (industry.GetStage() == 2)
            {
                industry.Produce(_goods);
            }
        }

        // Polymorphism allows the same Produce method call
        // to perform different actions depending on industry type.
    }

    // Calculates total national revenue from commodity sales.
    private decimal CalculateRevenue()
    {
        decimal revenue = 0;

        // Each commodity handles its own domestic and export sales.
        foreach (Good good in _goods.Values)
        {
            revenue += good.Sell();
        }

        return revenue;
    }

    // Calculates total monthly industrial operating expenses.
    private decimal CalculateExpenses()
    {
        decimal expenses = 0;

        foreach (Industry industry in GetIndustries())
        {
            expenses += industry.GetOperatingCost();
        }

        return expenses;
    }

    // Calculates the national standard of living.
    private void CalculateLiving()
    {
        // Retrieve the proportion of consumer demand satisfied
        // for each essential commodity.
        decimal wheat = _goods["Wheat"].GetSatisfaction();
        decimal coal = _goods["Coal"].GetSatisfaction();
        decimal clothes = _goods["Clothes"].GetSatisfaction();

        // Food contributes 50% of the standard of living.
        decimal food = 0.50m * wheat;

        // Heating contributes 20% of the standard of living.
        decimal heating = 0.20m * coal;

        // Clothing contributes 30% of the standard of living.
        decimal clothing = 0.30m * clothes;

        // Convert the combined satisfaction value to a 0-100 scale.
        _living = (food + heating + clothing) * 100m;
    }

    // Advances the national economy by one month.
    // Coordinates the individual steps of the economic simulation.
    public string SimulateMonth()
    {
        // Prevent simulation after campaign failure.
        if (HasLost())
        {
            return "The campaign has ended.";
        }

        // Step 1: Reset the market and calculate consumer demand.
        ResetMarket();

        // Step 2: Produce raw materials and manufactured goods.
        ProduceGoods();

        // Step 3: Calculate revenue and operating expenses.
        decimal revenue = CalculateRevenue();
        decimal expenses = CalculateExpenses();

        // Step 4: Calculate profit and update the national treasury.
        _profit = revenue - expenses;
        _funds += _profit;

        // Step 5: Calculate the national standard of living.
        CalculateLiving();

        // Monthly statistics are now available.
        _hasSimulated = true;

        // Step 6: Check whether the campaign objectives are achieved.
        CheckVictory();

        // Create a summary of the completed month.
        string result =
            $"{_date:MMMM yyyy}: Profit ${_profit:N2} | Prosperity {_living:F2}/100";

        // Step 7: Advance the campaign date by one month.
        _date = _date.AddMonths(1);

        return result;
    }

    // Saves the current campaign to a text file.
    public string Save(string filename)
    {
        try
        {
            List<string> lines = new List<string>();

            // The first line stores national campaign information.
            // InvariantCulture keeps the decimal format consistent.
            // Format: Treasury|Month|Year|Victory
            lines.Add(
                $"{_funds.ToString(CultureInfo.InvariantCulture)}|{_date.Month}|{_date.Year}|{_won}");

            // Save every industry and its regional location.
            // Format: RegionIndex|IndustryName|Level
            for (int i = 0; i < _regions.Count; i++)
            {
                foreach (Industry industry in _regions[i].GetIndustries())
                {
                    lines.Add(
                        $"{i}|{industry.GetName()}|{industry.GetLevel()}");
                }
            }

            // Write all campaign information to the file.
            // An existing save file is replaced.
            File.WriteAllLines(filename, lines);

            return "Game saved.";
        }
        catch (Exception ex)
        {
            // Report file errors without crashing the program.
            return $"Save failed: {ex.Message}";
        }
    }

    // Loads a previously saved campaign from a text file.
    public string Load(string filename)
    {
        try
        {
            // Read every line of the saved campaign.
            string[] lines = File.ReadAllLines(filename);

            // Reject an empty save file.
            if (lines.Length == 0)
            {
                return "Load failed: Save file is empty.";
            }

            // Separate the national information using the | character.
            string[] header = lines[0].Split('|');

            // The header must contain exactly four values.
            if (header.Length != 4)
            {
                return "Load failed: Invalid save file.";
            }

            // Convert saved text into the appropriate data types.
            decimal funds = decimal.Parse(
                header[0], CultureInfo.InvariantCulture);

            int month = int.Parse(header[1]);
            int year = int.Parse(header[2]);
            bool won = bool.Parse(header[3]);

            DateTime date = new DateTime(year, month, 1);

            // Reject dates before the campaign's starting date.
            if (date < new DateTime(1836, 1, 1))
            {
                return "Load failed: Invalid campaign date.";
            }

            // Create temporary industry lists for each region.
            // This allows the entire save file to be validated
            // before replacing the current campaign.
            List<List<Industry>> loadedIndustries =
                new List<List<Industry>>();

            foreach (Region region in _regions)
            {
                loadedIndustries.Add(new List<Industry>());
            }

            // Begin at line one because line zero is the header.
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                // Each industry record must contain three values.
                if (parts.Length != 3)
                {
                    return "Load failed: Invalid industry data.";
                }

                int regionIndex = int.Parse(parts[0]);
                string type = parts[1];
                int level = int.Parse(parts[2]);

                // Validate the region and industry level.
                if (regionIndex < 0 ||
                    regionIndex >= _regions.Count ||
                    level < 1)
                {
                    return "Load failed: Invalid industry values.";
                }

                // Recreate the saved industry.
                Industry industry = CreateIndustry(type, level);

                // Farms and mines must obey regional resource limits.
                // Factories are exempt from these limits.
                if (industry.GetStage() == 1)
                {
                    string resource = industry.GetOutputGood();

                    // Begin with the level of the industry being loaded.
                    int usedCapacity = level;

                    // Add levels from other loaded industries
                    // that produce the same resource in this region.
                    foreach (Industry existing in loadedIndustries[regionIndex])
                    {
                        if (existing.GetOutputGood() == resource)
                        {
                            usedCapacity += existing.GetLevel();
                        }
                    }

                    // Reject saves that exceed regional capacity.
                    if (usedCapacity >
                        _regions[regionIndex].GetCapacity(resource))
                    {
                        return "Load failed: Regional capacity exceeded.";
                    }
                }

                // Store the validated industry temporarily.
                loadedIndustries[regionIndex].Add(industry);
            }

            // All saved information has now been validated.
            // Replace existing industries with the loaded industries.
            for (int i = 0; i < _regions.Count; i++)
            {
                _regions[i].ClearIndustries();

                foreach (Industry industry in loadedIndustries[i])
                {
                    _regions[i].AddIndustry(industry);
                }
            }

            // Restore the national treasury, date, and victory status.
            _funds = funds;
            _date = date;
            _won = won;

            // Monthly statistics are not stored in the save file.
            // They will be recalculated when time advances.
            _profit = 0;
            _living = 0;
            _hasSimulated = false;

            // Clear previous commodity statistics.
            foreach (Good good in _goods.Values)
            {
                good.Reset(0);
            }

            return "Game loaded. Advance time to update statistics.";
        }
        catch (Exception ex)
        {
            // Handle missing files, invalid numbers, invalid dates,
            // unknown industries, and other loading errors.
            return $"Load failed: {ex.Message}";
        }
    }
}