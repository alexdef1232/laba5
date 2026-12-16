using SaladApp.Models;
namespace SaladApp;
public static class Program
{
    public static void Main()
    {
        var salad = new Salad();
        salad.Add(new RootVegetable("Морковь", 37), 100);
        salad.Add(new FruitVegetable("Помидор", 25), 110);
        salad.Add(new LeafyVegetable("Салат", 17), 60);
        salad.Add(new FruitVegetable("Огурец", 20), 125);
        salad.Add(new Oil("Оливковое масло", 927), 25);
        Console.WriteLine("Салат");
        salad.Show();
        Console.WriteLine("Общая калорийность: {0} ккал", salad.TotalCalories());
        Console.WriteLine("Овощи, отсортированные по калорийности: ");
        foreach (var (ingredient, grams) in salad.SortVegetablesByCalories())
        {
            Console.WriteLine("{0} — {1} г", ingredient.Describe(), grams);
        }
        Console.WriteLine("Овощи с калорийностью 15–40 ккал/100г: ");
        foreach (var (ingredient, grams) in salad.FilterVegetablesByCalories(15, 40))
        {
            Console.WriteLine("{0} — {1} г", ingredient.Describe(), grams);
        }
        if (salad.FindLowestCalorieProduct() is { } lightest)
        {
            Console.WriteLine("Самый низкокалорийный компонент: {0} — {1} г", lightest.FoodProduct.Describe(), lightest.Grams);
        }

        if (salad.FindHighestCalorieProduct() is { } heaviest)
        {
            Console.WriteLine("Самый калорийный компонент: {0} — {1} г", heaviest.FoodProduct.Describe(), heaviest.Grams);
        }
    }
}
