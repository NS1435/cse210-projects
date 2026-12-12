using System.Collections.Generic;

// Represents an agricultural industry.
// Inherits common attributes and methods from Industry.

public class Farm : Industry
{
    // Constructor receives the farm's information.
    // The base keyword passes this information to
    // the constructor in the parent Industry class.
    public Farm(string name, string outputGood,
        int level, int productionRate,
        decimal operatingCost, decimal upgradeCost)
        : base(name, outputGood, level, productionRate,
            operatingCost, upgradeCost)
    {
    }

    // Overrides the abstract production method in Industry.
    // Farms produce agricultural goods without consuming
    // other commodities from the market.
    public override void Produce(Dictionary<string, Good> goods)
    {
        // Retrieve the name of the commodity produced.
        string outputGood = GetOutputGood();

        // Calculate production based on the farm's level.
        int production = GetProduction();

        // Find the commodity in the national market
        // and add the newly produced goods.
        goods[outputGood].Produce(production);
    }
}