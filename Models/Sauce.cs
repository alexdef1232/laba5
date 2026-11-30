namespace SaladApp.Models;
public class Sauce : Dressing
{
    public override string Kind => "Соус";
    public Sauce(string name, double calories) : base(name, calories) { }
}