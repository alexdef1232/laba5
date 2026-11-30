namespace SaladApp.Models;

public abstract class FoodProduct
{
    public string Name { get; }
    public double Calories { get; }

    protected FoodProduct(string name, double calories)
    {
        if (name is null)
            throw new ArgumentNullException(nameof(name));
        name = name.Trim();
        if (name.Length == 0)
            throw new ArgumentException("Имя не должно быть пустым или состоять из пробелов", nameof(name));
        if (double.IsNaN(calories) || double.IsInfinity(calories))
            throw new ArgumentException("Калорийность должна быть конечным числом", nameof(calories));
        if (calories < 0)
            throw new ArgumentOutOfRangeException(nameof(calories), "Калорийность не может быть меньше нуля");
        Name = name;
        Calories = calories;
    }
    public abstract string Describe();
    public override string ToString() => $"{GetType().Name}({Name}, {Calories})";
}