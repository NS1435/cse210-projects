using System.Collections.Generic;

// Represents an individual state or territory.
// Stores population and natural resource information.
// Regions use this information to calculate their totals.

public class State
{
    // Private attributes protect the state's information.
    private string _name;
    private int _population;

    // Stores each resource name and its available amount.
    private Dictionary<string, int> _resources;

    // Constructor initializes the state's information
    // when a new State object is created.
    public State(string name, int population,
        int wheat, int cotton, int iron, int coal)
    {
        _name = name;
        _population = population;

        // Create a dictionary to store natural resources.
        _resources = new Dictionary<string, int>();

        // Each resource has a name and a numerical rating.
        _resources.Add("Wheat", wheat);
        _resources.Add("Cotton", cotton);
        _resources.Add("Iron", iron);
        _resources.Add("Coal", coal);
    }

    // Returns the state's population.
    // Used by Region to calculate regional population.
    public int GetPopulation()
    {
        return _population;
    }

    // Returns the amount of a requested resource.
    // Used by Region to calculate industrial capacity.
    public int GetResource(string resource)
    {
        // Check whether the requested resource exists
        // before attempting to retrieve its value.
        if (_resources.ContainsKey(resource))
        {
            return _resources[resource];
        }
        else
        {
            // Return zero if the resource does not exist.
            return 0;
        }
    }

    // Returns a formatted string containing the state's
    // name and population for the regional report.
    public string GetDisplayString()
    {
        // N0 formats the population with commas
        // and no decimal places.
        return $"{_name}: {_population:N0} people";
    }
}