using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

public class Economy
{
    private decimal _funds;
    private Dictionary<string, Good> _goods;
    private List<State> _states;
    private int _month;
    private int _year;

    private string[] _monthNames =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    private string[] _buildableTypes =
    {
        "Wheat Farm",
        "Cotton Farm",
        "Iron Mine",
        "Coal Mine",
        "Textile Mill"
    };

    public Economy(decimal startingFunds, int startYear)
    {
        _funds = startingFunds;
        _goods = new Dictionary<string, Good>();
        _states = new List<State>();
        _month = 1;
        _year = startYear;
    }

    // ========================================
    // BASIC ECONOMY MANAGEMENT
    // ========================================

    public void AddGood(Good good)
    {
        _goods[good.GetName()] = good;
    }

    public void AddState(State state)
    {
        _states.Add(state);
    }

    public decimal GetFunds()
    {
        return _funds;
    }

    public string GetDateString()
    {
        return $"{_monthNames[_month - 1]} {_year}";
    }

    // ========================================
    // ECONOMIC REPORTS
    // ========================================

    public string GetEconomyReport()
    {
        int industryCount = 0;
        decimal monthlyCost = 0m;

        foreach (State state in _states)
        {
            industryCount += state.GetIndustries().Count;
            monthlyCost += state.GetTotalOperatingCost();
        }

        return $"Date: {GetDateString()}\n" +
               $"Treasury: ${_funds:N2}\n" +
               $"States: {_states.Count}\n" +
               $"Industries: {industryCount}\n" +
               $"Monthly operating costs: ${monthlyCost:N2}";
    }

    public string GetStatesReport()
    {
        string result = "";

        foreach (State state in _states)
        {
            result += state.GetDisplayString() + "\n";
        }

        return result;
    }

    public string GetGoodsReport()
    {
        string result = "";

        foreach (Good good in _goods.Values)
        {
            result += good.GetDisplayString() + "\n";
        }

        return result;
    }

    // ========================================
    // INDUSTRY UPGRADES
    // ========================================

    public List<Industry> GetAllIndustries()
    {
        List<Industry> all = new List<Industry>();

        foreach (State state in _states)
        {
            all.AddRange(state.GetIndustries());
        }

        return all;
    }

    public string GetIndustryListReport()
    {
        string result = "";
        int number = 1;

        foreach (State state in _states)
        {
            foreach (Industry industry in state.GetIndustries())
            {
                result += $"{number}. {state.GetName()} - " +
                          $"{industry.GetDisplayString()}, " +
                          $"upgrade ${industry.GetUpgradeCost():N2}\n";

                number++;
            }
        }

        return result;
    }

    public string UpgradeIndustry(int index)
    {
        List<Industry> all = GetAllIndustries();

        if (index < 0 || index >= all.Count)
        {
            return "Invalid industry.";
        }

        Industry industry = all[index];
        decimal cost = industry.GetUpgradeCost();

        if (cost > _funds)
        {
            return $"Not enough funds. Upgrade costs ${cost:N2}.";
        }

        _funds -= cost;
        industry.Upgrade();

        return $"{industry.GetName()} upgraded to level " +
               $"{industry.GetLevel()} for ${cost:N2}.";
    }

    // ========================================
    // INDUSTRY CONSTRUCTION
    // ========================================

    private decimal GetConstructionCost(string type)
    {
        switch (type)
        {
            case "Wheat Farm":
                return 5000m;

            case "Cotton Farm":
                return 7500m;

            case "Iron Mine":
                return 10000m;

            case "Coal Mine":
                return 10000m;

            case "Textile Mill":
                return 15000m;

            default:
                return 0m;
        }
    }

    private Industry CreateIndustry(string type)
    {
        switch (type)
        {
            case "Wheat Farm":
                return new Farm(
                    "Wheat Farm", 1, 400m, 100, "Wheat");

            case "Cotton Farm":
                return new Farm(
                    "Cotton Farm", 1, 500m, 100, "Cotton");

            case "Iron Mine":
                return new Mine(
                    "Iron Mine", 1, 400m, 50, "Iron");

            case "Coal Mine":
                return new Mine(
                    "Coal Mine", 1, 300m, 80, "Coal");

            case "Textile Mill":
                return new Factory(
                    "Textile Mill", 1, 300m, 50,
                    "Cotton", 100, "Clothes");

            default:
                throw new ArgumentException("Invalid industry type.");
        }
    }

    public string GetStatesMenu()
    {
        string result = "";

        for (int i = 0; i < _states.Count; i++)
        {
            result += $"{i + 1}. {_states[i].GetName()}\n";
        }

        return result;
    }

    public string GetBuildMenu()
    {
        string result = "";

        for (int i = 0; i < _buildableTypes.Length; i++)
        {
            string type = _buildableTypes[i];
            decimal cost = GetConstructionCost(type);

            result += $"{i + 1}. {type} - ${cost:N2}\n";
        }

        return result;
    }

    public string ConstructIndustry(int stateIndex, int typeIndex)
    {
        if (stateIndex < 0 || stateIndex >= _states.Count ||
            typeIndex < 0 || typeIndex >= _buildableTypes.Length)
        {
            return "Invalid selection.";
        }

        string type = _buildableTypes[typeIndex];
        decimal cost = GetConstructionCost(type);

        if (cost > _funds)
        {
            return $"Not enough funds. {type} costs ${cost:N2}.";
        }

        Industry industry = CreateIndustry(type);

        _funds -= cost;
        _states[stateIndex].AddIndustry(industry);

        return $"Built a {type} in " +
               $"{_states[stateIndex].GetName()} for ${cost:N2}.";
    }

    // ========================================
    // MONTHLY ECONOMIC SIMULATION
    // ========================================

    public string SimulateMonth()
    {
        // 1. Produce raw materials before manufactured goods.

        for (int stage = 1; stage <= 2; stage++)
        {
            foreach (State state in _states)
            {
                foreach (Industry industry in state.GetIndustries())
                {
                    if (industry.GetProductionStage() == stage)
                    {
                        industry.Produce(_goods);
                    }
                }
            }
        }

        // 2. Sell available commodities.

        decimal revenue = 0m;

        foreach (Good good in _goods.Values)
        {
            int quantity = good.GetQuantity();

            if (good.RemoveQuantity(quantity))
            {
                revenue += quantity * good.GetPrice();
            }
        }

        // 3. Calculate operating expenses.

        decimal expenses = 0m;

        foreach (State state in _states)
        {
            expenses += state.GetTotalOperatingCost();
        }

        // 4. Calculate profit and update the treasury.

        decimal profit = revenue - expenses;

        string report =
            $"{GetDateString()}: revenue ${revenue:N2}, " +
            $"expenses ${expenses:N2}, net ${profit:N2}";

        _funds += profit;

        // 5. Advance the calendar.

        AdvanceDate();

        return report;
    }

    private void AdvanceDate()
    {
        _month++;

        if (_month > 12)
        {
            _month = 1;
            _year++;
        }
    }

    // ========================================
    // SAVE GAME
    // ========================================

    public string Save(string filename)
    {
        try
        {
            List<string> lines = new List<string>();

            // Save treasury and date.

            string fundsText =
                _funds.ToString(CultureInfo.InvariantCulture);

            lines.Add($"{fundsText}|{_month}|{_year}");

            // Save each state and its industries.

            foreach (State state in _states)
            {
                lines.Add($"STATE|{state.GetName()}");

                foreach (Industry industry in state.GetIndustries())
                {
                    lines.Add(
                        $"INDUSTRY|{industry.GetName()}|" +
                        $"{industry.GetLevel()}");
                }
            }

            File.WriteAllLines(filename, lines);

            return "Game saved successfully.";
        }
        catch (Exception)
        {
            return "The game could not be saved.";
        }
    }

    // ========================================
    // LOAD GAME
    // ========================================

    public string Load(string filename)
    {
        if (!File.Exists(filename))
        {
            return "No saved game found.";
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0)
            {
                throw new FormatException("Empty save file.");
            }

            // Read treasury and date.

            string[] header = lines[0].Split('|');

            if (header.Length != 3)
            {
                throw new FormatException("Invalid save header.");
            }

            decimal funds = decimal.Parse(
                header[0], CultureInfo.InvariantCulture);

            int month = int.Parse(header[1]);
            int year = int.Parse(header[2]);

            if (month < 1 || month > 12 || year < 1836)
            {
                throw new FormatException("Invalid saved date.");
            }

            // Rebuild states and industries temporarily.

            List<State> loadedStates = new List<State>();
            State? currentState = null;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                if (parts[0] == "STATE")
                {
                    if (parts.Length != 2 ||
                        string.IsNullOrWhiteSpace(parts[1]))
                    {
                        throw new FormatException("Invalid state record.");
                    }

                    currentState = new State(parts[1]);
                    loadedStates.Add(currentState);
                }
                else if (parts[0] == "INDUSTRY")
                {
                    if (parts.Length != 3 || currentState == null)
                    {
                        throw new FormatException("Invalid industry record.");
                    }

                    string type = parts[1];
                    int level = int.Parse(parts[2]);

                    if (level < 1)
                    {
                        throw new FormatException("Invalid industry level.");
                    }

                    Industry industry = CreateIndustry(type);

                    // Restore the saved industry level.

                    for (int step = 1; step < level; step++)
                    {
                        industry.Upgrade();
                    }

                    currentState.AddIndustry(industry);
                }
                else
                {
                    throw new FormatException("Unknown save record.");
                }
            }

            if (loadedStates.Count == 0)
            {
                throw new FormatException("No states in save file.");
            }

            // Replace the current game only after parsing succeeds.

            _funds = funds;
            _month = month;
            _year = year;
            _states = loadedStates;

            return "Game loaded successfully.";
        }
        catch (Exception)
        {
            return "The save file could not be read. " +
                   "Your current game was not changed.";
        }
    }
}