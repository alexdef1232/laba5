namespace SaladApp.Models;
public class LeafyVegetable : Vegetable
{
    public override string Kind => "Лиственный овощ";
    public LeafyVegetable(string name, double calories) : base(name, calories) { }
}