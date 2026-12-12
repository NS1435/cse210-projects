using System.Collections.Generic;

// Represents a manufacturing industry.
// Inherits common attributes and methods from Industry.
// Factories require raw materials to produce finished goods.

public class Factory : Industry
{
    // Name of the raw material required for production.
    private string _inputGood;

    // Amount of raw material required per factory level.
    private int _inputRate;

    // Constructor passes common industry information
    // to the parent class using the base keyword.
    public Factory(string name, string outputGood,
        int level, int productionRate,
        decimal operatingCost, decimal upgradeCost,
        string inputGood, int inputRate)
        : base(name, outputGood, level, productionRate,
            operatingCost, upgradeCost)
    {
        // Initialize attributes specific to factories.
        _inputGood = inputGood;
        _inputRate = inputRate;
    }

    // Overrides the production stage defined in Industry.
    // Factories operate during stage 2, after farms and mines
    // have produced the raw materials needed for manufacturing.
    public override int GetStage()
    {
        return 2;
    }

    // Overrides the abstract production method in Industry.
    // Factories must consume raw materials before producing goods.
    public override void Produce(Dictionary<string, Good> goods)
    {
        // Calculate the total amount of raw material required.
        // Higher factory levels require more raw materials.
        int requiredInput = _inputRate * GetLevel();

        // Attempt to consume the required raw materials.
        // Consume returns true if enough materials are available
        // and false if there is a shortage.
        bool hasMaterials = goods[_inputGood].Consume(requiredInput);

        // Only produce finished goods if the factory
        // successfully obtained all required materials.
        if (hasMaterials)
        {
            // Retrieve the name of the finished commodity.
            string outputGood = GetOutputGood();

            // Calculate production based on the factory's level.
            int production = GetProduction();

            // Add the finished goods to the national market.
            goods[outputGood].Produce(production);
        }

        // If there are insufficient materials, no goods are produced.
        // The factory still incurs its monthly operating expenses,
        // which are calculated separately in Economy.
    }

    // Overrides the display method inherited from Industry.
    // Adds raw material requirements to the industry description.
    public override string GetDisplayString()
    {
        // Retrieve the standard industry description
        // from the parent class using the base keyword.
        string information = base.GetDisplayString();

        // Calculate the total raw material requirement.
        int requiredInput = _inputRate * GetLevel();

        // Append the factory's material requirements
        // to the existing industry description.
        information += $" | Requires {requiredInput} {_inputGood}";

        return information;
    }
}