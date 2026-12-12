using System;
using System.Collections.Generic;

// Represents a geographical region of the United States.
// Combines information from individual states and manages
// the industries operating within the region.

public class Region
{
    // Name of the region.
    private string _name;

    // Stores the states and territories belonging to the region.
    private List<State> _states;

    // Stores the industries operating within the region.
    private List<Industry> _industries;

    // Constructor creates a region with empty lists
    // for its states and industries.
    public Region(string name)
    {
        _name = name;
        _states = new List<State>();
        _industries = new List<Industry>();
    }

    // Returns the name of the region.
    public string GetName()
    {
        return _name;
    }

    // Adds a state or territory to the region.
    // Called during the initialization of the economy.
    public void AddState(State state)
    {
        _states.Add(state);
    }

    // Adds an industry to the region.
    // Called when initializing, constructing, or loading industries.
    public void AddIndustry(Industry industry)
    {
        _industries.Add(industry);
    }

    // Returns a copy of the industry's list.
    // This prevents other classes from directly adding or removing
    // items from the region's original list.
    public List<Industry> GetIndustries()
    {
        return new List<Industry>(_industries);
    }

    // Removes all industries from the region.
    // Used when replacing the current industries with saved data.
    // States and natural resources remain unchanged.
    public void ClearIndustries()
    {
        _industries.Clear();
    }

    // Calculates the combined population of all states
    // and territories belonging to the region.
    public int GetPopulation()
    {
        int population = 0;

        // Retrieve each state's population and add it to the total.
        foreach (State state in _states)
        {
            population += state.GetPopulation();
        }

        return population;
    }

    // Calculates the combined natural resource rating
    // of all states belonging to the region.
    public int GetResource(string resource)
    {
        int total = 0;

        // Retrieve the requested resource from each state.
        foreach (State state in _states)
        {
            total += state.GetResource(resource);
        }

        return total;
    }

    // Calculates the maximum number of industrial levels
    // that a region can support for a particular resource.
    public int GetCapacity(string resource)
    {
        // Retrieve the region's combined resource rating.
        int resources = GetResource(resource);

        // Every 20 resource points support one industrial level,
        // with any remaining points rounded up to another level.
        double capacity = resources / 20.0;

        // Math.Ceiling rounds the result upward.
        // The int conversion changes the result to a whole number.
        int maximumLevels = (int)Math.Ceiling(capacity);

        return maximumLevels;
    }

    // Calculates how much of the region's industrial capacity
    // is currently being used for a particular resource.
    public int GetUsedCapacity(string resource)
    {
        int usedCapacity = 0;

        // Examine every industry operating in the region.
        foreach (Industry industry in _industries)
        {
            // Only count industries producing the requested resource.
            if (industry.GetOutputGood() == resource)
            {
                // Each industry level occupies one level of capacity.
                usedCapacity += industry.GetLevel();
            }
        }

        return usedCapacity;
    }

    // Determines whether another industrial level can be
    // constructed or upgraded within the region.
    public bool CanExpand(Industry industry)
    {
        // Stage 2 industries are factories.
        // Factories obtain materials from the national market,
        // so they are not restricted by local natural resources.
        if (industry.GetStage() == 2)
        {
            return true;
        }

        // Identify the resource produced by the industry.
        string resource = industry.GetOutputGood();

        // Retrieve maximum capacity and currently used capacity.
        int maximumCapacity = GetCapacity(resource);
        int usedCapacity = GetUsedCapacity(resource);

        // Expansion is allowed if unused capacity remains.
        if (usedCapacity < maximumCapacity)
        {
            return true;
        }
        else
        {
            // The region cannot support another industrial level.
            return false;
        }
    }

    // Creates a report containing regional information,
    // population, industrial capacity, states, and industries.
    public string GetDisplayString()
    {
        // Begin with an empty string.
        string report = "";

        // Add the region's name and total population.
        // The \n character creates a new line.
        report += $"\n{_name}\n";
        report += $"Population: {GetPopulation():N0}\n";

        report += "\nIndustrial Capacity:\n";

        // Array containing the four natural resource types.
        string[] resources = { "Wheat", "Cotton", "Iron", "Coal" };

        // Display used and maximum capacity for each resource.
        foreach (string resource in resources)
        {
            int used = GetUsedCapacity(resource);
            int maximum = GetCapacity(resource);

            report += $"{resource}: {used}/{maximum} levels\n";
        }

        report += "\nStates and Territories:\n";

        // Each State object provides its own formatted information.
        foreach (State state in _states)
        {
            report += $"  {state.GetDisplayString()}\n";
        }

        report += "\nIndustries:\n";

        // Check whether any industries operate in the region.
        if (_industries.Count == 0)
        {
            report += "  None\n";
        }
        else
        {
            // Each Industry object provides its own description.
            // Polymorphism allows factories to display additional
            // information about their material requirements.
            foreach (Industry industry in _industries)
            {
                report += $"  {industry.GetDisplayString()}\n";
            }
        }

        // Return the completed report for display by Program.
        return report;
    }
}