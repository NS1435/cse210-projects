public class Farm : Industry
{
    private string _outputGood;

    public Farm(string name, int level, decimal operatingCostPerLevel, int productionRate, string outputGood)
        : base(name, level, operatingCostPerLevel, productionRate)
    {
        _outputGood = outputGood;
    }

    public override void Produce(Dictionary<string, Good> goods)
    {
        goods[_outputGood].AddQuantity(GetMonthlyProduction());
    }
}