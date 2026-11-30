using System.Xml.Linq;

namespace SaladApp.Models;

public class Dressing : FoodProduct
{
    public virtual string Kind => "Заправка";

    public Dressing(string name, double calories) : base(name, calories) { }

    public override string Describe() => $"{Kind}: {Name} ({Calories} ккал/100г)";
}