using System.Collections.Generic;

public abstract class Industry
{
    private string _name;
    private int _level;
    private decimal _operatingCostPerLevel;
    private int _productionRate;

    private const decimal UpgradeBaseCost = 2000m;

    public Industry(string name, int level,
        decimal operatingCostPerLevel, int productionRate)
    {
        _name = name;
        _level = level;
        _operatingCostPerLevel = operatingCostPerLevel;
        _productionRate = productionRate;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetLevel()
    {
        return _level;
    }

    public decimal GetOperatingCost()
    {
        return _operatingCostPerLevel * _level;
    }

    public int GetMonthlyProduction()
    {
        return _productionRate * _level;
    }

    public decimal GetUpgradeCost()
    {
        return _level * UpgradeBaseCost;
    }

    public void Upgrade()
    {
        _level++;
    }

    public virtual string GetDisplayString()
    {
        return $"{_name} (Level {_level}), cost ${GetOperatingCost()}/month";
    }

    public abstract void Produce(Dictionary<string, Good> goods);

    public virtual int GetProductionStage()
    {
        return 1;
    }
}