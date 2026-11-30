namespace SaladApp.Models;
public class Oil : Dressing
{
    public override string Kind => "Масло";
    public Oil(string name, double calories) : base(name, calories) { }
}