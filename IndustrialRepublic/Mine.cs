using System.Collections.Generic;

// Represents a mining industry.
// Inherits common attributes and methods from Industry.

public class Mine : Industry
{
    // Constructor receives the mine's information.
    // The base keyword passes this information to
    // the constructor in the parent Industry class.
    public Mine(string name, string outputGood,
        int level, int productionRate,
        decimal operatingCost, decimal upgradeCost)
        : base(name, outputGood, level, productionRate,
            operatingCost, upgradeCost)
    {
    }

    // Overrides the abstract production method in Industry.
    // Mines produce mineral resources without consuming
    // other commodities from the market.
    public override void Produce(Dictionary<string, Good> goods)
    {
        // Retrieve the name of the mineral produced.
        string outputGood = GetOutputGood();

        // Calculate production based on the mine's level.
        int production = GetProduction();

        // Find the commodity in the national market
        // and add the newly produced resources.
        goods[outputGood].Produce(production);
    }
}