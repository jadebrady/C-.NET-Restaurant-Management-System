namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class OrderedFood
{
    /// <summary>
    /// This class hold the values of the food and the price of each food item
    /// added to a restaurant's menu.
    /// </summary>
    public string FoodName { get; set; }
    public double FoodPrice { get; set; }
    

    public OrderedFood(string name, double price)
    {
        FoodName = name;
        FoodPrice = price;
    }
}