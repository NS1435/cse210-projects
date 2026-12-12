using System.Collections.Generic;

public class Factory : Industry
{
    private string _inputGood;
    private int _inputPerLevel;
    private string _outputGood;

    public Factory(string name, int level,
        decimal operatingCostPerLevel, int productionRate,
        string inputGood, int inputPerLevel, string outputGood)
        : base(name, level, operatingCostPerLevel, productionRate)
    {
        _inputGood = inputGood;
        _inputPerLevel = inputPerLevel;
        _outputGood = outputGood;
    }

    public override void Produce(Dictionary<string, Good> goods)
    {
        int inputNeeded = GetLevel() * _inputPerLevel;

        if (goods[_inputGood].RemoveQuantity(inputNeeded))
        {
            goods[_outputGood].AddQuantity(GetMonthlyProduction());
        }
    }

    public override string GetDisplayString()
    {
        return base.GetDisplayString()
            + $", turns {_inputGood} into {_outputGood}";
    }

    public override int GetProductionStage()
    {
        return 2;
    }
}