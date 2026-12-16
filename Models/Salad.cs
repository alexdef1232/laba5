namespace SaladApp.Models;
public class Salad
{
    private readonly List<(FoodProduct FoodProduct, double Grams)> _items = new();
    public IReadOnlyList<(FoodProduct FoodProduct, double Grams)> Items => _items;
    public void Add(FoodProduct foodproduct, double grams)
    {
        if (foodproduct is null)
        {
            throw new ArgumentNullException(nameof(foodproduct));
        }
        if (double.IsNaN(grams) || double.IsInfinity(grams))
        {
            throw new ArgumentException("Граммы должны быть конечным числом", nameof(grams));
        }
        if (grams <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(grams), "Граммы должны быть больше нуля");
        }
        _items.Add((foodproduct, grams));
    }
    public double TotalCalories() => _items.Sum(item => item.FoodProduct.Calories * item.Grams / 100.0);
    public IEnumerable<(FoodProduct FoodProduct, double Grams)> Vegetables() => _items.Where(item => item.FoodProduct is Vegetable);
    public List<(FoodProduct FoodProduct, double Grams)> SortVegetablesByCalories() => Vegetables().OrderBy(item => item.FoodProduct.Calories).ToList();
    public List<(FoodProduct FoodProduct, double Grams)> FilterVegetablesByCalories(double low, double high)
    {
        if (double.IsNaN(low) || double.IsInfinity(low))
        {
            throw new ArgumentException("low должен быть конечным числом", nameof(low));
        }
            if (double.IsNaN(high) || double.IsInfinity(high))
        {
            throw new ArgumentException("high должен быть конечным числом", nameof(high));
        }
            if (low > high)
        {
            throw new ArgumentException("low не может быть больше high");
        }
            return Vegetables().Where(item => item.FoodProduct.Calories >= low && item.FoodProduct.Calories <= high).ToList();
    }
    public double TotalWeight() => _items.Sum(item => item.Grams);

    public List<(FoodProduct FoodProduct, double Grams)> SortVegetablesByCalories(bool descending = false)
    {
        var query = Vegetables();
        var ordered = descending
            ? query.OrderByDescending(item => item.FoodProduct.Calories)
            : query.OrderBy(item => item.FoodProduct.Calories);
        return ordered.ToList();
    }
    public void Show()
    {
        foreach (var (foodproduct, grams) in _items)
        {
            Console.WriteLine("{0} — {1} г", foodproduct.Describe(),grams);
        }
        Console.WriteLine("Итого: {0} ккал ({1} г)", TotalCalories(), TotalWeight());
    }
    public (FoodProduct FoodProduct, double Grams)? FindLowestCalorieProduct()
    {
        if (_items.Count == 0)
            return null;

        return _items.MinBy(item => item.FoodProduct.Calories);
    }

    public (FoodProduct FoodProduct, double Grams)? FindHighestCalorieProduct()
    {
        if (_items.Count == 0)
            return null;

        return _items.MaxBy(item => item.FoodProduct.Calories);
    }
}