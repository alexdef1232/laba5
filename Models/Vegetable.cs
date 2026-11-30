namespace SaladApp.Models;

public class Vegetable : FoodProduct
{
    public virtual string Kind => "Овощ";

    public Vegetable(string name, double calories) : base(name, calories) { }

    public override string Describe() => $"{Kind}: {Name} ({Calories} ккал/100г)";
}