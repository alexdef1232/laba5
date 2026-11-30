namespace SaladApp.Models;
public class RootVegetable : Vegetable
{
    public override string Kind => "Корневой овощ";
    public RootVegetable(string name, double calories) : base(name, calories) { }
}