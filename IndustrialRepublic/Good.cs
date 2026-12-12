public class Good
{
    private string _name;
    private decimal _price;
    private int _quantity;

    public Good(string name, decimal price)
    {
        _name = name;
        _price = price;
        _quantity = 0;
    }

    public string GetName()
    {
        return _name;
    }

    public decimal GetPrice()
    {
        return _price;
    }

    public int GetQuantity()
    {
        return _quantity;
    }

    public void AddQuantity(int amount)
    {
        if (amount > 0)
        {
            _quantity += amount;
        }
    }

    public bool RemoveQuantity(int amount)
    {
        if (amount <= 0 || amount > _quantity)
        {
            return false;
        }

        _quantity -= amount;
        return true;
    }

    public string GetDisplayString()
    {
        return $"{_name}: {_quantity} units @ ${_price:F2}";
    }
}