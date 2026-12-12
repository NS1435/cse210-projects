// Represents a commodity in the national economy.
// Manages supply, demand, inventory, sales, and shortages.

public class Good
{
    // Name of the commodity.
    private string _name;

    // Fixed selling price per unit.
    private decimal _price;

    // Amount of goods currently available.
    private int _inventory;

    // Total amount produced during the month.
    private int _supply;

    // Total demand from consumers and industries.
    private int _demand;

    // Total demand that could not be fulfilled.
    private int _shortage;

    // Amount of goods requested by the population.
    private int _consumerDemand;

    // Amount of goods successfully sold to the population.
    private int _consumerSales;

    // Constructor initializes a commodity with a name
    // and a fixed selling price.
    public Good(string name, decimal price)
    {
        _name = name;
        _price = price;

        // All market statistics begin at zero.
        _inventory = 0;
        _supply = 0;
        _demand = 0;
        _shortage = 0;
        _consumerDemand = 0;
        _consumerSales = 0;
    }

    // Returns the name of the commodity.
    public string GetName()
    {
        return _name;
    }

    // Resets the commodity at the beginning of each month.
    // Economy calculates consumer demand based on population
    // and passes that information into this method.
    public void Reset(int consumerDemand)
    {
        // Clear statistics from the previous month.
        _inventory = 0;
        _supply = 0;
        _shortage = 0;
        _consumerSales = 0;

        // Total demand initially consists of consumer demand.
        // Industrial demand is added later during production.
        _consumerDemand = consumerDemand;
        _demand = consumerDemand;
    }

    // Adds newly produced goods to the national market.
    // Called by farms, mines, and factories.
    public void Produce(int amount)
    {
        // Increase the amount available for consumption.
        _inventory += amount;

        // Record the total amount produced this month.
        _supply += amount;
    }

    // Allows factories to consume raw materials.
    // Returns true if the requested materials are available.
    // Returns false if there are insufficient materials.
    public bool Consume(int amount)
    {
        // Add the factory's request to total market demand.
        _demand += amount;

        // Check whether enough materials are available.
        if (_inventory < amount)
        {
            // Factories require their entire requested amount.
            // If the request fails, record it as unmet demand.
            _shortage += amount;

            return false;
        }
        else
        {
            // Remove the materials consumed by the factory.
            _inventory -= amount;

            return true;
        }
    }

    // Sells available goods to consumers.
    // Remaining goods are exported at a reduced price.
    // Returns the total revenue earned from both types of sales.
    public decimal Sell()
    {
        // If enough goods are available, satisfy all consumer demand.
        if (_inventory >= _consumerDemand)
        {
            _consumerSales = _consumerDemand;
        }
        else
        {
            // Otherwise, sell only what is available.
            _consumerSales = _inventory;
        }

        // Remove the goods sold to consumers.
        _inventory -= _consumerSales;

        // Calculate how much consumer demand was not satisfied.
        int unmetDemand = _consumerDemand - _consumerSales;

        // Add unmet consumer demand to the total shortage.
        _shortage += unmetDemand;

        // Calculate revenue from domestic sales.
        decimal domesticRevenue = _consumerSales * _price;

        // Surplus goods are exported at 20% of their normal price.
        // The m suffix identifies a decimal number in C#.
        decimal exportPrice = _price * 0.20m;

        // Calculate revenue from the remaining inventory.
        decimal exportRevenue = _inventory * exportPrice;

        // Combine domestic and export revenue.
        decimal totalRevenue = domesticRevenue + exportRevenue;

        // All remaining goods have been exported.
        // Inventory does not carry over into the next month.
        _inventory = 0;

        // Economy uses this revenue to calculate national profit.
        return totalRevenue;
    }

    // Calculates the proportion of consumer demand satisfied.
    // Returns a decimal value between zero and one.
    // Economy uses this value to calculate standard of living.
    public decimal GetSatisfaction()
    {
        // If there is no consumer demand, there is no unmet need.
        // Returning one also prevents division by zero.
        if (_consumerDemand == 0)
        {
            return 1m;
        }
        else
        {
            // Convert consumer sales to a decimal before dividing
            // so that the result includes fractional values.
            decimal satisfaction =
                (decimal)_consumerSales / _consumerDemand;

            return satisfaction;
        }
    }

    // Returns a formatted row for the national market report.
    // Negative alignment places text on the left.
    // Positive alignment places numbers on the right.
    // N0 displays numbers with commas and no decimal places.
    public string GetDisplayString()
    {
        return $"{_name,-12}{_supply,10:N0}{_demand,10:N0}{_shortage,10:N0}";
    }
}