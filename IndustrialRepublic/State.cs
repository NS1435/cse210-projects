public class State
{
    private string _name;
    private List<Industry> _industries;

    public State(string name)
    {
        _name = name;
        _industries = new List<Industry>();
    }

    public string GetName()
    {
        return _name;
    }

    public void AddIndustry(Industry industry)
    {
        _industries.Add(industry);
    }

    public List<Industry> GetIndustries()
    {
        return new List<Industry>(_industries);
    }

    public decimal GetTotalOperatingCost()
    {
        decimal total = 0m;

        foreach (Industry industry in _industries)
        {
            total += industry.GetOperatingCost();
        }

        return total;
    }

    public string GetDisplayString()
    {
        string result = $"{_name} (operating cost ${GetTotalOperatingCost()}/month)\n";

        foreach (Industry industry in _industries)
        {
            result += $"  - {industry.GetDisplayString()}\n";
        }

        return result;
    }
}