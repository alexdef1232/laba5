namespace SaladApp.Models;

public class FruitVegetable : Vegetable
{
    public override string Kind => "Плодовый овощ";
    public FruitVegetable(string name, double calories) : base(name, calories) { }
}