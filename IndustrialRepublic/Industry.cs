using System.Collections.Generic;

// Parent class for all types of industries.
// Stores common attributes and methods so that farms,
// mines, and factories do not need to repeat code.

// The abstract keyword prevents an Industry object
// from being created directly.
public abstract class Industry
{
    // Name of the industry.
    private string _name;

    // Name of the commodity produced by the industry.
    private string _outputGood;

    // Current development level of the industry.
    private int _level;

    // Amount of goods produced per industrial level.
    private int _productionRate;

    // Monthly operating cost per industrial level.
    private decimal _operatingCost;

    // Base cost of upgrading the industry.
    private decimal _upgradeCost;

    // Constructor initializes the attributes shared
    // by farms, mines, and factories.
    public Industry(string name, string outputGood,
        int level, int productionRate,
        decimal operatingCost, decimal upgradeCost)
    {
        _name = name;
        _outputGood = outputGood;
        _level = level;
        _productionRate = productionRate;
        _operatingCost = operatingCost;
        _upgradeCost = upgradeCost;
    }

    // Returns the name of the industry.
    public string GetName()
    {
        return _name;
    }

    // Returns the name of the commodity produced.
    public string GetOutputGood()
    {
        return _outputGood;
    }

    // Returns the current industrial level.
    public int GetLevel()
    {
        return _level;
    }

    // Calculates total monthly production capacity.
    // Increasing the industry level increases production.
    // Example: 100 wheat per level at level 3 produces 300 wheat.
    public int GetProduction()
    {
        return _productionRate * _level;
    }

    // Calculates total monthly operating expenses.
    // Higher-level industries cost more to operate.
    public decimal GetOperatingCost()
    {
        return _operatingCost * _level;
    }

    // Calculates the cost of the next upgrade.
    // Upgrades become more expensive as the level increases.
    public decimal GetUpgradeCost()
    {
        return _upgradeCost * _level;
    }

    // Increases the industry level by one.
    // Economy checks available funds and regional capacity
    // before calling this method.
    public void Upgrade()
    {
        _level++;
    }

    // Determines when the industry operates during a month.
    // Stage 1 produces raw materials through farms and mines.
    // Stage 2 manufactures goods through factories.
    // The virtual keyword allows Factory to override this method.
    public virtual int GetStage()
    {
        return 1;
    }

    // Returns a formatted description of the industry.
    // Used in regional reports and the industry upgrade menu.
    // Factory overrides this method to include required materials.
    public virtual string GetDisplayString()
    {
        return $"{_name} | Level {_level} | Capacity: {GetProduction()} {_outputGood}/month";
    }

    // Defines a common production method for all industries.
    // The dictionary provides access to the national commodities.
    // The abstract keyword requires each child class
    // to provide its own implementation of this method.
    public abstract void Produce(Dictionary<string, Good> goods);
}